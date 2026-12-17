#!/bin/bash
# Builds the macOS smoke player, runs both test launches and prints every check.
# Usage: tools/smoke.sh [--no-build] [--video]
# UNITY can point at another Editor. Results go to artifacts/smoke.
set -euo pipefail
cd "$(dirname "$0")/.."
UNITY="${UNITY:-$HOME/DevTools/Unity/Unity.app/Contents/MacOS/Unity}"
OUT="$PWD/artifacts/smoke"
SIZE=(-screen-fullscreen 0 -screen-width 720 -screen-height 1560)
rm -rf "$OUT" && mkdir -p "$OUT"

if [[ " $* " != *" --no-build "* ]]; then
  "$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget StandaloneOSX \
    -executeMethod ArrowEscape.Editor.PlayerBuilds.MacOSSmoke -logFile "$OUT/build.log"
fi
PLAYER=$(find Builds/ArrowEscapeSmoke.app/Contents/MacOS -type f | head -1)

# The first launch ends by killing itself, so its exit code says nothing.
"$PLAYER" "${SIZE[@]}" -smoke first "$OUT" -logFile "$OUT/first.log" || true
if grep -q '^FAIL' "$OUT/first.txt"; then
  cat "$OUT/first.txt"
  exit 1
fi
"$PLAYER" "${SIZE[@]}" -smoke second "$OUT" -logFile "$OUT/second.log" || true
cat "$OUT/first.txt" "$OUT/second.txt"

if [[ " $* " == *" --video "* ]]; then
  mkdir -p "$OUT/demo"
  "$PLAYER" "${SIZE[@]}" -smoke demo "$OUT/demo" -logFile "$OUT/demo.log"
  ffmpeg -loglevel error -y -framerate 30 -i "$OUT/demo/frame-%05d.jpg" -c:v libx264 -pix_fmt yuv420p -crf 18 \
    -movflags +faststart "$OUT/gameplay.mp4"
  rm -rf "$OUT/demo"
fi

! grep -q '^FAIL' "$OUT/first.txt" "$OUT/second.txt"
