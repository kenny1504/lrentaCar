param(
    [Parameter(Mandatory)][ValidatePattern('^[a-z0-9-]+$')][string]$Slug,
    [Parameter(Mandatory)][ValidatePattern('^[a-z0-9-]+$')][string]$ScreenSlug
)

$ErrorActionPreference = 'Stop'
$designDirectory = Join-Path $PSScriptRoot 'designs'
$screen = Get-Content -LiteralPath (Join-Path $designDirectory "$ScreenSlug-screen.json") -Raw | ConvertFrom-Json
if (-not $screen.name.StartsWith('projects/10043224681305327462/screens/')) {
    throw 'La pantalla no pertenece al proyecto de propuestas autorizado.'
}

Add-Type -AssemblyName System.Drawing
$jpegPath = Join-Path $designDirectory "$Slug-review.jpg"
$pngPath = Join-Path $designDirectory "$Slug-review.png"
$picture = [Drawing.Image]::FromFile($jpegPath)
try { $picture.Save($pngPath, [Drawing.Imaging.ImageFormat]::Png) } finally { $picture.Dispose() }

$argumentsPath = Join-Path $PSScriptRoot "$Slug-review-upload.json"
$reviewHtml = Get-Content -LiteralPath (Join-Path $designDirectory "$Slug-review.html") -Raw
# Inline original local assets so the saved Stitch HTML remains self-contained.
$reviewHtml = [regex]::Replace($reviewHtml, 'assets/([A-Za-z0-9._-]+\.(?:png|ttf))', {
    param($match)
    $assetPath = Join-Path (Join-Path $designDirectory 'assets') $match.Groups[1].Value
    if (-not (Test-Path -LiteralPath $assetPath)) { throw 'Falta un recurso local de la propuesta.' }
    $mime = if ($assetPath.EndsWith('.ttf')) { 'font/ttf' } else { 'image/png' }
    'data:' + $mime + ';base64,' + [Convert]::ToBase64String([IO.File]::ReadAllBytes($assetPath))
})
if ($reviewHtml.Contains('<script src="showroom-range-v2.js" defer></script>')) {
    $reviewScript = Get-Content -LiteralPath (Join-Path $designDirectory 'showroom-range-v2.js') -Raw
    $reviewHtml = $reviewHtml.Replace('<script src="showroom-range-v2.js" defer></script>', ('<script>' + $reviewScript + '</script>'))
}
@{
    name = $screen.name
    htmlCodeBase64 = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($reviewHtml))
    screenshotBase64 = [Convert]::ToBase64String([IO.File]::ReadAllBytes($pngPath))
    updateMask = @('html_code', 'screenshot')
} | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $argumentsPath -Encoding utf8
try {
    & (Join-Path $PSScriptRoot 'Invoke-Stitch.ps1') -Tool 'update_screen' -ArgumentsPath $argumentsPath -OutputPath (Join-Path $PSScriptRoot "$Slug-review-synced.json")
} finally {
    Remove-Item -LiteralPath $argumentsPath
}
