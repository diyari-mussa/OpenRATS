#!/usr/bin/env bash
# Build, then apply the two IL post-processing passes the app needs:
#   1. rewrite the 禁 stub bodies into VM dispatch calls
#   2. restore the fields the decompiler dropped (from the recorded miss list)
set -e
cd "$(dirname "$0")/.."
dotnet build "CraxsRat v7.6 Cracked.csproj" -v q --nologo
LINK=tools/StubLinker/bin/Release/net9.0/StubLinker.dll
test -f "$LINK" || dotnet build tools/StubLinker/StubLinker.csproj -c Release -v q --nologo
dotnet "$LINK" bin/Debug/net48/CraxsRat.exe
[ -f tools/fieldmap.txt ] && dotnet "$LINK" --add-fields bin/Debug/net48/CraxsRat.exe tools/fieldmap.txt

# Runtime dependencies that live in the original distribution and are not part of
# this source tree. Point CRAXS_DIST at the unpacked "CraxsRat v7.6 Cracked"
# folder to have them copied into the output:
#   CRAXS_DIST="/path/to/CraxsRat 7.6" ./tools/link.sh
if [ -n "$CRAXS_DIST" ]; then
  OUT=bin/Debug/net48
  # VeryReal.Framework.dll and AntiBypass.dll are deliberately NOT copied: both are
  # 32-bit-only (32BITREQUIRED) and cannot load into this 64-bit process, which the
  # VM needs for its Runtime64.dll payload. Their absence is handled by the code.
  for f in NAudio.dll WinMM.Net.dll World.xml Settings.ini; do
    [ -f "$CRAXS_DIST/$f" ] && cp -n "$CRAXS_DIST/$f" "$OUT/$f" && echo "dep: $f"
  done
  [ -d "$CRAXS_DIST/res" ] && cp -rn "$CRAXS_DIST/res" "$OUT/" 2>/dev/null && echo "dep: res/"
fi
