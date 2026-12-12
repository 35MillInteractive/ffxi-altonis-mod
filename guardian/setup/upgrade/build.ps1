param([Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
$setup=Split-Path $PSScriptRoot -Parent
$release=Get-Content -Raw -LiteralPath (Join-Path $setup 'release.json') | ConvertFrom-Json
if($release.version -notmatch '^\d+\.\d+\.\d+$' -or $release.sha256 -cnotmatch '^[a-f0-9]{64}$' -or
   $release.bytes -le 0 -or $release.bytes -gt 100MB -or $release.release -ne "setup-$($release.version)" -or
   $release.asset -ne 'FFXI-Altonis-Guardian-Setup.exe'){
 throw 'Invalid Guardian Setup release manifest.'
}
$out=[IO.Path]::GetFullPath($Destination)
New-Item -ItemType Directory -Force (Join-Path $out $release.version) | Out-Null
$stamp=Join-Path $out 'Pin.cs'
@"
[assembly: System.Reflection.AssemblyVersion("$($release.version).0")]
[assembly: System.Reflection.AssemblyFileVersion("$($release.version).0")]
namespace Altonis.SetupUpgrade {
 internal static class Pin {
  internal const string Version = "$($release.version)";
  internal const string Sha256 = "$($release.sha256)";
  internal const int Bytes = $($release.bytes);
 }
}
"@ | Set-Content -LiteralPath $stamp -Encoding UTF8

$fx="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
$csc=(Get-ChildItem "$env:ProgramFiles\dotnet\sdk\*\Roslyn\bincore\csc.dll"|Sort-Object LastWriteTime -Descending|Select-Object -First 1).FullName
$refs=@('mscorlib','System','System.Core','System.Net.Http','System.Windows.Forms') | ForEach-Object {"/reference:$fx\$_.dll"}
$exe=Join-Path $out "$($release.version)/FFXI Altonis Mod.exe"
& dotnet $csc /nologo /noconfig /nostdlib+ /target:winexe /platform:x64 /optimize+ /deterministic+ "/out:$exe" @refs "$PSScriptRoot/Program.cs" $stamp
if($LASTEXITCODE){throw 'Guardian Setup handoff compilation failed.'}
[ordered]@{
 schema=1
 version=$release.version
 bytes=(Get-Item -LiteralPath $exe).Length
 sha256=(Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
 notes='Guardian 4.3.0 includes Altonis 5.2.0 for XI Forever Offline v0.4.22. Update Forever to v0.4.22 first, then run this Setup, choose Install Guardian, and apply Altonis 5.2.0 in Patch. Guardian 4.2.0 refuses to patch Forever v0.4.22, so this update is required after you update Forever. Altonis 5.2.0 carries the whole Kingdom of Altonis over to Forever''s new spell data. Your Kingdom of Altonis, world progress and save carry over.'
} | ConvertTo-Json | ForEach-Object { [IO.File]::WriteAllText((Join-Path $out 'stable.json'), $_ + "`n", (New-Object Text.UTF8Encoding $false)) }  # no BOM: Guardian's feed reader keeps one
