# Bootstrap the minimum supported toolset without modifying unrelated packages.
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
$silent = $args -contains '/s' -or $args -contains '--silent' -or $env:SILENT -eq '1' -or $env:CI -eq 'true'
$pack = $args -contains '--package'
function Test-DotNetSdk {
    if (-not (Get-Command dotnet.exe -ErrorAction SilentlyContinue)) { return $false }
    $version = & dotnet.exe --version 2>$null
    return $LASTEXITCODE -eq 0 -and $version -match '^10\.0\.\d+$'
}
function Update-ProcessEnvironment {
    $env:Path = @([Environment]::GetEnvironmentVariable('Path','Machine'), [Environment]::GetEnvironmentVariable('Path','User'), $env:Path) -join ';'
}
function Install-RequiredTools {
    param([string[]]$Packages)
    $principal = [Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent())
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
        if ($silent) { throw "Installation needs consent. Run build.bat interactively to install $($Packages -join ', ')." }
        $arguments = '-NoLogo -NoProfile -ExecutionPolicy RemoteSigned -File "' + $PSCommandPath + '" --bootstrap'
        if ($pack) { $arguments += ' --package' }
        if ($Packages -contains 'python314') { $arguments += ' --pdf' }
        if ($Packages -contains 'nodejs-lts') { $arguments += ' --companions' }
        $child = Start-Process -FilePath "$env:SystemRoot\System32\WindowsPowerShell\v1.0\powershell.exe" -ArgumentList $arguments -Verb RunAs -PassThru -Wait
        if ($child.ExitCode -ne 0) { throw "Dependency setup stopped ($($child.ExitCode))." }
        Update-ProcessEnvironment
        return
    }
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    if (-not (Get-Command choco.exe -ErrorAction SilentlyContinue)) {
        $url = 'https://community.chocolatey.org/install.ps1'
        $script = (Invoke-WebRequest -UseBasicParsing -Uri $url -MaximumRedirection 0 -TimeoutSec 90).Content
        & ([ScriptBlock]::Create($script))
        Update-ProcessEnvironment
    }
    & choco.exe --version
    if ($LASTEXITCODE) { throw 'Chocolatey installation could not be verified.' }
    foreach ($package in $Packages) {
        & choco.exe install $package -y --no-progress
        if ($LASTEXITCODE) { throw "Installation of $package stopped ($LASTEXITCODE)." }
    }
    Update-ProcessEnvironment
}
$missing = @()
if (-not (Test-DotNetSdk)) { $missing += 'dotnet-10.0-sdk' }
if ($pack -and -not (Get-Command gh.exe -ErrorAction SilentlyContinue)) { $missing += 'gh' }
if ($pack -and -not (Get-Command git.exe -ErrorAction SilentlyContinue)) { $missing += 'git' }
if ($args -contains '--companions' -and -not (Get-Command npm.cmd -ErrorAction SilentlyContinue)) { $missing += 'nodejs-lts' }
if ($args -contains '--pdf' -and -not (Get-Command py.exe -ErrorAction SilentlyContinue)) { $missing += 'python314' }
if ($missing.Count) { Install-RequiredTools -Packages $missing }
if (-not (Test-DotNetSdk)) { throw 'The .NET 10 SDK was not found after setup.' }
if ($pack) {
    & git.exe --version
    if ($LASTEXITCODE) { throw 'Git is unavailable.' }
    & gh.exe --version
    if ($LASTEXITCODE) { throw 'GitHub CLI is unavailable.' }
}
if ($args -contains '--bootstrap') { exit 0 }
Write-Host "Using .NET SDK $(dotnet.exe --version)"
$restoreArgs = @('restore','MaterialSettings.slnx','--nologo')
if ($args -contains '--portable' -or $pack) {
    $restoreArgs = @('restore','src\MaterialSettings\MaterialSettings.csproj','--nologo','--runtime','win-x64','-p:SelfContained=true','-p:PublishSingleFile=true','-p:NuGetLockFilePath=obj\portable.packages.lock.json')
}
& dotnet.exe @restoreArgs
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if ($args -contains '--pdf') {
    if (!(Test-Path -LiteralPath 'artifacts\guide-tools\Scripts\python.exe')) {
        & py.exe -3.14 -m venv artifacts\guide-tools
        if ($LASTEXITCODE) { throw 'The PDF tools need 64-bit Python 3.14.' }
    }
    & ".\artifacts\guide-tools\Scripts\python.exe" -m pip install --disable-pip-version-check --require-hashes --only-binary=:all: -r scripts\guide-requirements.txt
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
if ($args -contains '--docs' -or $args -contains '--pdf' -or $args -contains '--companions') {
    & dotnet.exe restore tools\GuideCompiler\GuideCompiler.csproj --nologo
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
}
exit 0
