# Builds BroforceSandbox.dll with the .NET Framework / Roslyn C# compiler (no SDK needed)
# and installs it into the game's Mods folder.

$ErrorActionPreference = "Stop"

$game    = "D:\SteamLibrary\steamapps\common\Broforce"
$managed = Join-Path $game "Broforce_beta_Data\Managed"
$melon   = Join-Path $game "MelonLoader"
$srcDir  = "D:\dev\BroforceSandbox"
$outDir  = Join-Path $srcDir "bin"
$outDll  = Join-Path $outDir "BroforceSandbox.dll"

New-Item -ItemType Directory -Force $outDir | Out-Null

# Prefer modern Roslyn csc (VS), fall back to the framework csc.
$csc = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
if (-not (Test-Path $csc)) { $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" }

# Compile against the game's own .NET 3.5 BCL (shipped in Managed/) so Roslyn does NOT
# emit .NET 4.x-only constructs (Array.Empty / IteratorStateMachineAttribute) that the
# game's Mono runtime lacks. /nostdlib + /noconfig give us full control of the BCL refs.
$refs = @(
  (Join-Path $managed "mscorlib.dll"),
  (Join-Path $managed "System.dll"),
  (Join-Path $managed "System.Core.dll"),
  (Join-Path $melon   "MelonLoader.dll"),
  (Join-Path $melon   "0Harmony.dll"),
  (Join-Path $managed "Assembly-CSharp.dll"),
  (Join-Path $managed "Assembly-CSharp-firstpass.dll"),
  (Join-Path $managed "UnityEngine.CoreModule.dll"),
  (Join-Path $managed "UnityEngine.IMGUIModule.dll")
)

foreach ($r in $refs) { if (-not (Test-Path $r)) { throw "Missing reference: $r" } }

$srcs = Get-ChildItem -Path $srcDir -Filter *.cs | ForEach-Object { $_.FullName }

$refArgs = $refs | ForEach-Object { "/reference:$_" }

& $csc /nologo /noconfig /nostdlib+ /target:library /platform:x64 /out:"$outDll" $refArgs $srcs
if ($LASTEXITCODE -ne 0) { throw "Compilation failed (exit $LASTEXITCODE)" }

Copy-Item $outDll (Join-Path $game "Mods\BroforceSandbox.dll") -Force
Write-Host "Built and installed -> $(Join-Path $game 'Mods\BroforceSandbox.dll')"
