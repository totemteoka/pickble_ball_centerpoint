# Cài máy chủ phòng đấu Pickleball Center Point lên máy Windows đang chạy Caddy.
# Chỉ thêm: thư mục C:\PickleRoom, một tác vụ tự chạy, và một đoạn có đánh dấu trong Caddyfile. Không đụng tới trang web đang có.
# Gỡ: chạy go-bo.cmd. Chạy lại caidat.cmd bao nhiêu lần cũng được.
param([string]$Dir = 'C:\PickleRoom', [string]$Site = 'play.pickleballcenterpoint.online', [int]$Port = 8790, [string]$Caddyfile = '', [string]$CaddyExe = '', [switch]$Remove, [switch]$NoTask, [switch]$NoWait)
$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue'; $Task = 'PickleRoom'; $from = '# >>> PickleRoom'; $to = '# <<< PickleRoom'
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch {}
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
# cửa sổ lệnh trên máy chủ thường thiếu phông tiếng Việt: in ra màn hình thì bỏ dấu
function Write-Host([Parameter(Position = 0)]$s = '', $ForegroundColor) { $t = ("$s".Normalize([Text.NormalizationForm]::FormD) -replace '\p{Mn}', '').Replace([string][char]0x111, 'd').Replace([string][char]0x110, 'D'); if ($ForegroundColor) { Microsoft.PowerShell.Utility\Write-Host $t -ForegroundColor $ForegroundColor } else { Microsoft.PowerShell.Utility\Write-Host $t } }
function Good($s) { Write-Host "  [OK]   $s" -ForegroundColor Green }
function Info($s) { Write-Host "  $s" }
function Bad($s) { Write-Host "  [LOI]  $s" -ForegroundColor Red }
function Fetch($u) { try { return (Invoke-WebRequest -UseBasicParsing -TimeoutSec 8 -Uri $u).Content } catch { return $null } }
# chạy một lệnh ngoài, trả về mã thoát và chữ nó in ra
function Run($exe, [string[]]$a) { $old = $ErrorActionPreference; $ErrorActionPreference = 'Continue'; $out = (& $exe @a 2>&1 | ForEach-Object { "$_" }) -join "`n"; $code = $LASTEXITCODE; $ErrorActionPreference = $old; return @{ code = $code; out = $out } }

