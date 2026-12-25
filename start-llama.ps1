<#
.SYNOPSIS
  Запускает llama-server с моделью из папки models\. Остановить — Ctrl+C или закрыть окно.

.EXAMPLE
  .\start-llama.ps1                                  # Gemma-4-E4B на видеокарте
  .\start-llama.ps1 -Cpu -Threads 4                  # как на сервере: только процессор
#>
param(
    [string]$Model = 'gemma-4-E4B-it-Q4_K_M',
    [switch]$Cpu,
    [int]$Threads = 4,
    [int]$Ctx = 4096,
    [int]$Port = 8080,
    [string]$Gpu = 'Vulkan0'   # see: tools\llama\llama-server.exe --list-devices
)

$ErrorActionPreference = 'Stop'
$server = Join-Path $PSScriptRoot 'tools\llama\llama-server.exe'
$file = Join-Path $PSScriptRoot "models\$Model.gguf"
if (-not (Test-Path $server)) { throw "Не найден $server — распакуйте llama.cpp в tools\llama" }
if (-not (Test-Path $file)) { throw "Не найдена модель $file" }

$serverArgs = @('-m', $file, '--port', $Port, '-c', $Ctx, '--parallel', '1', '--no-webui', '--reasoning', 'off')
if ($Cpu) { $serverArgs += @('-ngl', '0', '-t', $Threads, '-tb', $Threads, '--device', 'none') }
else      { $serverArgs += @('-ngl', '99', '--device', $Gpu) }

Write-Host "llama-server: $Model на http://127.0.0.1:$Port (Ctrl+C — остановить)" -ForegroundColor Cyan
& $server @serverArgs
