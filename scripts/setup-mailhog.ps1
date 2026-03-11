[CmdletBinding()]
param(
    [string]$Version = "v1.0.1",
    [int]$SmtpPort = 1025,
    [int]$UiPort = 8025,
    [switch]$DownloadOnly
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$toolsDir = Join-Path $repoRoot ".tools"
$mailhogDir = Join-Path $toolsDir "mailhog"
$exePath = Join-Path $mailhogDir "MailHog_windows_amd64.exe"

New-Item -ItemType Directory -Force $mailhogDir | Out-Null

if (-not (Test-Path $exePath)) {
    $url = "https://github.com/mailhog/MailHog/releases/download/$Version/MailHog_windows_amd64.exe"
    Write-Host "Downloading MailHog from $url"
    try {
        Invoke-WebRequest -Uri $url -OutFile $exePath
    }
    catch {
        Write-Warning "Invoke-WebRequest failed. Falling back to curl.exe with insecure TLS for local test setup."
        & curl.exe -k -L $url -o $exePath
        if ($LASTEXITCODE -ne 0) {
            throw "MailHog download failed via curl.exe."
        }
    }
}

$running = Get-Process -Name "MailHog_windows_amd64" -ErrorAction SilentlyContinue
if ($running) {
    Write-Host "MailHog is already running. UI: http://localhost:$UiPort SMTP: localhost:$SmtpPort"
    return
}

if ($DownloadOnly) {
    Write-Host "Downloaded MailHog binary to $exePath"
    return
}

Start-Process -FilePath $exePath -ArgumentList "-ui-bind-addr=0.0.0.0:$UiPort", "-smtp-bind-addr=0.0.0.0:$SmtpPort" -WorkingDirectory $mailhogDir | Out-Null
Start-Sleep -Seconds 2

try {
    $null = Invoke-WebRequest -Uri "http://localhost:$UiPort" -UseBasicParsing -TimeoutSec 5
    Write-Host "MailHog started successfully. UI: http://localhost:$UiPort SMTP: localhost:$SmtpPort"
}
catch {
    Write-Warning "MailHog process started, but UI check failed. Open http://localhost:$UiPort manually."
}
