# MongoDB Seed ID Converter
# Visual Studio 2026 Developer PowerShell v18.12.0

$MappingFile = Join-Path $PWD "id_mapping.json"

$IgnoredFields = @(
    "warehouseid",
    "dispatch_id"
)

# Load existing mappings
$IdMap = @{}

if (Test-Path $MappingFile) {

    try {

        $existing =
            Get-Content $MappingFile -Raw |
            ConvertFrom-Json -AsHashtable

        foreach ($key in $existing.Keys) {
            $IdMap[$key] = $existing[$key]
        }
    }
    catch {
        Write-Warning "Unable to load $MappingFile"
    }
}

# Track generated ObjectIds

$UsedIds = [System.Collections.Generic.HashSet[string]]::new()

foreach ($value in $IdMap.Values) {
    $null = $UsedIds.Add($value)
}

function New-MongoObjectId {

    while ($true) {

        $bytes = [byte[]]::new(12)

        [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)

        $id = (($bytes | ForEach-Object {
            $_.ToString("x2")
        }) -join '')

        if (-not $UsedIds.Contains($id)) {

            $null = $UsedIds.Add($id)

            return $id
        }
    }
}

function Get-MappedId {

    param(
        [string]$Value
    )

    if ([string]::IsNullOrWhiteSpace($Value)) {
        return New-MongoObjectId
    }

    if ($IdMap.ContainsKey($Value)) {
        return $IdMap[$Value]
    }

    $newId = New-MongoObjectId

    $IdMap[$Value] = $newId

    return $newId
}

function Should-ReplaceProperty {

    param(
        [string]$PropertyName
    )

    $name = $PropertyName.ToLowerInvariant()

    if ($IgnoredFields -contains $name) {
        return $false
    }

    if ($name -eq '$oid') {
        return $true
    }

    if ($name -like '*ids') {
        return $true
    }

    if ($name -like '*id') {
        return $true
    }

    return $false
}

function Convert-Value {

    param($Value)

    if ($null -eq $Value) {
        return $null
    }

    return Get-MappedId ([string]$Value)
}

function Process-Node {

    param($Node)

    if ($null -eq $Node) {
        return
    }

    if ($Node -is [System.Collections.IDictionary]) {

        foreach ($key in @($Node.Keys)) {

            $value = $Node[$key]

            #
            # $oid
            #
            if ($key -eq '$oid') {

                if ($value -is [string]) {

                    $Node[$key] = Convert-Value $value
                }

                continue
            }

            #
            # *Ids arrays
            #
            if (
                $key.ToLowerInvariant() -like '*ids' -and
                -not ($IgnoredFields -contains $key.ToLowerInvariant())
            ) {

                if (
                    $value -is [System.Collections.IEnumerable] -and
                    $value -isnot [string]
                ) {

                    $newArray = @()

                    foreach ($item in $value) {

                        if ($item -is [string] -or
                            $item -is [int] -or
                            $item -is [long]) {

                            $newArray += (Convert-Value $item)
                        }
                        elseif ($item -is [System.Collections.IDictionary]) {

                            Process-Node $item
                            $newArray += $item
                        }
                    }

                    $Node[$key] = $newArray
                    continue
                }
            }

            #
            # parentId, registryId, resourceId, etc.
            #
            if (Should-ReplaceProperty $key) {

                if (
                    $value -is [string] -or
                    $value -is [int] -or
                    $value -is [long]
                ) {

                    $Node[$key] =
                        Convert-Value $value

                    continue
                }
            }

            Process-Node $value
        }
    }
    elseif (
        $Node -is [System.Collections.IEnumerable] -and
        $Node -isnot [string]
    ) {

        foreach ($item in $Node) {
            Process-Node $item
        }
    }
}

# Process every JSON file except the mapping file

$files =
    Get-ChildItem `
        -Path $PWD `
        -Filter "*.json" `
        -File |
    Where-Object {
        $_.Name -ne "id_mapping.json"
    }

foreach ($file in $files) {

    Write-Host "Processing $($file.Name)..."

    try {

        $json =
            Get-Content $file.FullName -Raw |
   ConvertFrom-Json -AsHashtable

        Process-Node $json

        $json |
            ConvertTo-Json -Depth 200 |
            Set-Content $file.FullName -Encoding UTF8

        Write-Host "  SUCCESS"
    }
    catch {

        Write-Warning "  FAILED: $($file.Name)"
        Write-Warning $_.Exception.Message
    }
}

# Save mappings

$IdMap |
    ConvertTo-Json -Depth 50 |
    Set-Content $MappingFile -Encoding UTF8

Write-Host ""
Write-Host "Completed."
Write-Host "Mappings: $($IdMap.Count)"
Write-Host "File: $MappingFile"