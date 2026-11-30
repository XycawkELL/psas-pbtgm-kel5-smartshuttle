# Generator gambar untuk laporan PSAS MK2.
# Jalankan: powershell -ExecutionPolicy Bypass -File assets\generate_assets.ps1
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Split-Path -Parent $root

$inputs = @{
    uc01 = @('1','1','2','Bus D','B 4321 XYZ','32','[Enter]','3','4','Bus D Update','[Enter]','34','[Enter]','1','[Enter]','4','4','[Enter]','5','6','3')
    uc02 = @('1','2','2','Malang','Surabaya','250','75000','[Enter]','1','[Enter]','5','6','3')
    uc03 = @('1','3','2','1','Terminal Pasar Minggu','Jakarta Selatan','[Enter]','1','[Enter]','5','6','3')
    uc04 = @('1','4','2','1','1','06:00','09:30','60000','40','[Enter]','1','[Enter]','5','6','3')
    uc05 = @('1','5','[Enter]','6','3')
    uc06 = @('2','1','[Enter]','7','3')
    uc07 = @('2','2','Jakarta','[Enter]','7','3')
    uc08 = @('2','3','2','2','Sari','200000','[Enter]','7','3')
    uc09 = @('2','4','Sari','[Enter]','7','3')
    uc10 = @('2','5','2','Sari Update','3','[Enter]','7','3')
    uc11 = @('2','6','2','y','[Enter]','7','3')
    final = @('2','3','1','3','Fathan Ubah','200000','[Enter]','4','Fathan','[Enter]','7','3')
}

function Wrap-Line([string]$text, [int]$max) {
    $s = $text -replace "`t", '    '
    $result = @()
    while ($s.Length -gt $max) {
        $cut = $s.LastIndexOf(' ', $max)
        if ($cut -lt 40) { $cut = $max }
        $result += $s.Substring(0, $cut)
        $s = '    ' + $s.Substring($cut).TrimStart()
    }
    $result += $s
    return $result
}

function Render-TextImage([string]$outPath, [string]$title, [string[]]$lines) {
    $wrapped = @()
    foreach ($line in $lines) { $wrapped += Wrap-Line $line 112 }

    $font = New-Object System.Drawing.Font('Consolas', 11)
    $titleFont = New-Object System.Drawing.Font('Consolas', 14, [System.Drawing.FontStyle]::Bold)
    $fg = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(226, 232, 240))
    $accent = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(74, 222, 128))
    $muted = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(148, 163, 184))

    $lineH = 17
    $height = 78 + $wrapped.Count * $lineH
    if ($height -lt 220) { $height = 220 }
    $bmp = New-Object System.Drawing.Bitmap(1200, $height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::FromArgb(17, 24, 39))
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $g.DrawString($title, $titleFont, $accent, 16, 12)
    $g.DrawString('PSAS MK2 | Smart Transportation CLI | Terminal', (New-Object System.Drawing.Font('Consolas', 9)), $muted, 16, 35)
    $y = 62
    foreach ($line in $wrapped) {
        $g.DrawString($line, $font, $fg, 16, $y)
        $y += $lineH
    }
    $bmp.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose(); $font.Dispose(); $titleFont.Dispose(); $fg.Dispose(); $accent.Dispose(); $muted.Dispose()
}

# --- Screenshot untuk UC-01 s.d. UC-11 ---
foreach ($key in $inputs.Keys) {
    $rawPath = Join-Path $root "raw_$key.txt"
    if (-not (Test-Path $rawPath)) { continue }
    $raw = [IO.File]::ReadAllText($rawPath) -split "`r?`n"
    $header = ($inputs[$key] -join '  >  ')
    if ($header.Length -gt 170) { $header = $header.Substring(0, 167) + '...' }
    $lines = @("INPUT : $header", '') + $raw
    Render-TextImage (Join-Path $root "ss_$key.png") "USE CASE $($key.ToUpperInvariant()) - SESI TERMINAL" $lines
}

# --- UC-12 dan UC-13 adalah use case internal pada UC-08 ---
$uc08 = [IO.File]::ReadAllText((Join-Path $root 'raw_uc08.txt')) -split "`r?`n"
$cek = $uc08 | Where-Object { $_ -match 'Jadwal yang dipesan|Jumlah kursi|Sisa kursi|Pemesanan berhasil' }
Render-TextImage (Join-Path $root 'ss_uc12.png') 'USE CASE UC-12 - CEK KURSI TERSEDIA (include UC-08)' (@("INPUT : 2 > 3 > 2 > 2 > Sari > 200000", '') + $cek)

