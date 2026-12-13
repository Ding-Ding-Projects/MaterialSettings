// This program receives the maintainer's policy on stdin. It reads Git objects
// only, never running a program from a candidate revision or reporting its text.
import { createHash } from 'node:crypto'
import { execFileSync } from 'node:child_process'
import { gunzipSync } from 'node:zlib'
import { readFileSync } from 'node:fs'

const invalid = () => { throw Error('Review input unavailable or unsupported') }
const text = bytes => new TextDecoder('utf-8', { fatal: true }).decode(bytes)
const sha = data => createHash('sha256').update(data).digest('hex')
const git = (...args) => execFileSync('git', ['--no-replace-objects', ...args],
  { stdio: ['ignore', 'pipe', 'ignore'], maxBuffer: 12 * 1024 * 1024, timeout: 30000 })
function patterns(bytes) {
  if (bytes.length > 65536 || !bytes.length) invalid()
  const payload = JSON.parse(text(bytes))
  if (payload.schemaVersion !== 1 || payload.encoding !== 'gzip+base64') invalid()
  const rules = JSON.parse(text(gunzipSync(Buffer.from(payload.payload, 'base64'), { maxOutputLength: 2097152 })))
  const terms = rules.dictionary?.terms
  const extras = rules.dictionary?.publicationForms
  if (!Array.isArray(terms) || !terms.length || !Array.isArray(extras) || !extras.length ||
      !Array.isArray(rules.publicSafePhrases) || !rules.publicSafePhrases.length) invalid()
  const forbidden = new Set(extras)
  const safe = new Set(rules.publicSafePhrases)
  for (const term of terms) {
    if (typeof term.alias !== 'string' || !Array.isArray(term.forms) || !term.forms.length ||
        typeof term.proseOnly !== 'boolean') invalid()
    for (const word of [...term.alias.split(' / '), ...term.forms]) (term.proseOnly ? forbidden : safe).add(word)
  }
  function matcher(words) {
    const parts = [...words].map(word => {
      if (typeof word !== 'string' || !word.trim() || word.length > 512) invalid()
      return word.normalize('NFKC').trim().toLowerCase()
    }).sort((a,b) => b.length - a.length)
    return new RegExp(parts.map(p => {
      const left = /^[\p{L}\p{N}]/u.test(p) ? '(?<![\\p{L}\\p{N}])' : ''
      const right = /[\p{L}\p{N}]$/u.test(p) ? '(?![\\p{L}\\p{N}])|(?=[a-f0-9]{7,64}(?![\\p{L}\\p{N}]))' : ''
      return left + p.replace(/[\\^$.*+?()[\]{}|]/gu,'\\$&').replace(/\s+/gu,'[\\s_.\\-]*') + '(?:' + right + ')'
    }).join('|'),'gu')
  }
  const allowed=matcher(safe), prohibited=matcher(forbidden)
  const suffixPattern=new RegExp('^(?:'+prohibited.source+')','u')
  return input => {
    const normalized=input.replace(/\\u\{([\da-f]{1,6})\}|\\u([\da-f]{4})|\\x([\da-f]{2})|&#x([\da-f]{1,6});|&#(\d{1,7});/gi,
      (_,a,b,c,d,e)=>String.fromCodePoint(e ? +e : parseInt(a||b||c||d,16)))
      .normalize('NFKC').toLowerCase().replace(/\p{Cf}/gu,'').replace(allowed,' ')
    prohibited.lastIndex=0
    if (prohibited.test(normalized)) return true
    // Inspect terms joined directly to a hexadecimal revision as well.
    for (const token of normalized.matchAll(/(?<![\p{L}\p{N}])[a-f0-9]{7,64}(?=[\p{L}\p{N}])/gu)) {
      for (let length=token[0].length; length>=7; length--) {
        prohibited.lastIndex=0
        const suffix=normalized.slice(token.index+length,token.index+length+1024)
        if (suffixPattern.test(suffix)) return true
      }
    }
    return false
  }
}

function inspectPng(file) {
  // Only the reviewed screenshot format is supported. Reject text, EXIF,
  // arbitrary ancillary data, trailing bytes and malformed chunk lengths.
  if (file.subarray(0,8).toString('hex') !== '89504e470d0a1a0a') invalid()
  let offset=8, hasHeader=false, hasPixels=false
  while (offset+12<=file.length) {
    const length=file.readUInt32BE(offset)
    const kind=file.toString('ascii',offset+4,offset+8)
    if (!['IHDR','sRGB','pHYs','gAMA','cHRM','IDAT','IEND'].includes(kind) || length>file.length-offset-12) invalid()
    if (kind==='IHDR') {
      if (offset!==8 || length!==13 || hasHeader) invalid()
      hasHeader=true
    } else if (kind==='IDAT') hasPixels=true
    offset+=12+length
    if (kind==='IEND' && !length && offset===file.length && hasHeader && hasPixels) return
  }
  invalid()
}

function inspect(tree, match) {
  const rows = text(git('ls-tree','-r','-z',tree)).split('\0').filter(Boolean)
  if (rows.length===0 || rows.length>10000) invalid()
  const entries=rows.map(entry => {
    const parts=/^100(?:644|755) blob ([0-9a-f]{40})\t([^\r\n]+)$/u.exec(entry)
    if (!parts) invalid()
    const [,oid,name]=parts
    if (match(name)) invalid()
    return {oid,name}
  })
  let size=0,count=0
  for(const {oid,name} of entries) {
    const data=git('show','--no-textconv','--no-ext-diff',oid)
    size+=data.length
    if(size>128*1024*1024) invalid()
    if (name.endsWith('.png')) { inspectPng(data); continue }
    if (data.includes(0)) invalid()
    let body=text(data)
    if (name==='.github/workflows/guide.yml') {
      const lines=body.split(/\r?\n/)
      if (sha(lines[83]??'')!=='d3566d55bb190018b717efe7c31672ac2109c352cc32c4b6b9047cce744560be') invalid()
      lines[83]=''
      body=lines.join('\n')
    }
    if (match(body)) count++
  }
  if (count) throw Error('Publication review failed for '+count+' files')
  console.log('Reviewed '+rows.length+' tracked files.')
}

try {
  const match=patterns(readFileSync(0))
  const tip=process.argv[2]
  if (!/^[a-f0-9]{40}$/.test(tip)) invalid()
  inspect(tip,match)
} catch {
  console.error('Publication check incomplete or rejected. Review the source and protected policy locally.')
  process.exitCode=1
}
