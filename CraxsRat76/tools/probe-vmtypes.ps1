# Verifies that the reconstructed VM types are present in the built assembly, and that both
# spellings resolve (the decompiled copies carry a leading underscore because the original
# identifiers start with a digit).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools/probe-vmtypes.ps1
$ErrorActionPreference = 'Stop'

$exe = Join-Path $PSScriptRoot '..\bin\Debug\net48\CraxsRat.exe'
if (-not (Test-Path $exe)) {
  throw "Build first: $exe not found"
}

$asm = [Reflection.Assembly]::LoadFrom((Resolve-Path $exe))
"assembly=$($asm.GetName().Name)"

foreach ($name in @('2A45355C', '_2A45355C', '07416746', '_07416746', '594D2B27', '_594D2B27')) {
  "{0,-12} => {1}" -f $name, $asm.GetType($name)
}
