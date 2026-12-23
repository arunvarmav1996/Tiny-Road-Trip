param($src,$dst)
Add-Type -AssemblyName System.Drawing
Get-Content "$src/list.txt" | % { $n,$w,$h=$_.Split('|'); $b=New-Object Drawing.Bitmap "$src/$n.png"
 if($b.Width -lt $w -or $b.Height -lt $h){"SMALL $n $($b.Width)x$($b.Height) need ${w}x$h"}
 $r=New-Object Drawing.Rectangle 0,0,([math]::Min($w,$b.Width)),([math]::Min($h,$b.Height)); $c=$b.Clone($r,[Drawing.Imaging.PixelFormat]::Format32bppArgb); $c.Save("$dst/$n.png"); $b.Dispose();$c.Dispose() }
