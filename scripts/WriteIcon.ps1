# Render the same three adjustments as the vector brand mark at native shell sizes.
param([Parameter(Mandatory=$true)][string]$Destination)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
function New-Frame([int]$Pixels) {
    $bmp = New-Object Drawing.Bitmap($Pixels,$Pixels)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.ScaleTransform($Pixels / 48.0,$Pixels / 48.0)
    $stream = [IO.MemoryStream]::new()
    $shape = [Drawing.Drawing2D.GraphicsPath]::new()
    $green = [Drawing.ColorTranslator]::FromHtml('#105c46')
    $ink = [Drawing.SolidBrush]::new($green)
    $line = [Drawing.Pen]::new([Drawing.ColorTranslator]::FromHtml('#c5f4d4'),3.4)
    $ring = [Drawing.Pen]::new($green,2)
    $gold = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#ffd37a'))
    try {
        $shape.AddArc(0,0,30,30,180,90)
        $shape.AddArc(18,0,30,30,270,90)
        $shape.AddArc(18,18,30,30,0,90)
        $shape.AddArc(0,18,30,30,90,90)
        $shape.CloseFigure()
        $g.FillPath($ink,$shape)
        $line.StartCap = $line.EndCap = [Drawing.Drawing2D.LineCap]::Round
        for ($i=0;$i -lt 3;$i++) {
            $y = 13 + 11 * $i
            $x = @(30,17,26)[$i]
            $fill = if ($i -eq 2) { $gold } else { [Drawing.Brushes]::White }
            $g.DrawLine($line,10,$y,38,$y)
            $g.FillEllipse($fill,$x-6,$y-6,12,12)
            $g.DrawEllipse($ring,$x-6,$y-6,12,12)
        }
        $bmp.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
        return ,$stream.ToArray()
    } finally { foreach ($obj in $bmp,$g,$stream,$shape,$ink,$line,$ring,$gold) { $obj.Dispose() } }
}
$sizes = @(16,20,24,32,40,48,64,128,256)
$frames = @()
foreach ($size in $sizes) { $frames += ,(New-Frame $size) }
$buffer = [IO.MemoryStream]::new()
$writer = [IO.BinaryWriter]::new($buffer)
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Length)
    $offset = 6 + $sizes.Length * 16
    for ($i=0;$i -lt $sizes.Length;$i++) {
        $size = [byte]($sizes[$i] % 256)
        $writer.Write($size)
        $writer.Write($size)
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([int]$frames[$i].Length)
        $writer.Write([int]$offset)
        $offset += $frames[$i].Length
    }
    foreach ($frame in $frames) { $writer.Write([byte[]]$frame) }
    $writer.Flush()
    [IO.File]::WriteAllBytes($Destination,$buffer.ToArray())
} finally { $writer.Dispose(); $buffer.Dispose() }
