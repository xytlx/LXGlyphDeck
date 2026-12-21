# Rasterize the same simple geometric A as the WPF header, at each shell size.
Add-Type -AssemblyName System.Drawing
$sizes=16,24,32,48,64,128,256
$writer=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot/../bin/xytlxglyphdeck.ico"))
$images=[Collections.Generic.List[byte[]]]::new()
try {
    $writer.Write([UInt16]0)
    $writer.Write([UInt16]1)
    $writer.Write([UInt16]$sizes.Length)
    $offset=6+16*$sizes.Length
    foreach($side in $sizes){
        $im=[Drawing.Bitmap]::new($side,$side)
        $ctx=[Drawing.Graphics]::FromImage($im)
        $ctx.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
        $ctx.ScaleTransform(($side/38.0), ($side/38.0))
        $shape=[Drawing.Drawing2D.GraphicsPath]::new()
        $shape.AddArc(0,0,18,18,180,90)
        $shape.AddArc(20,0,18,18,270,90)
        $shape.AddArc(20,20,18,18,0,90)
        $shape.AddArc(0,20,18,18,90,90)
        $shape.CloseFigure()
        $green=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(0,109,89))
        $lime=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(163,233,173))
        $ctx.FillPath($green,$shape)
        $ctx.FillPolygon([Drawing.Brushes]::White,[Drawing.Point[]]@('6,29','16,8','22,8','32,29','26,29','19,14','12,29'))
        $ctx.FillPolygon($lime,[Drawing.Point[]]@('16,28','18,23','20,23','22,28'))
        $mem=[IO.MemoryStream]::new()
        $im.Save($mem,[Drawing.Imaging.ImageFormat]::Png)
        $images.Add($mem.ToArray())
        $writer.Write([byte]($side%256))
        $writer.Write([byte]($side%256))
        $writer.Write([UInt16]0)
        $writer.Write([UInt16]1)
        $writer.Write([UInt16]32)
        $writer.Write([int]$mem.Length)
        $writer.Write([int]$offset)
        $offset+=$mem.Length
        foreach($item in @($shape,$green,$lime,$ctx,$im,$mem)){$item.Dispose()}
    }
    foreach ($data in $images){$writer.Write($data)}
} finally { $writer.Dispose() }
