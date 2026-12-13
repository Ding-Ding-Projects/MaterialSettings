$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
$permitted = '/s','--silent','--run','--test','--portable','--package','--docs','--pdf','--companions'
foreach ($option in $args) { if ($option -notin $permitted) { throw "Unknown build option $option" } }
New-Item -ItemType Directory -Path artifacts -Force | Out-Null
& "$PSScriptRoot\WriteIcon.ps1" -Destination (Join-Path (Get-Location) 'artifacts\Settings.ico')
$portable = $args -contains '--portable' -or $args -contains '--package'
$project = 'src\MaterialSettings\MaterialSettings.csproj'
$destination = 'src\MaterialSettings\bin\Release\net10.0-windows10.0.19041.0'
$revision = 'unversioned'
$updated = ''
if ((Test-Path -LiteralPath '.git') -and (Get-Command git.exe -ErrorAction SilentlyContinue)) {
    $revision = & git.exe rev-parse --verify HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Unable to determine the source revision.' }
    $updated = & git.exe log -1 --format=%cI HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Unable to read the revision date.' }
    $pending = & git.exe status --porcelain=v1 --untracked-files=normal -- src scripts build.bat global.json
    if ($LASTEXITCODE) { throw 'Unable to determine build inputs.' }
    if ($pending) { $revision += '-modified' }
}
if (!(Test-Path -LiteralPath '.git') -and (Test-Path -LiteralPath 'source-manifest.json')) {
    $snapshot = Get-Content -Raw -LiteralPath 'source-manifest.json' | ConvertFrom-Json
    if ($snapshot.revision -notmatch '^[a-f0-9]{40}$') { throw 'Missing source bundle revision.' }
    $revision = $snapshot.revision
    $updated = ([DateTimeOffset]::Parse([string]$snapshot.updated)).ToString('o')
}
$props = @('-c','Release','--no-restore','--nologo',"-p:SourceRevisionId=$revision","-p:SourceUpdated=$updated")
if ($portable) {
    $destination = 'artifacts\portable'
    & dotnet.exe publish $project @props -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o $destination
} else {
    & dotnet.exe build MaterialSettings.slnx @props
}
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$exe = (Resolve-Path -LiteralPath (Join-Path $destination 'MaterialSettings.exe')).Path
New-Item -ItemType Directory -Path artifacts -Force | Out-Null
function Get-FileDigest([string]$File) {
    $algorithm = [Security.Cryptography.SHA256]::Create()
    $stream = [IO.File]::OpenRead($File)
    try { return [BitConverter]::ToString($algorithm.ComputeHash($stream)).Replace('-','').ToLowerInvariant() }
    finally { $stream.Dispose(); $algorithm.Dispose() }
}
[ordered]@{
    revision=$revision
    updated=$updated
    built=[DateTimeOffset]::UtcNow.ToString('o')
    portable=$portable
    sha256=Get-FileDigest $exe
    implementationSha256=if ($portable) { Get-FileDigest $exe } else { Get-FileDigest ([IO.Path]::ChangeExtension($exe, '.dll')) }
    length=(Get-Item -LiteralPath $exe).Length
} | ConvertTo-Json | Set-Content artifacts\build.json -Encoding UTF8
if ($args -contains '--test') {
    & dotnet.exe 'tests\MaterialSettings.Tests\bin\Release\net10.0-windows10.0.19041.0\MaterialSettings.Tests.dll'
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($args -contains '--docs' -or $args -contains '--pdf' -or $args -contains '--companions') {
    & dotnet.exe build tools\GuideCompiler\GuideCompiler.csproj @props
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
    if (!$updated) { $updated = 'unavailable' }
    & dotnet.exe tools\GuideCompiler\bin\Release\net10.0-windows10.0.19041.0\GuideCompiler.dll $revision $updated
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($args -contains '--pdf') {
    & ".\artifacts\guide-tools\Scripts\python.exe" scripts\guide_pdf.py
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($args -contains '--companions') {
    & node.exe companions\package.cjs
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
    if ($args -contains '--pdf' -and $revision -match '^[0-9a-f]{40}$') {
        $root = (Get-Location).Path
        . "$PSScriptRoot\Release.ps1"
        $confirmed = @()
        foreach ($file in Get-ReadingFiles) {
            $confirmed += [ordered]@{name=(Split-Path -Leaf $file);sha256=(Get-Digest $file)}
        }
        [ordered]@{revision=$revision;files=$confirmed} | ConvertTo-Json -Depth 4 |
            Set-Content -LiteralPath artifacts\reading.json -Encoding UTF8
        if (!(Test-ReadingAssets $revision)) {throw 'Could not verify reading assets.'}
    }
}
if ($args -contains '--run') { Start-Process -FilePath $exe -WorkingDirectory (Split-Path -Parent $exe) }
Write-Host "Built $exe"
exit 0
