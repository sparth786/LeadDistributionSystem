# Email Delivery E2E Testing (Dummy SMTP)

This repo includes scripts to set up a local SMTP catcher (MailHog) and execute end-to-end email delivery scenarios against the API.

## Prerequisites

- .NET SDK installed
- API project running (`LeadDistribution.API`) on `http://localhost:5032`

Start API:

```powershell
dotnet run --project .\LeadDistributionSystem\LeadDistribution.API.csproj
```

## 1) Start MailHog locally

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup-mailhog.ps1
```

This downloads MailHog to `.tools/mailhog` (first run only) and starts:

- SMTP: `localhost:1025`
- UI: `http://localhost:8025`

## 2) Run full email test workflow

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\test-email-delivery.ps1
```

What it does:

1. Upserts client `Email Local Test Client` with `ClientEmailDeliveryConfig`:
   - `smtpHost=localhost`
   - `smtpPort=1025`
   - `useSsl=false`
2. Creates a valid lead (`source=Web`) and processes leads (happy path).
3. Updates SMTP port to `9999`, creates another lead, processes leads (failure path).
4. Restores SMTP port to `1025`.
5. Creates a lead with disallowed source (`NotAllowedSource`) and processes leads (assignment-filter path).
6. Prints JSON summary with `assignedClientCount` and `ProcessLeadsResult` for each scenario.

## 3) Validate outcomes

- Happy path:
  - `assignedClientCount >= 1`
  - `SuccessCount >= 1`
  - Email visible in `http://localhost:8025`
- SMTP failure path:
  - lead assigned to email client
  - `RetryScheduledCount` or `FailedCount` increases
- Source-filter path:
  - `assignedClientCount = 0` for disallowed source

## Optional manual API payloads

Create/update EMAIL client:

```json
{
  "clientName": "Email Local Test Client",
  "deliveryMethod": "EMAIL",
  "format": "JSON",
  "validationPolicy": {
    "requireEmail": true,
    "requirePhone": false,
    "allowedSources": ["Web", "Organic"]
  },
  "emailDeliveryConfig": {
    "smtpHost": "localhost",
    "smtpPort": 1025,
    "useSsl": false,
    "fromEmail": "leads@test.local",
    "toEmail": "qa-inbox@test.local"
  }
}
```

Missing/incomplete config scenario (expected processing failure):

```json
{
  "clientName": "Email Local Test Client",
  "deliveryMethod": "EMAIL",
  "format": "JSON",
  "validationPolicy": {
    "requireEmail": true,
    "requirePhone": false,
    "allowedSources": ["Web", "Organic"]
  },
  "emailDeliveryConfig": {
    "smtpHost": "",
    "smtpPort": 1025,
    "useSsl": false,
    "fromEmail": "leads@test.local",
    "toEmail": ""
  }
}
```