# Tìm Caddy đang chạy và file cấu hình của nó
function Find-Caddy {
    if ($CaddyExe) { return @{ exe = $CaddyExe; cfg = $Caddyfile; json = $false; found = (Test-Path -LiteralPath $Caddyfile) } }
    $p = @(Get-CimInstance Win32_Process -Filter "Name like 'caddy%.exe'" | Where-Object { $_.ExecutablePath })
    if (-not $p) { return $null }
    $exe = $p[0].ExecutablePath; $cfg = $Caddyfile; $json = $false
    if (-not $cfg -and $p[0].CommandLine -match '--?config[ =]+("([^"]+)"|(\S+))') { $cfg = if ($Matches[2]) { $Matches[2] } else { $Matches[3] } }
    if ($cfg -and -not [IO.Path]::IsPathRooted($cfg)) { $cfg = Join-Path (Split-Path $exe) $cfg }
    if (-not $cfg) { $cfg = Join-Path (Split-Path $exe) 'Caddyfile' }
    if ($cfg -match '\.json$') { $json = $true }
    return @{ exe = $exe; cfg = $cfg; json = $json; id = $p[0].ProcessId; many = $p.Count; found = (Test-Path -LiteralPath $cfg) }
}
function Strip($text) { return [regex]::Replace($text, "(?s)\r?\n?" + [regex]::Escape($from) + ".*?" + [regex]::Escape($to) + "[^\r\n]*\r?\n?", "`r`n") }
# Ai bật Caddy: dịch vụ Windows, tác vụ tự chạy, hay thứ khác. Chỉ nhận khi chắc chắn nó chỉ lo mỗi Caddy.
function Find-Owner($c) {
    $me = Get-CimInstance Win32_Process -Filter "ProcessId=$($c.id)"; $svc = Get-CimInstance Win32_Service | Where-Object { $_.ProcessId -eq $c.id } | Select-Object -First 1
    if (-not $svc -and $me.ParentProcessId) {
        $kids = @(Get-CimInstance Win32_Process -Filter "ParentProcessId=$($me.ParentProcessId)" | Where-Object { $_.Name -ne 'conhost.exe' })
        if ($kids.Count -eq 1) { $svc = @(Get-CimInstance Win32_Service | Where-Object { $_.ProcessId -eq $me.ParentProcessId }); $svc = if ($svc.Count -eq 1 -and $svc[0].PathName -notmatch 'svchost') { $svc[0] } else { $null } }
    }
    if ($svc) { return @{ kind = 'dịch vụ'; name = $svc.Name } }
    $t = @(Get-ScheduledTask | Where-Object { $_.State -eq 'Running' -and @($_.Actions).Count -eq 1 -and "$($_.Actions[0].Execute)".Trim('"') -eq $c.exe })
    if ($t.Count -eq 1) { return @{ kind = 'tác vụ'; name = $t[0].TaskName; path = $t[0].TaskPath } }
    return $null
}
function Ports { $ids = @(Get-CimInstance Win32_Process -Filter "Name like 'caddy%.exe'" | ForEach-Object { $_.ProcessId }); return @(Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object { $ids -contains $_.OwningProcess } | ForEach-Object { $_.LocalPort } | Sort-Object -Unique) }
function Bounce($o, $want) {
    try { if ($o.path) { Stop-ScheduledTask -TaskName $o.name -TaskPath $o.path; Start-Sleep 2; Start-ScheduledTask -TaskName $o.name -TaskPath $o.path } else { Restart-Service -Name $o.name -Force } } catch { Info "$_" }
    foreach ($i in 1..20) { Start-Sleep 1; $now = @(Ports); if (-not @($want | Where-Object { $now -notcontains $_ })) { return $true } }; return $false
}
# Caddy tắt cổng quản lý thì phải khởi động lại mới nhận cấu hình mới. Hỏi trước, hỏng thì trả lại như cũ.
function Restart-Caddy($c, $raw) {
    $o = Find-Owner $c; $want = @(Ports)
    if (-not $o -or $c.many -ne 1 -or -not $want) {
        [IO.File]::WriteAllBytes($c.cfg, $raw); Bad 'Caddy phải khởi động lại mới nhận cấu hình mới, nhưng không rõ nó được bật bằng cách nào. Đã trả lại file cũ, không tắt gì cả.'; Info 'Hãy chụp cả phần dưới đây gửi lại:'
        $id = $c.id; foreach ($i in 1..5) { $q = Get-CimInstance Win32_Process -Filter "ProcessId=$id"; if (-not $q) { break }; Info "  $($q.ProcessId) $($q.Name) | $($q.ExecutablePath) | phiên $($q.SessionId)"; $id = $q.ParentProcessId }
        $dir = Split-Path $c.cfg; Get-ScheduledTask | Where-Object { "$($_.Actions.Execute) $($_.Actions.Arguments) $($_.Actions.WorkingDirectory)" -match ([regex]::Escape($dir) + '|caddy') } | ForEach-Object { Info "  tác vụ $($_.TaskName) [$($_.State)]: $($_.Actions.Execute) $($_.Actions.Arguments)" }
        Info "  cổng: $($want -join ', ')"; return $false
    }
    Info "Caddy đang được bật bằng $($o.kind) tên $($o.name). Cần khởi động lại nó, trang web đang có sẽ ngắt vài giây."
    if ((Read-Host '  Go C roi Enter de dong y, chi Enter de thoi') -notmatch '^[cC]') { [IO.File]::WriteAllBytes($c.cfg, $raw); Info 'Đã thôi. File cấu hình trở về như cũ.'; return $false }
    if (Bounce $o $want) { Good 'Caddy đã chạy lại với cấu hình mới.'; return $true }
    [IO.File]::WriteAllBytes($c.cfg, $raw); Bad 'Caddy không lên lại đủ cổng với cấu hình mới. Đang trả lại file cũ và bật lại...'
    if (Bounce $o $want) { Good 'Caddy đã chạy lại như cũ.' } else { Bad "Caddy chưa lên lại. Hãy bật lại $($o.kind) $($o.name), rồi chụp màn hình này gửi lại." }; return $false
}
# Ghi cấu hình mới: sao lưu, kiểm tra, nạp lại; hỏng bước nào thì trả lại file cũ bước đó
function Set-Caddy($c, $new) {
    $raw = [IO.File]::ReadAllBytes($c.cfg); $bak = "$($c.cfg).truoc-pickle-$(Get-Date -Format yyyyMMdd-HHmmss)"; [IO.File]::WriteAllBytes($bak, $raw); Info "Đã sao lưu cấu hình Caddy cũ: $bak"
    [IO.File]::WriteAllText($c.cfg, $new, (New-Object Text.UTF8Encoding $false))
    $v = Run $c.exe @('validate', '--adapter', 'caddyfile', '--config', $c.cfg)
    if ($v.code -ne 0) { [IO.File]::WriteAllBytes($c.cfg, $raw); Bad 'Caddy không nhận cấu hình mới. Đã trả lại file cũ, trang web không bị ảnh hưởng.'; Info $v.out; return $false }
    $r = Run $c.exe @('reload', '--adapter', 'caddyfile', '--config', $c.cfg)
    if ($r.code -ne 0 -and $r.out -match 'refused' -and $c.id) { return (Restart-Caddy $c $raw) }
    if ($r.code -ne 0) { [IO.File]::WriteAllBytes($c.cfg, $raw); Bad 'Không nạp lại được Caddy đang chạy. Đã trả lại file cũ, trang web không bị ảnh hưởng.'; Info $r.out; return $false }
    return $true
}

