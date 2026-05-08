$projectRoot = Join-Path $PSScriptRoot ".."

function Get-CodeMetrics {
    param(
        [string]$Scope,
        [string[]]$Roots,
        [bool]$IncludeCocomo
    )

    $files = @()
    foreach ($root in $Roots) {
        if (Test-Path $root) {
            $files += Get-ChildItem -Path $root -Filter *.cs -Recurse | Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\' }
        }
    }

    $totalLoc = 0
    $commentedLines = 0
    $sourceLoc = 0

    foreach ($file in $files) {
        $lines = Get-Content $file.FullName
        $totalLoc += $lines.Count
        $commentedLines += ($lines | Where-Object { $_ -match '^\s*(//|///|/\*|\*)' }).Count
        $sourceLoc += ($lines | Where-Object { $_ -match '\S' -and $_ -notmatch '^\s*(//|///|/\*|\*)' }).Count
    }

    $documentationRatio = if ($commentedLines -gt 0) { [math]::Round($totalLoc / $commentedLines, 2) } else { "Undefined" }
    $kloc = $sourceLoc / 1000

    $result = [ordered]@{
        Scope = $Scope
        Files = $files.Count
        TotalLOC = $totalLoc
        SourceLOC = $sourceLoc
        CommentedLines = $commentedLines
        DocumentationRatio = $documentationRatio
    }

    if ($IncludeCocomo) {
        $effort = 2.4 * [math]::Pow($kloc, 1.05)
        $time = 2.5 * [math]::Pow($effort, 0.38)
        $people = $effort / $time

        $result.CocomoMode = "Basic Organic"
        $result.KLOC = [math]::Round($kloc, 3)
        $result.EffortPersonMonths = [math]::Round($effort, 2)
        $result.DevelopmentTimeMonths = [math]::Round($time, 2)
        $result.AverageStaff = [math]::Round($people, 2)
    }

    [pscustomobject]$result
}

$sourceRoot = Join-Path $projectRoot "src\FastSocieties.WinForms"
$testRoot = Join-Path $projectRoot "tests\FastSocieties.Tests"

Get-CodeMetrics -Scope "Application source (COCOMO scope)" -Roots @($sourceRoot) -IncludeCocomo $true | Format-List
Get-CodeMetrics -Scope "Application plus automated tests" -Roots @($sourceRoot, $testRoot) -IncludeCocomo $false | Format-List
