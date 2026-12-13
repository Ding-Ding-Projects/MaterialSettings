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
if ($args -contains '--portable' -or $pack) { $restoreArgs += @('--runtime','win-x64','-p:SelfContained=true') }
& dotnet.exe @restoreArgs
exit $LASTEXITCODE