function Stop-Room { if (-not $NoTask -and (Get-ScheduledTask -TaskName $Task -ErrorAction SilentlyContinue)) { Stop-ScheduledTask -TaskName $Task }; Get-CimInstance Win32_Process -Filter "Name='bun.exe'" | Where-Object { $_.ExecutablePath -eq (Join-Path $Dir 'bun.exe') } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }; Start-Sleep -Milliseconds 800 }

if ($Remove) {
    Write-Host "`nGỠ MÁY CHỦ PHÒNG ĐẤU`n"
    $c = Find-Caddy
    if ($c -and $c.found -and -not $c.json) { $t = [IO.File]::ReadAllText($c.cfg); if ($t.Contains($from)) { if (Set-Caddy $c (Strip $t)) { Good 'Đã bỏ đoạn PickleRoom khỏi Caddy.' } } else { Info 'Caddy không có đoạn nào của PickleRoom.' } }
    Stop-Room; if (-not $NoTask -and (Get-ScheduledTask -TaskName $Task -ErrorAction SilentlyContinue)) { Unregister-ScheduledTask -TaskName $Task -Confirm:$false; Good 'Đã bỏ tác vụ tự chạy.' }
    foreach ($f in 'bun.exe', 'room.mjs') { $q = Join-Path $Dir $f; if (Test-Path $q) { Remove-Item $q -Force } }; if ((Test-Path $Dir) -and -not (Get-ChildItem $Dir -Force)) { Remove-Item $Dir }
    Good 'Gỡ xong.'; exit 0
}

Write-Host "`nCÀI MÁY CHỦ PHÒNG ĐẤU PICKLEBALL`n"
if ([Environment]::OSVersion.Version.Build -lt 17763) { Bad 'Cần Windows Server 2019 hoặc Windows 10 bản 1809 trở lên.'; exit 1 }
Write-Host '1. Chép chương trình'
$exe = Join-Path $Dir 'bun.exe'; $src = Join-Path $Dir 'room.mjs'; Stop-Room
$busy = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue | Select-Object -First 1
if ($busy) { Bad "Cổng $Port đang bị chương trình khác dùng: $((Get-Process -Id $busy.OwningProcess).ProcessName). Chưa cài gì cả, hãy chụp màn hình này gửi lại."; exit 1 }
New-Item -ItemType Directory -Force $Dir | Out-Null; Copy-Item (Join-Path $here 'bun.exe') $exe -Force; Copy-Item (Join-Path $here 'room.mjs') $src -Force
if ((Get-AuthenticodeSignature $exe).Status -ne 'Valid') { Bad 'File bun.exe bị hỏng khi chép. Hãy chép lại cả thư mục lên VPS rồi chạy lại.'; exit 1 }
if (-not $NoTask) { $q = Run 'icacls.exe' @($Dir, '/inheritance:r', '/grant:r', '*S-1-5-32-544:(OI)(CI)F', '*S-1-5-18:(OI)(CI)F', '*S-1-5-19:(OI)(CI)RX'); if ($q.code -ne 0) { Bad $q.out; exit 1 } }   # chỉ quản trị viên sửa được; chương trình chạy bằng tài khoản ít quyền
Good $Dir

