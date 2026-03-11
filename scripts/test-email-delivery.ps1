[CmdletBinding()]
param(
    [string]$BaseUrl = "http://localhost:5032",
    [string]$ClientName = "Email Local Test Client",
    [switch]$SkipMailHogSetup
)

$ErrorActionPreference = "Stop"

function Invoke-Api {
    param(
        [Parameter(Mandatory = $true)][string]$Method,
        [Parameter(Mandatory = $true)][string]$Path,
        [object]$Body
    )

    $uri = "$BaseUrl$Path"
    if ($null -ne $Body) {
        $json = $Body | ConvertTo-Json -Depth 8
        return Invoke-RestMethod -Method $Method -Uri $uri -ContentType "application/json" -Body $json
    }

    return Invoke-RestMethod -Method $Method -Uri $uri
}

function Assert-ApiReachable {
    try {
        $null = Invoke-WebRequest -Uri "$BaseUrl/openapi/v1.json" -UseBasicParsing -TimeoutSec 5
    }
    catch {
        throw "API is not reachable at $BaseUrl. Start LeadDistribution.API before running this script."
    }
}

function Upsert-EmailClient {
    $clientPayload = @{
        clientName = $ClientName
        deliveryMethod = "EMAIL"
        format = "JSON"
        validationPolicy = @{
            requireEmail = $true
            requirePhone = $false
            allowedSources = @("Web", "Organic")
        }
        emailDeliveryConfig = @{
            smtpHost = "localhost"
            smtpPort = 1025
            useSsl = $false
            fromEmail = "leads@test.local"
            toEmail = "qa-inbox@test.local"
        }
    }

    $clients = Invoke-Api -Method GET -Path "/api/clients"
    $existing = $clients | Where-Object { $_.clientName -eq $ClientName } | Select-Object -First 1

    if ($existing) {
        $updated = Invoke-Api -Method PUT -Path "/api/clients/$($existing.clientId)" -Body $clientPayload
        return $updated
    }

    $created = Invoke-Api -Method POST -Path "/api/clients" -Body $clientPayload
    return $created
}

function Create-TestLead {
    param(
        [string]$Source = "Web"
    )

    $leadPayload = @{
        firstName = "Email"
        lastName = "Scenario"
        email = "scenario@test.local"
        phone = "9999999999"
        source = $Source
    }

    return Invoke-Api -Method POST -Path "/api/leads" -Body $leadPayload
}

function Process-Leads {
    return Invoke-Api -Method POST -Path "/api/leads/process"
}

function Run-NegativeSmtpPortScenario {
    param(
        [int]$ClientId
    )

    $invalidPayload = @{
        clientName = $ClientName
        deliveryMethod = "EMAIL"
        format = "JSON"
        validationPolicy = @{
            requireEmail = $true
            requirePhone = $false
            allowedSources = @("Web", "Organic")
        }
        emailDeliveryConfig = @{
            smtpHost = "localhost"
            smtpPort = 9999
            useSsl = $false
            fromEmail = "leads@test.local"
            toEmail = "qa-inbox@test.local"
        }
    }

    $restorePayload = @{
        clientName = $ClientName
        deliveryMethod = "EMAIL"
        format = "JSON"
        validationPolicy = @{
            requireEmail = $true
            requirePhone = $false
            allowedSources = @("Web", "Organic")
        }
        emailDeliveryConfig = @{
            smtpHost = "localhost"
            smtpPort = 1025
            useSsl = $false
            fromEmail = "leads@test.local"
            toEmail = "qa-inbox@test.local"
        }
    }

    Invoke-Api -Method PUT -Path "/api/clients/$ClientId" -Body $invalidPayload | Out-Null
    $negativeLead = Create-TestLead -Source "Web"
    $negativeProcess = Process-Leads
    Invoke-Api -Method PUT -Path "/api/clients/$ClientId" -Body $restorePayload | Out-Null

    return @{
        lead = $negativeLead
        process = $negativeProcess
    }
}

if (-not $SkipMailHogSetup) {
    & "$PSScriptRoot/setup-mailhog.ps1"
}

Assert-ApiReachable

$client = Upsert-EmailClient
$happyLead = Create-TestLead -Source "Web"
$happyProcess = Process-Leads
$negative = Run-NegativeSmtpPortScenario -ClientId $client.clientId
$filteredLead = Create-TestLead -Source "NotAllowedSource"
$filteredProcess = Process-Leads

$summary = [ordered]@{
    BaseUrl = $BaseUrl
    ClientId = $client.clientId
    HappyPath = @{
        LeadId = $happyLead.leadId
        AssignedClientCount = $happyLead.assignedClientCount
        ProcessResult = $happyProcess
    }
    SmtpFailurePath = @{
        LeadId = $negative.lead.leadId
        AssignedClientCount = $negative.lead.assignedClientCount
        ProcessResult = $negative.process
    }
    SourceFilteredPath = @{
        LeadId = $filteredLead.leadId
        AssignedClientCount = $filteredLead.assignedClientCount
        ProcessResult = $filteredProcess
    }
    MailHogUi = "http://localhost:8025"
}

$summary | ConvertTo-Json -Depth 10
