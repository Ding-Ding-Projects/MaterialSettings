$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
$root = (Get-Location).Path
$repo = 'Ding-Ding-Projects/MaterialSettings'
$version = ([xml](Get-Content -Raw -LiteralPath 'src\MaterialSettings\MaterialSettings.csproj')).Project.PropertyGroup.Version
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Expected an explicit three-part release version.' }
$tag = "v$version"
$localOnly = $args -contains '--package-only' -or $env:GITHUB_ACTIONS -eq 'true'
foreach ($option in $args) { if ($option -notin @('/s','--silent','--package-only')) {throw "Unknown installer option $option"} }
$flags = @('--portable')
if ($args -contains '/s' -or $args -contains '--silent') { $flags += '/s' }
. "$PSScriptRoot\Release.ps1"
if (!$localOnly) {
    Assert-PublicationReady
    $tip = & git.exe rev-parse HEAD
    if (!(Test-ReadingAssets $tip)) {
        $options = @('--pdf','--companions')
        if ($flags -contains '/s') { $options += '/s' }
        & "$root\build.bat" @options
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
        if (!(Test-ReadingAssets $tip)) { throw 'Guide and build tools do not match this source revision.' }
    }
}
& "$root\build.bat" @flags
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$receipt = Get-Content -Raw -LiteralPath artifacts\build.json | ConvertFrom-Json
if (!$receipt.portable) { throw 'The desktop payload was not published as a self-contained file.' }
$exe = Join-Path $root 'artifacts\portable\MaterialSettings.exe'
if ((Get-Digest $exe) -ne $receipt.sha256) { throw 'Desktop payload changed.' }
$work = Join-Path $root ('artifacts\pack-' + [guid]::NewGuid().ToString('N'))
$inputFolder = Join-Path $work 'payload\lib\net45'
$dest = Join-Path $work 'release'
New-Item -ItemType Directory -Path $inputFolder,$dest -Force | Out-Null
Copy-Item -LiteralPath $exe -Destination $inputFolder
$events = Join-Path $inputFolder 'SetupEvents.exe'
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path -LiteralPath $compiler)) { throw 'The Windows .NET Framework compiler is unavailable.' }
& $compiler /nologo /target:winexe /optimize+ /platform:anycpu "/out:$events" "/win32icon:$root\artifacts\Settings.ico" /reference:Microsoft.CSharp.dll tools\Installer\SetupEvents.cs
if ($LASTEXITCODE -or !(Test-Path -LiteralPath $events)) { throw 'Could not compile setup events.' }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$tools = Get-SquirrelTools $work
$feed = Join-Path $work "MaterialSettings.$version.nupkg"
New-DesktopPackage (Join-Path $work 'payload') $feed $version
$client = Join-Path $tools 'Squirrel.com'
Write-Host "Packaging Material Settings $version using Squirrel.Windows 2.0.1"
& $client --releasify $feed --releaseDir $dest --no-msi --no-delta "--setupIcon=$root\artifacts\Settings.ico"
if ($LASTEXITCODE) { throw "Squirrel.Windows packaging stopped ($LASTEXITCODE)." }
$full = "MaterialSettings-$version-full.nupkg"
$expected = @('Setup.exe','RELEASES',$full)
foreach ($name in $expected) {
    $item = Get-Item -LiteralPath (Join-Path $dest $name)
    if ($item.Length -le 0) { throw "Empty release file $name" }
}
$installed = [IO.Compression.ZipFile]::OpenRead((Join-Path $dest $full))
try {
    foreach ($name in @('MaterialSettings.exe','SetupEvents.exe')) {
        $entry = $installed.Entries | Where-Object { $_.FullName.Replace('\','/') -eq "lib/net45/$name" }
        if (!$entry) { throw "Package missing $name" }
        $stream = $entry.Open()
        try { $hash = Get-StreamDigest $stream } finally { $stream.Dispose() }
        if ($hash -ne (Get-Digest (Join-Path $inputFolder $name))) { throw "Payload mismatch: $name" }
    }
} finally { $installed.Dispose() }
$releaseLine = (Get-Content (Join-Path $dest 'RELEASES') | Where-Object { $_ -like "* $full *" })
$packageFile = Join-Path $dest $full
if (!$releaseLine -or $releaseLine.Split(' ')[0] -ne (Get-Digest $packageFile 'SHA1') -or [long]$releaseLine.Split(' ')[2] -ne (Get-Item $packageFile).Length) {
    throw 'The Squirrel feed does not describe the packaged payload.'
}
$final = Join-Path $root 'artifacts\installer'
if (Test-Path -LiteralPath $final) {
    $existing = Get-Item -LiteralPath $final -Force
    if (($existing.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or !(Test-Path (Join-Path $final 'RELEASES'))) {
        throw 'Refusing to replace an unrelated output directory.'
    }
    Move-Item -LiteralPath $final -Destination (Join-Path $work 'previous-installer')
}
Move-Item -LiteralPath $dest -Destination $final
$assets = @()
foreach ($name in $expected) {
    $file = Join-Path $final $name
    $assets += [ordered]@{name=$name;sha256=(Get-Digest $file);size=(Get-Item $file).Length}
}
$manifest = [ordered]@{revision=$receipt.revision;version=$version;published=$false;assets=$assets}
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath artifacts\installer.json -Encoding UTF8
if (!$localOnly) {
    Assert-PublicationReady
    $inputs = @($expected | ForEach-Object { Join-Path $final $_ })
    $inputs += $exe
    if (!(Test-ReadingAssets $receipt.revision)) { throw 'Reading assets changed.' }
    $inputs += @(Get-ReadingFiles)
    $source = Get-Content -Raw _site\version.json | ConvertFrom-Json
    if ($source.revision -ne $receipt.revision) { throw 'Build the documentation for this revision first.' }
    Publish-DesktopRelease $inputs $receipt.revision
    $manifest.published = $true
    $manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath artifacts\installer.json -Encoding UTF8
}
Write-Host "Verified installer files for $version. Published: $($manifest.published)"
exit 0