Write-Host '2. Cho tự chạy cùng máy'
if ($NoTask) { Start-Process $exe -ArgumentList 'room.mjs' -WorkingDirectory $Dir -WindowStyle Hidden }
else {
    $a = New-ScheduledTaskAction -Execute $exe -Argument 'room.mjs' -WorkingDirectory $Dir
    $t = @((New-ScheduledTaskTrigger -AtStartup), (New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(-1) -RepetitionInterval (New-TimeSpan -Minutes 2)))   # lỡ tắt thì tối đa hai phút sau tự bật lại
    $w = New-ScheduledTaskPrincipal -UserId 'S-1-5-19' -LogonType ServiceAccount -RunLevel Limited
    $s = New-ScheduledTaskSettingsSet -MultipleInstances IgnoreNew -ExecutionTimeLimit ([TimeSpan]::Zero) -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -Priority 5
    Register-ScheduledTask -TaskName $Task -Action $a -Trigger $t -Principal $w -Settings $s -Description 'Máy chủ phòng đấu Pickleball Center Point' -Force | Out-Null; Start-ScheduledTask -TaskName $Task
}
$h = $null; foreach ($i in 1..20) { Start-Sleep -Milliseconds 500; $h = Fetch "http://127.0.0.1:$Port/health"; if ($h) { break } }
if (-not $h) { Bad 'Chương trình không chạy lên được. Hãy chụp màn hình này gửi lại.'; exit 1 }
Good "Đang chạy: $h"

Write-Host '3. Nối vào Caddy'
$block = "$from (máy chủ phòng đấu, gỡ bằng go-bo.cmd)`r`n$Site {`r`n`treverse_proxy 127.0.0.1:$Port`r`n}`r`n$to`r`n"
$c = Find-Caddy; $manual = $null
if (-not $c) { $manual = 'Không thấy Caddy đang chạy.' } elseif ($c.json) { $manual = "Caddy dùng cấu hình JSON: $($c.cfg)" } elseif (-not $c.found) { $manual = "Không thấy file cấu hình của Caddy (đã thử $($c.cfg))." }
if ($manual) { Bad "$manual Chưa sửa gì ở Caddy, trang web không bị ảnh hưởng."; Info 'Máy chủ phòng đấu đã chạy, chỉ còn thiếu đoạn sau trong Caddyfile. Hãy chụp màn hình này gửi lại:'; Write-Host "`n$block"; exit 2 }
Info "Caddy: $($c.exe)"; Info "Cấu hình: $($c.cfg)"
$old = [IO.File]::ReadAllText($c.cfg); $clean = Strip $old
if ($old -match '\{\$') { Bad 'Caddyfile dùng biến môi trường, tự nạp lại có thể sai. Chưa sửa gì ở Caddy, hãy chụp màn hình này gửi lại. Đoạn cần thêm:'; Write-Host "`n$block"; exit 2 }
if ($clean -match "(?m)^[^#\r\n]*$([regex]::Escape($Site))") { Bad "Caddyfile đã có sẵn $Site do người khác viết. Chưa sửa gì, hãy chụp màn hình này gửi lại."; exit 2 }
if (-not (Set-Caddy $c ($clean.TrimEnd() + "`r`n`r`n" + $block))) { exit 1 }
Good "Đã thêm $Site vào Caddy."
if ($NoWait) { exit 0 }

Write-Host '4. Thử từ ngoài vào (Caddy xin chứng chỉ, tối đa 90 giây)'
foreach ($i in 1..18) { $h = Fetch "https://$Site/health"; if ($h) { break }; Start-Sleep 5 }
if ($h) { Good "https://$Site đã chạy: $h"; Write-Host "`n  XONG. Có thể đóng cửa sổ này.`n" -ForegroundColor Green; exit 0 }
Bad "Chưa vào được https://$Site. Máy chủ và Caddy đã cài xong, có thể chứng chỉ chưa cấp kịp. Đợi vài phút rồi mở https://$Site/health, chưa được thì chụp màn hình gửi lại."; exit 3
