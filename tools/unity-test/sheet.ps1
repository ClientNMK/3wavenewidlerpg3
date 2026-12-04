param($out,$files,$w=540)
Add-Type -AssemblyName System.Drawing
$l=$files -split ','; $h=[int]($w*2340/1080); $b=New-Object Drawing.Bitmap ($w*$l.Count),$h; $g=[Drawing.Graphics]::FromImage($b); $g.InterpolationMode='HighQualityBicubic'; $x=0
foreach($f in $l){ $i=[Drawing.Image]::FromFile($f); $g.DrawImage($i,$x,0,$w,[int]($i.Height*$w/$i.Width)); $i.Dispose(); $x+=$w }; $b.Save($out)
