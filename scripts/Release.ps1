function Get-StreamDigest($Stream,[string]$Algorithm='SHA256') {
    $hash = if ($Algorithm -eq 'SHA1') {[Security.Cryptography.SHA1]::Create()} else {[Security.Cryptography.SHA256]::Create()}
    try { return [BitConverter]::ToString($hash.ComputeHash($Stream)).Replace('-','').ToLowerInvariant() }
    finally { $hash.Dispose() }
}
function Get-Digest([string]$File,[string]$Algorithm='SHA256') {
    $stream = [IO.File]::OpenRead($File)
    try { return Get-StreamDigest $stream $Algorithm } finally { $stream.Dispose() }
}

function Get-SquirrelTools([string]$Work) {
    $archive = Join-Path $Work 'squirrel.windows.2.0.1.nupkg'
    $cached = Join-Path $HOME '.nuget\packages\squirrel.windows\2.0.1\squirrel.windows.2.0.1.nupkg'
    if (Test-Path -LiteralPath $cached) { Copy-Item -LiteralPath $cached -Destination $archive }
    else {
        [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
        $http = [Net.WebClient]::new()
        try { $http.DownloadFile('https://api.nuget.org/v3-flatcontainer/squirrel.windows/2.0.1/squirrel.windows.2.0.1.nupkg',$archive) }
        finally { $http.Dispose() }
    }
    if ((Get-Digest $archive) -ne '923e18abb4fd50b5a4878a39dbcd042ed3f7eb68fc0f82c0955cd5380c921ac7') { throw 'Squirrel.Windows checksum mismatch.' }
    $folder = Join-Path $Work 'package-tools'
    [IO.Compression.ZipFile]::ExtractToDirectory($archive,$folder)
    return Join-Path $folder 'tools'
}

function New-DesktopPackage([string]$Stage,[string]$Destination,[string]$ReleaseVersion) {
    $encoding = [Text.UTF8Encoding]::new($false)
    $spec = @"
<?xml version="1.0" encoding="utf-8"?>
<package xmlns="http://schemas.microsoft.com/packaging/2010/07/nuspec.xsd">
  <metadata>
    <id>MaterialSettings</id>
    <version>$ReleaseVersion</version>
    <authors>Ding Ding Projects</authors>
    <title>Material Settings</title>
    <owners>Ding Ding Projects</owners>
    <requireLicenseAcceptance>false</requireLicenseAcceptance>
    <description>Independent WPF settings workspace for Windows 11.</description>
    <projectUrl>https://github.com/Ding-Ding-Projects/MaterialSettings</projectUrl>
    <releaseNotes>See the project release page for changes and limitations.</releaseNotes>
  </metadata>
  <files><file src="lib\net45\*.exe" target="lib\net45" /></files>
</package>
"@
    [IO.File]::WriteAllText((Join-Path $Stage 'MaterialSettings.nuspec'),$spec,$encoding)
    $package = 'nuget.commandline.6.14.0.nupkg'
    $cache = Join-Path $root "artifacts\$package"
    if (!(Test-Path -LiteralPath $cache)) {
        [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
        $http = [Net.WebClient]::new()
        try { $http.DownloadFile("https://api.nuget.org/v3-flatcontainer/nuget.commandline/6.14.0/$package",$cache) }
        finally { $http.Dispose() }
    }
    if ((Get-Digest $cache) -ne '6833f1da7b0e4a72228dc2c874d61f692f5a82104efa8eefcba141109a4fc70e') { throw 'NuGet command line checksum mismatch.' }
    $out = Split-Path -Parent $Destination
    $tools = Join-Path $out 'nuget'
    [IO.Compression.ZipFile]::ExtractToDirectory($cache,$tools)
    & (Join-Path $tools 'tools\NuGet.exe') pack (Join-Path $Stage 'MaterialSettings.nuspec') -BasePath $Stage -OutputDirectory $out -NoPackageAnalysis -NonInteractive
    if ($LASTEXITCODE -or !(Test-Path -LiteralPath $Destination)) { throw 'The NuGet payload is unavailable.' }
}

function Get-ReadingFiles {
    foreach ($file in @('MaterialSettings-Guide.pdf','companions\MaterialSettings-Guide.exe','companions\MaterialSettings-Builder.exe')) {
        Join-Path $root "artifacts\$file"
    }
}

function Test-ReadingAssets([string]$Revision) {
    if ($Revision -notmatch '^[0-9a-f]{40}$') { return $false }
    try {
        $record = Get-Content -Raw -LiteralPath (Join-Path $root 'artifacts\reading.json') | ConvertFrom-Json
        if ($record.revision -ne $Revision -or $record.files.Count -ne 3) { return $false }
        foreach ($path in Get-ReadingFiles) {
            $file = Get-Item -LiteralPath $path
            $saved = @($record.files | Where-Object { $_.name -eq $file.Name })
            if ($saved.Count -ne 1 -or $file.Length -le 0 -or $saved[0].sha256 -ne (Get-Digest $path)) {return $false}
        }
        return $true
    } catch { return $false }
}

function Assert-PublicationReady {
    if (!(Get-Command gh.exe -ErrorAction SilentlyContinue)) { throw 'The GitHub CLI is required to publish.' }
    & gh.exe auth status --active --hostname github.com *> $null
    if ($LASTEXITCODE) { throw 'Sign in to the GitHub CLI before publishing.' }
    if (!(Test-Path -LiteralPath '.git')) { throw 'Publishing needs the verified project checkout. Use --package-only for a source archive.' }
    $status = & git.exe status --porcelain --untracked-files=all
    if ($LASTEXITCODE -or $status) { throw 'Save and publish all source changes before packaging a release.' }
    $branch = & git.exe branch --show-current
    $origin = & git.exe remote get-url origin
    if ($branch -ne 'main' -or $origin -notin @("https://github.com/$repo","https://github.com/$repo.git","git@github.com:$repo.git")) { throw 'The official main checkout is required.' }
    $source = & git.exe rev-parse HEAD
    $live = & git.exe ls-remote --exit-code origin refs/heads/main
    if ($LASTEXITCODE -or !$live -or $live.Split()[0] -ne $source) { throw 'The remote main revision differs. Reconcile and push first.' }
    $remoteTag = & git.exe ls-remote origin "refs/tags/$tag"
    if ($LASTEXITCODE -or $remoteTag) { throw "The tag $tag already exists or could not be checked. Use a new version." }
    $metadata = & gh.exe repo view $repo --json defaultBranchRef,visibility | ConvertFrom-Json
    if ($LASTEXITCODE -or $metadata.defaultBranchRef.name -ne 'main' -or $metadata.visibility -ne 'PUBLIC') { throw 'Unexpected destination. No files uploaded.' }
}

function Publish-DesktopRelease([string[]]$Files,[string]$Revision) {
    if ((& git.exe rev-parse HEAD) -ne $Revision) {throw 'Build revision mismatch.'}
    $hashes = @()
    foreach ($file in $Files) {
        $item = Get-Item -LiteralPath $file
        if (!$item.Length -or $item.Length -gt 1400000000) { throw 'Unexpected asset size.' }
        $hashes += "$(Get-Digest $file)  $($item.Name)"
    }
    $checksums = Join-Path $root 'artifacts\SHA256SUMS.txt'
    [IO.File]::WriteAllLines($checksums,[string[]]$hashes,[Text.UTF8Encoding]::new($false))
    $Files += $checksums
    $notes = Join-Path $root "releases\v$version.md"
    if (!(Test-Path -LiteralPath $notes)) { throw 'Add release notes before publishing.' }
    $lines = (& git.exe ls-files -- '*.cs' '*.xaml' | ForEach-Object { [IO.File]::ReadAllLines((Join-Path $root $_)).Length } | Measure-Object -Sum).Sum
    $body = [IO.File]::ReadAllText($notes) + [Environment]::NewLine + "Source revision $Revision. C# and XAML lines including tests: $lines." + [Environment]::NewLine
    $message = Join-Path $root 'artifacts\release-notes.md'
    [IO.File]::WriteAllText($message,$body,[Text.UTF8Encoding]::new($false))
    # Only the current main revision may become the default download. Slower jobs and
    # topic branches still publish immutable release files under their own tags.
    $currentMain = & git.exe ls-remote --exit-code origin 'refs/heads/main'
    if ($LASTEXITCODE -or !$currentMain) { throw 'Cannot confirm the default release channel.' }
    $channel = $currentMain.Split()[0] -eq $Revision -and
        ($env:GITHUB_ACTIONS -ne 'true' -or $env:GITHUB_REF -eq 'refs/heads/main')
    $latest = if ($channel) { '--latest' } else { '--latest=false' }
    & gh.exe release create $tag @Files --repo $repo --target $Revision --title "Material Settings $version ($tag)" --notes-file $message $latest
    if ($LASTEXITCODE) { throw 'Publication was not confirmed. Inspect the release before retrying.' }
    $release = & gh.exe release view $tag --repo $repo --json isDraft,isPrerelease,tagName,assets,url | ConvertFrom-Json
    if ($LASTEXITCODE -or $release.tagName -ne $tag -or $release.isDraft -ne $false -or $release.isPrerelease -ne $false -or $release.assets.Count -ne $Files.Length) {throw 'Release readback failed.'}
    $tagRef = & git.exe ls-remote origin "refs/tags/$tag"
    if ($LASTEXITCODE -or !$tagRef -or $tagRef.Split()[0] -ne $Revision) {throw 'Published tag mismatch.'}
    foreach ($file in $Files) {
        $item=Get-Item -LiteralPath $file
        $asset=$release.assets | Where-Object { $_.name -eq $item.Name }
        if (!$asset -or $asset.state -ne 'uploaded' -or $asset.size -ne $item.Length -or $asset.digest -ne "sha256:$(Get-Digest $file)") {
            throw "Invalid published file: $($item.Name)"
        }
    }
    Write-Host $release.url
}
