<#
.SYNOPSIS
    Fetches official FEMA NIMS resources from the public RTLT catalog and saves them as JSON.
.DESCRIPTION
    Paginates through https://rtlt.preptoolkit.fema.gov/Public/Combined, extracts ID, Type,
    Name, Branch (Discipline), and Category, and outputs a structured JSON file.
#>

$BaseUrl = "https://rtlt.preptoolkit.fema.gov/Public/Combined"
$OutputFile = ".\nims_resources.json"
$AllResources = [System.Collections.Generic.List[PSCustomObject]]::new()

# Force TLS 1.2 for secure government endpoints
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$Page = 1
$KeepFetching = $true

Write-Host "Starting FEMA NIMS RTLT catalog extraction..." -ForegroundColor Cyan

while ($KeepFetching) {
    $Url = "$BaseUrl`?page=$Page"
    Write-Host "Fetching page $Page..." -NoNewline

    try {
        $Response = Invoke-WebRequest -Uri $Url -UseBasicParsing -ErrorAction Stop
        $Html = $Response.Content
    }
    catch {
        Write-Warning "`nFailed to retrieve page $Page : $_"
        break
    }

    # Match all table rows <tr>...</tr>
    $RowMatches = [regex]::Matches($Html, '(?si)<tr[^>]*>(.*?)</tr>')
    $PageItemCount = 0

    foreach ($Row in $RowMatches) {
        $RowHtml = $Row.Groups[1].Value

        # Skip header rows
        if ($RowHtml -match '(?si)<th') { continue }

        # Extract all <td> cells in the row
        $CellMatches = [regex]::Matches($RowHtml, '(?si)<td[^>]*>(.*?)</td>')

        # RTLT Combined table columns:
        # [0] FEMA ID | [1] Document Type | [2] Name | [3] Discipline (Branch) | [4] Category | [5] Status | [6] Actions
        if ($CellMatches.Count -ge 5) {
            # Helper to strip HTML tags and decode HTML entities
            $Clean = {
                param($RawText)
                $NoTags = $RawText -replace '(?si)<[^>]+>', ' '
                $Decoded = [System.Net.WebUtility]::HtmlDecode($NoTags)
                return ($Decoded -replace '\s+', ' ').Trim()
            }

            $FemaId   = & $Clean $CellMatches[0].Groups[1].Value
            $DocType  = & $Clean $CellMatches[1].Groups[1].Value
            $Name     = & $Clean $CellMatches[2].Groups[1].Value
            $Branch   = & $Clean $CellMatches[3].Groups[1].Value
            $Category = & $Clean $CellMatches[4].Groups[1].Value

            # Ensure row contains valid data
            if (-not [string]::IsNullOrWhiteSpace($Name)) {
                $AllResources.Add([PSCustomObject]@{
                    id       = $FemaId
                    name     = $Name
                    type     = $DocType
                    branch   = $Branch
                    category = $Category
                })
                $PageItemCount++
            }
        }
    }

    Write-Host " Found $PageItemCount items." -ForegroundColor Green

    # Stop when a page returns no resource rows
    if ($PageItemCount -eq 0) {
        $KeepFetching = $false
    }
    else {
        $Page++
        # Polite delay to avoid rate-limiting
        Start-Sleep -Milliseconds 350
    }
}

# Export collected objects to formatted JSON
$AllResources | ConvertTo-Json -Depth 4 | Out-File -FilePath $OutputFile -Encoding UTF8

Write-Host "`nDone! Saved $($AllResources.Count) NIMS resources to $OutputFile" -ForegroundColor Cyan
