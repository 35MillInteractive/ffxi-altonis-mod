param([switch]$UIOnly,[switch]$Public,[string]$Destination,[string]$PayloadSource=$PSScriptRoot)
$ErrorActionPreference='Stop'
$here=$PSScriptRoot
$project=Split-Path $here -Parent
if(!$Destination){$Destination=Join-Path $project 'FFXI Altonis Mod 2.9'}
$out=[IO.Path]::GetFullPath($Destination)
foreach($d in 'assets','engine','payload','guides'){New-Item -ItemType Directory -Force (Join-Path $out $d)|Out-Null}
function Copy-Asset($f,$dest){
 if(!(Test-Path -LiteralPath $f)){throw "Missing build input $f"}
 if(!(Test-Path -LiteralPath $dest) -or (Get-FileHash -LiteralPath $f).Hash -ne (Get-FileHash -LiteralPath $dest).Hash){Copy-Item -LiteralPath $f -Destination $dest -Force}
}
$tracks=@(
 'YoureNotAlone.wav','The Cosmic Wheel.mp3','Stargazing.mp3','Bustle of the Capital.mp3',
 "Words Unspoken - Pso'Xja.mp3","The Sanctuary of Zi'Tah.mp3","FFXI Music Grav'iton.mp3"
)
if($Public){$tracks=@()}
foreach($name in (@('crystal.png','harbor.png')+$tracks)){Copy-Asset "$here/assets/$name" "$out/assets/$name"}
Add-Type -AssemblyName System.Drawing
$src=[Drawing.Image]::FromFile("$here/assets/crystal.png")
$ico="$here/assets/Guardian.ico"
$sizes=@(16,20,24,32,40,48,64,96,128,256)
$images=@()
try {
 foreach($n in $sizes){
  $b=[Drawing.Bitmap]::new($n,$n,[Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g=[Drawing.Graphics]::FromImage($b)
  $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $g.PixelOffsetMode=[Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $g.DrawImage($src,0,0,$n,$n);$g.Dispose()
  $m=[IO.MemoryStream]::new();$b.Save($m,[Drawing.Imaging.ImageFormat]::Png);$images+=,($m.ToArray());$m.Dispose();$b.Dispose()
 }
} finally {$src.Dispose()}
$writer=[IO.BinaryWriter]::new([IO.File]::Create($ico))
try {
 $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Count)
 $offset=6+16*$sizes.Count
 for($i=0;$i -lt $sizes.Count;$i++){
  $n=[byte]($sizes[$i]%256)
  $writer.Write($n);$writer.Write($n);$writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]32)
  $writer.Write([int]$images[$i].Length);$writer.Write([int]$offset);$offset+=$images[$i].Length
 }
 foreach($bytes in $images){$writer.Write([byte[]]$bytes)}
}finally{$writer.Dispose()}
Copy-Asset $ico "$out/assets/Guardian.ico"
$fx="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
$csc=(Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll"|Sort-Object LastWriteTime -Descending|Select-Object -First 1).FullName
$refs=@('mscorlib','System','System.Core','System.Net.Http','System.Xml','System.Xaml','System.Web.Extensions','System.Drawing','System.Windows.Forms','WindowsBase','PresentationCore','PresentationFramework')|ForEach-Object{"/reference:$fx\$_.dll"}
$files=(Get-ChildItem "$here/ui/*.cs").FullName
& dotnet $csc /nologo /noconfig /nostdlib+ /target:winexe /platform:x64 /optimize+ /deterministic+ /utf8output "/win32icon:$ico" "/win32manifest:$here/ui/app.manifest" "/resource:$here/ui/Skin.xaml,Skin.xaml" "/out:$out\FFXI Altonis Mod.exe" @refs @files
if($LASTEXITCODE){throw 'FFXI: Altonis Mod compilation failed'}
foreach($f in (Get-ChildItem "$here/engine/*.py")){Copy-Asset $f.FullName "$out/engine/$($f.Name)"}
if(!$Public){foreach($n in (Get-Content -LiteralPath "$here/fields/files.txt")){Copy-Asset "$project/$n" "$out/guides/$n"}}
if(!$UIOnly){
 New-Item -ItemType Directory -Force "$out/guides/world"|Out-Null
 if(!$Public){foreach($f in (Get-ChildItem "$here/worldbook" -File)){Copy-Asset $f.FullName "$out/guides/world/$($f.Name)"}}
 Copy-Asset "$PayloadSource/engine/patch_stamp.py" "$out/engine/patch_stamp.py"
 foreach($n in 'altonis.zip','SHA256.txt'){Copy-Asset "$PayloadSource/payload/$n" "$out/payload/$n"}
 foreach($n in 'HELP.html','PATCH.md','VAULT.md'){Copy-Asset "$here/$n" "$out/guides/$n"}
 Copy-Asset "$here/README.md" "$out/README.md"
}
Write-Host "Built $out\FFXI Altonis Mod.exe"

