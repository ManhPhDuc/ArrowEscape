#!/bin/bash
# Builds the Android smoke APK (IL2CPP, ARM64), runs both test launches on a booted device and prints every check.
# Usage: tools/smoke-android.sh [--no-build]
# Start the emulator first with ~/DevTools/AndroidTools/start-emulator.sh. Results go to artifacts/smoke-android.
set -euo pipefail
cd "$(dirname "$0")/.."
UNITY="${UNITY:-$HOME/DevTools/Unity/Unity.app/Contents/MacOS/Unity}"
ADB="${ADB:-$HOME/DevTools/AndroidTools/platform-tools/adb}"
APP=com.manhphduc.arrowescape
FILES=/storage/emulated/0/Android/data/$APP/files
OUT="$PWD/artifacts/smoke-android"
rm -rf "$OUT" && mkdir -p "$OUT"

if [[ " $* " != *" --no-build "* ]]; then
  "$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Android \
    -executeMethod ArrowEscape.Editor.PlayerBuilds.AndroidSmoke -logFile "$OUT/build.log"
fi
# The build restarts the adb server, so the device can be offline for a moment.
"$ADB" wait-for-device
"$ADB" uninstall $APP >/dev/null 2>&1 || true
"$ADB" install -r Builds/ArrowEscapeSmoke.apk >/dev/null
# Android asks once before it hides the system bars, and that dialog would take the focus.
"$ADB" shell settings put secure immersive_mode_confirmations confirmed

# Starts one launch and waits until its process is gone.
run() {
  echo "-smoke $1 smoke" > "$OUT/args.txt"
  "$ADB" shell mkdir -p $FILES
  "$ADB" push "$OUT/args.txt" $FILES/smoke-args.txt >/dev/null
  "$ADB" logcat -c
  "$ADB" shell monkey -p $APP -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1
  sleep 5
  for _ in $(seq 1 200); do
    "$ADB" shell pidof $APP >/dev/null || break
    sleep 2
  done
  "$ADB" logcat -d > "$OUT/$1.log"
}

run first
"$ADB" pull $FILES/smoke/first.txt "$OUT/" >/dev/null
if grep -q '^FAIL' "$OUT/first.txt"; then
  cat "$OUT/first.txt"
  exit 1
fi
run second
"$ADB" pull $FILES/smoke "$OUT/files" >/dev/null
cp "$OUT/files/second.txt" "$OUT/"
cat "$OUT/first.txt" "$OUT/second.txt"
! grep -q '^FAIL' "$OUT/first.txt" "$OUT/second.txt"
