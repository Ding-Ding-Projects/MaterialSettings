$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Set-Location -LiteralPath $root
$repo = 'Ding-Ding-Projects/MaterialSettings'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:GITHUB_REPOSITORY -ne $repo -or $env:GITHUB_REF_TYPE -ne 'branch') {
    throw 'An authorized branch publication is required.'
}
$version = ([xml](Get-Content -Raw -LiteralPath 'src\MaterialSettings\MaterialSettings.csproj')).Project.PropertyGroup.Version
$source = & git.exe rev-parse HEAD
if ($LASTEXITCODE -or $source -ne $env:GITHUB_SHA -or $source -notmatch '^[a-f0-9]{40}$') { throw 'Source revision mismatch.' }
if ($version -notmatch '^\d+\.\d+\.\d+$' -or $env:GITHUB_RUN_NUMBER -notmatch '^\d+$' -or $env:GITHUB_RUN_ATTEMPT -notmatch '^\d+$') {
    throw 'Invalid version or run identity.'
}
$tag = "v$version-build.$env:GITHUB_RUN_NUMBER.$env:GITHUB_RUN_ATTEMPT"
. "$PSScriptRoot\Release.ps1"
if (!(Test-ReadingAssets $source)) { throw 'Companion or phone edition mismatch.' }
$package = Get-Content -Raw artifacts\installer.json | ConvertFrom-Json
$desktop = Get-Content -Raw artifacts\build.json | ConvertFrom-Json
if ($package.version -ne $version -or $package.revision -ne $source -or $desktop.revision -ne $source -or !$desktop.portable) {
    throw 'Bundle source mismatch.'
}
$files = @()
foreach ($name in @('Setup.exe','RELEASES',"MaterialSettings-$version-full.nupkg")) {
    $record = @($package.assets | Where-Object name -eq $name)
    $file = Join-Path $root "artifacts\installer\$name"
    if ($record.Count -ne 1 -or $record[0].sha256 -ne (Get-Digest $file)) {throw "Installer file mismatch $name"}
    $files += $file
}
$portable = Join-Path $root 'artifacts\portable\MaterialSettings.exe'
if ((Get-Digest $portable) -ne $desktop.sha256) {throw 'Portable file mismatch.'}
$files += $portable
$files += @(Get-ReadingFiles)
$prior = & git.exe ls-remote origin "refs/tags/$tag"
if ($LASTEXITCODE -or $prior) { throw 'Cannot prove this release tag is new.' }
$started = & gh.exe api "repos/$repo/actions/runs/$env:GITHUB_RUN_ID/attempts/$env:GITHUB_RUN_ATTEMPT/jobs" --jq '[.jobs[].started_at | select(.!=null)]|min'
if ($LASTEXITCODE -or !$started) { throw 'Workflow start unavailable.' }
Publish-DesktopRelease $files $source
$finished = [DateTimeOffset]::UtcNow
$begin = [DateTimeOffset]::Parse($started)
$east = [TimeZoneInfo]::FindSystemTimeZoneById('Eastern Standard Time')
function Show-Time([DateTimeOffset]$instant) {
    $local = [TimeZoneInfo]::ConvertTime($instant, $east)
    $suffix = if ($east.IsDaylightSavingTime($local)) { 'EDT' } else { 'EST' }
    return $local.ToString('yyyy-MM-dd HH:mm:ss') + " $suffix"
}
$elapsed = ($finished - $begin).ToString('hh\:mm\:ss')
$footer = "Workflow started $(Show-Time $begin)" + "  " + [Environment]::NewLine +
    "Workflow completed $(Show-Time $finished)" + "  " + [Environment]::NewLine + "Workflow duration $elapsed"
$notesFile = Join-Path $root 'artifacts\release-notes.md'
[IO.File]::AppendAllText($notesFile, [Environment]::NewLine + $footer + [Environment]::NewLine)
& gh.exe release edit $tag --repo $repo --notes-file $notesFile
if ($LASTEXITCODE) { throw 'Could not record workflow timing.' }
$readback = & gh.exe release view $tag --repo $repo --json body,isDraft,isPrerelease | ConvertFrom-Json
if ($LASTEXITCODE -or $readback.isDraft -or $readback.isPrerelease -or !$readback.body.Contains("Workflow duration $elapsed")) {
    throw 'Release timing readback failed.'
}
