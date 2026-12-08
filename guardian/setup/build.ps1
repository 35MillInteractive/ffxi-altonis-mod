param([Parameter(Mandatory)][string]$Package, [Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
$here=$PSScriptRoot
$guardian=Split-Path $here -Parent
$packagePath=(Resolve-Path -LiteralPath $Package).Path
$output=[IO.Path]::GetFullPath($Destination)
New-Item -ItemType Directory -Force -Path $output | Out-Null
Add-Type -AssemblyName System.Drawing
$original=[Drawing.Image]::FromFile((Join-Path $guardian 'assets/harbor.png'))
$art=Join-Path $output 'harbor.jpg'
try {
 $preview=[Drawing.Bitmap]::new($original,1000,[int](1000*$original.Height/$original.Width))
 try { $preview.Save($art,[Drawing.Imaging.ImageFormat]::Jpeg) }
 finally { $preview.Dispose() }
} finally { $original.Dispose() }
$fx="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
$csc=(Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll"|Sort-Object LastWriteTime -Descending|Select-Object -First 1).FullName
$refs=@('mscorlib','System','System.Core','System.Xml','System.Xaml','System.Drawing','System.IO.Compression','System.Web.Extensions','Microsoft.CSharp','WindowsBase','PresentationCore','PresentationFramework')|ForEach-Object{"/reference:$fx\$_.dll"}
$files=(Get-ChildItem "$here/*.cs").FullName
$stamp=Join-Path $output 'Package.cs'
$digest=(Get-FileHash -LiteralPath $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath $stamp -Encoding UTF8 -Value ('namespace Altonis.Setup { internal static class Package { internal const string Sha256 = "'+$digest+'"; } }')
$icon=Join-Path $guardian 'assets/Guardian.ico'
$exe=Join-Path $output 'FFXI-Altonis-Guardian-Setup.exe'
& dotnet $csc /nologo /noconfig /nostdlib+ /target:winexe /platform:x64 /optimize+ /deterministic+ /utf8output "/win32icon:$icon" "/resource:$here/Setup.xaml,Setup.xaml" "/resource:$art,harbor.jpg" "/resource:$packagePath,guardian.zip" "/out:$exe" @refs @files $stamp
if($LASTEXITCODE){throw 'Guardian Setup compilation failed'}
Write-Output $exe
