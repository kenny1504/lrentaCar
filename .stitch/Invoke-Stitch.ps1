param(
    [Parameter(Mandatory)][string]$Tool,
    [string]$ArgumentsPath,
    [Parameter(Mandatory)][string]$OutputPath
)

$ErrorActionPreference = 'Stop'
$stitchApiKey = [Environment]::GetEnvironmentVariable('STITCH_API_KEY', 'Process')
if ([string]::IsNullOrWhiteSpace($stitchApiKey)) {
    $stitchApiKey = [Environment]::GetEnvironmentVariable('STITCH_API_KEY', 'User')
}
if ([string]::IsNullOrWhiteSpace($stitchApiKey)) {
    throw 'Falta STITCH_API_KEY en el entorno del proceso o del usuario.'
}

$toolArguments = if ($ArgumentsPath) {
    Get-Content -LiteralPath $ArgumentsPath -Raw | ConvertFrom-Json -AsHashtable
} else { @{} }
$request = @{
    jsonrpc = '2.0'
    id = 1
    method = 'tools/call'
    params = @{ name = $Tool; arguments = $toolArguments }
} | ConvertTo-Json -Depth 40 -Compress

try {
    $response = Invoke-WebRequest -Uri 'https://stitch.googleapis.com/mcp' `
        -Method Post -ContentType 'application/json' `
        -Headers @{ 'X-Goog-Api-Key' = $stitchApiKey; Accept = 'application/json, text/event-stream' } `
        -Body ([System.Text.Encoding]::UTF8.GetBytes($request)) -TimeoutSec 600
    $response.Content | Set-Content -LiteralPath $OutputPath -Encoding utf8
    $result = $response.Content | ConvertFrom-Json -Depth 80
    if ($result.error -or $result.result.isError) {
        throw "Stitch devolvió un error. Revisar el resultado sin credenciales: $OutputPath"
    }
    Write-Output "Stitch MCP: $Tool completado. Resultado: $OutputPath"
} finally {
    $stitchApiKey = $null
}