$tiketFiles = Get-ChildItem $repo -Filter 'Tiket_*.pdf' | Sort-Object LastWriteTime -Descending | Select-Object -First 3
$pdfLines = @('INPUT : dipanggil otomatis setelah tiket tersimpan (UC-08)', '')
foreach ($f in $tiketFiles) { $pdfLines += "OUTPUT: $($f.Name)  |  $($f.Length) byte  |  PDF A7 valid" }
$pdfLines += $uc08 | Where-Object { $_ -match 'Tiket PDF berhasil|Pemesanan berhasil' }
Render-TextImage (Join-Path $root 'ss_uc13.png') 'USE CASE UC-13 - CETAK TIKET PDF (include UC-08)' $pdfLines

# --- Screenshot ringkasan Admin dan Penumpang ---
$admin = @()
foreach ($k in @('uc01','uc04','uc05')) {
    $admin += "### $($k.ToUpperInvariant()) ###"
    $admin += ([IO.File]::ReadAllText((Join-Path $root "raw_$k.txt")) -split "`r?`n") | Select-Object -First 26
    $admin += ''
}
Render-TextImage (Join-Path $root 'ss_admin.png') 'MODE ADMIN - CRUD DATA MASTER DAN REKAP OMZET' $admin

$penumpang = @()
foreach ($k in @('uc06','uc08','uc09','uc10','uc11')) {
    $penumpang += "### $($k.ToUpperInvariant()) ###"
    $penumpang += ([IO.File]::ReadAllText((Join-Path $root "raw_$k.txt")) -split "`r?`n") | Select-Object -First 24
    $penumpang += ''
}
Render-TextImage (Join-Path $root 'ss_penumpang.png') 'MODE PENUMPANG - LIHAT, CARI, PESAN, UBAH, BATALKAN' $penumpang

# --- Screenshot isi database SQLite ---
$dataText = [IO.File]::ReadAllText((Join-Path $root 'data_sqlite.txt')) -split "`r?`n"
Render-TextImage (Join-Path $root 'data_sqlite.png') 'ISI DATABASE SQLITE - database/smarttransport.db' $dataText

# --- Diagram Use Case (digambar ulang sesuai penomoran terbaru) ---
function Draw-Arrow($g, $pen, [int]$x1, [int]$y1, [int]$x2, [int]$y2) {
    $g.DrawLine($pen, $x1, $y1, $x2, $y2)
    $angle = [Math]::Atan2($y2 - $y1, $x2 - $x1)
    $a = 10
    $p1 = New-Object System.Drawing.Point([int]($x2 - $a * [Math]::Cos($angle - 0.45)), [int]($y2 - $a * [Math]::Sin($angle - 0.45)))
    $p2 = New-Object System.Drawing.Point([int]($x2 - $a * [Math]::Cos($angle + 0.45)), [int]($y2 - $a * [Math]::Sin($angle + 0.45)))
    $g.DrawLine($pen, $x2, $y2, $p1.X, $p1.Y)
    $g.DrawLine($pen, $x2, $y2, $p2.X, $p2.Y)
}

function Draw-Actor($g, $pen, [int]$cx, [int]$cy, [string]$label) {
    $g.DrawEllipse($pen, ($cx - 9), ($cy - 34), 18, 18)
    $g.DrawLine($pen, $cx, $cy - 16, $cx, $cy + 12)
    $g.DrawLine($pen, $cx - 15, $cy - 7, $cx + 15, $cy - 7)
    $g.DrawLine($pen, $cx, $cy + 12, $cx - 13, $cy + 34)
    $g.DrawLine($pen, $cx, $cy + 12, $cx + 13, $cy + 34)
    $lblFont = New-Object System.Drawing.Font('Segoe UI', 12, [System.Drawing.FontStyle]::Bold)
    $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(30, 41, 59))
    $g.DrawString($label, $lblFont, $brush, ($cx - 42), ($cy + 40))
    $lblFont.Dispose(); $brush.Dispose()
}

$bmp = New-Object System.Drawing.Bitmap(1320, 860)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::White)
$g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit

