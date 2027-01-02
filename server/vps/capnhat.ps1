# Cập nhật máy chủ phòng đấu: chỉ thay room.mjs rồi bật lại tác vụ PickleRoom. Không đụng tới Caddy hay trang web nào.
param([string]$Dir = 'C:\PickleRoom', [int]$Port = 8790, [switch]$NoTask)
$ErrorActionPreference = 'Stop'; $here = Split-Path -Parent $MyInvocation.MyCommand.Path; $src = Join-Path $Dir 'room.mjs'; $exe = Join-Path $Dir 'bun.exe'; $old = Join-Path $Dir 'room.cu.mjs'
function Stop-Room { if (-not $NoTask) { Stop-ScheduledTask -TaskName 'PickleRoom' }; Get-CimInstance Win32_Process -Filter "Name='bun.exe'" | Where-Object { $_.ExecutablePath -eq $exe } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }; Start-Sleep 1 }
function Start-Room { if ($NoTask) { Start-Process $exe -ArgumentList 'room.mjs' -WorkingDirectory $Dir -WindowStyle Hidden } else { Start-ScheduledTask -TaskName 'PickleRoom' } }
function Alive { foreach ($i in 1..20) { Start-Sleep -Milliseconds 500; try { return (Invoke-WebRequest "http://127.0.0.1:$Port/health" -UseBasicParsing -TimeoutSec 3).Content } catch { } }; return $null }
Write-Host "`nCẬP NHẬT MÁY CHỦ PHÒNG ĐẤU`n"
if (-not (Test-Path $src) -or -not (Test-Path $exe)) { Write-Host "Chưa thấy máy chủ ở $Dir. Chưa làm gì cả, hãy chụp màn hình gửi lại." -ForegroundColor Red; exit 1 }
Copy-Item $src $old -Force; Stop-Room; Copy-Item (Join-Path $here 'room.mjs') $src -Force; Start-Room; $h = Alive
if ($h) { Write-Host "Đang chạy: $h"; Write-Host "`n  XONG. Có thể đóng cửa sổ này.`n" -ForegroundColor Green; exit 0 }
Stop-Room; Copy-Item $old $src -Force; Start-Room; $h = Alive
Write-Host "Bản mới không chạy lên được, đã trả lại bản cũ. $h  Hãy chụp màn hình gửi lại." -ForegroundColor Red; exit 1
