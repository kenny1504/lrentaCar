param(
    [Parameter(Mandatory)][string]$ResultPath,
    [Parameter(Mandatory)][ValidatePattern('^[a-z0-9-]+$')][string]$Slug
)

$ErrorActionPreference = 'Stop'
$response = (Get-Content -LiteralPath $ResultPath -Raw | ConvertFrom-Json -Depth 100).result
$result = if ($response.structuredContent) { $response.structuredContent } else {
    $response.content[0].text | ConvertFrom-Json -Depth 100
}
$screen = @($result.outputComponents | Where-Object design | ForEach-Object { $_.design.screens })[-1]
if (-not $screen.name.StartsWith('projects/10043224681305327462/screens/')) {
    throw 'El resultado no pertenece al proyecto de propuestas de L Rent A Car.'
}
$designDirectory = Join-Path $PSScriptRoot 'designs'
New-Item -ItemType Directory -Path $designDirectory -Force | Out-Null
foreach ($kind in @('image', 'html')) {
    $resourceName = if ($kind -eq 'image') { $screen.screenshot.name } else { $screen.htmlCode.name }
    $argumentPath = Join-Path $PSScriptRoot "$Slug-$kind-arguments.json"
    $responsePath = Join-Path $PSScriptRoot "$Slug-$kind-response.json"
    @{ name = $resourceName } | ConvertTo-Json | Set-Content -LiteralPath $argumentPath -Encoding utf8
    & (Join-Path $PSScriptRoot 'Invoke-Stitch.ps1') -Tool 'download_file' -ArgumentsPath $argumentPath -OutputPath $responsePath
    $fileResult = (Get-Content -LiteralPath $responsePath -Raw | ConvertFrom-Json -Depth 100).result
    $file = if ($fileResult.structuredContent) { $fileResult.structuredContent } else {
        $fileResult.content[0].text | ConvertFrom-Json -Depth 100
    }
    if ($kind -eq 'image') {
        [IO.File]::WriteAllBytes((Join-Path $designDirectory "$Slug.png"), [Convert]::FromBase64String($file.image))
    } else {
        $file.html | Set-Content -LiteralPath (Join-Path $designDirectory "$Slug.html") -Encoding utf8
    }
    Remove-Item -LiteralPath $argumentPath, $responsePath
}
$feedback = @($result.outputComponents | ForEach-Object {
    if ($_.text) { $_.text }
    if ($_.suggestion) { "Sugerencia de Stitch: $($_.suggestion)" }
}) -join "`n`n"
$feedback | Set-Content -LiteralPath (Join-Path $designDirectory "$Slug-feedback.md") -Encoding utf8
@{ name = $screen.name; title = $screen.title; width = $screen.width; height = $screen.height; deviceType = $screen.deviceType; screenshot = $screen.screenshot.name; htmlCode = $screen.htmlCode.name } |
    ConvertTo-Json | Set-Content -LiteralPath (Join-Path $designDirectory "$Slug-screen.json") -Encoding utf8
Write-Output "Exportado: $Slug ($($screen.width) x $($screen.height))."