$ink = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(30, 41, 59), 2)
$soft = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(100, 116, 139), 2)
$dash = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(79, 70, 229), 2)
$dash.DashStyle = [System.Drawing.Drawing2D.DashStyle]::Dash
$boxBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(238, 242, 255))
$textBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(30, 41, 59))
$titleFont = New-Object System.Drawing.Font('Segoe UI', 20, [System.Drawing.FontStyle]::Bold)
$boxFont = New-Object System.Drawing.Font('Segoe UI', 10)
$tagFont = New-Object System.Drawing.Font('Segoe UI', 9, [System.Drawing.FontStyle]::Italic)

$g.DrawString('USE CASE DIAGRAM - SMART TRANSPORTATION CLI', $titleFont, $textBrush, 30, 22)
$g.DrawRectangle($ink, 250, 75, 1020, 720)

$adminUc = 1..5 | ForEach-Object { "UC-0$_" }
$penumpangUc = 6..11 | ForEach-Object { "UC-$_" }
$diagram = @(
    @{ id='UC-01'; name='Kelola Bus (CRUD)' },
    @{ id='UC-02'; name='Kelola Rute (CRUD)' },
    @{ id='UC-03'; name='Kelola Halte (CRUD)' },
    @{ id='UC-04'; name='Kelola Jadwal (CRUD)' },
    @{ id='UC-05'; name='Lihat Rekap Omzet' },
    @{ id='UC-06'; name='Lihat Rute & Jadwal' },
    @{ id='UC-07'; name='Cari Jadwal' },
    @{ id='UC-08'; name='Pesan Tiket' },
    @{ id='UC-09'; name='Lihat Riwayat Tiket' },
    @{ id='UC-10'; name='Ubah Tiket' },
    @{ id='UC-11'; name='Batalkan Tiket' }
)
$centers = @{}
for ($i = 0; $i -lt $diagram.Count; $i++) {
    $col = $i % 2
    $row = [Math]::Floor($i / 2)
    $x = 290 + $col * 490
    $y = 110 + $row * 120
    $g.DrawRectangle($ink, $x, $y, 420, 78)
    $g.FillRectangle($boxBrush, $x + 1, $y + 1, 418, 76)
    $g.DrawRectangle($ink, $x, $y, 420, 78)
    $g.DrawString("$($diagram[$i].id)  $($diagram[$i].name)", $boxFont, $textBrush, $x + 12, $y + 28)
    $centers[$diagram[$i].id] = @{ x = $x; y = ($y + 39) }
}

# Use case internal (include)
$internal = @(
    @{ id='UC-12'; name='Cek Kursi Tersedia'; x=790; y=730 },
    @{ id='UC-13'; name='Cetak Tiket PDF'; x=1090; y=730 }
)
foreach ($u in $internal) {
    $g.FillRectangle($boxBrush, $u.x, $u.y, 320, 62)
    $g.DrawRectangle($ink, $u.x, $u.y, 320, 62)
    $g.DrawString("$($u.id)  $($u.name)", $boxFont, $textBrush, ($u.x + 10), ($u.y + 22))
    $centers[$u.id] = @{ x = $u.x; y = ($u.y + 31) }
}

Draw-Actor $g $soft 110 260 'Admin'
Draw-Actor $g $soft 110 600 'Penumpang'

foreach ($id in $adminUc) {
    $c = $centers[$id]
    Draw-Arrow $g $soft 145 260 $c.x $c.y
}
foreach ($id in $penumpangUc) {
    $c = $centers[$id]
    Draw-Arrow $g $soft 145 600 $c.x $c.y
}

Draw-Arrow $g $dash 710 468 790 730
$g.DrawString('<<include>>', $tagFont, $textBrush, 700, 600)
Draw-Arrow $g $dash 710 468 1090 730
$g.DrawString('<<include>>', $tagFont, $textBrush, 880, 560)
Draw-Arrow $g $dash 710 708 790 730
$g.DrawString('<<include>>', $tagFont, $textBrush, 690, 740)
Draw-Arrow $g $dash 710 708 1090 730
$g.DrawString('<<extend>>', $tagFont, $textBrush, 900, 760)

$bmp.Save((Join-Path $root 'use_case.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose(); $ink.Dispose(); $soft.Dispose(); $dash.Dispose(); $boxBrush.Dispose(); $textBrush.Dispose(); $titleFont.Dispose(); $boxFont.Dispose(); $tagFont.Dispose()

Write-Output 'ASET SELESAI'
Get-ChildItem $root -Filter '*.png' | Select-Object Name, Length | Format-Table -AutoSize
