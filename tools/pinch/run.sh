#!/bin/bash
# Pinches the board of the running game with two real fingers through UI Automator, then takes screenshots.
# Usage: tools/pinch/run.sh   (the game must be open on the emulator)
set -euo pipefail
cd "$(dirname "$0")"
SDK="${SDK:-$HOME/DevTools/Unity/PlaybackEngines/AndroidPlayer/SDK}"
ADB="${ADB:-$HOME/DevTools/AndroidTools/platform-tools/adb}"
OUT="$PWD/../../artifacts/pinch"
WORK="$(mktemp -d)"
mkdir -p "$OUT"

JAR="$SDK/platforms/android-36/android.jar"
# Stubs are only compiled against. The device has the real UI Automator classes.
javac -nowarn -Xlint:-options --release 8 -cp "$JAR" -d "$WORK/stubs" $(find stubs -name '*.java')
javac -nowarn -Xlint:-options --release 8 -cp "$JAR:$WORK/stubs" -d "$WORK/classes" Pinch.java $(find runtime -name '*.java')
"$SDK/build-tools/36.0.0/d8" --lib "$JAR" --classpath "$WORK/stubs" --output "$WORK/pinch.jar" $(find "$WORK/classes" -name '*.class')
"$ADB" push "$WORK/pinch.jar" /data/local/tmp/pinch.jar >/dev/null

"$ADB" exec-out screencap -p > "$OUT/1-before.png"
"$ADB" shell uiautomator runtest /data/local/tmp/pinch.jar -c Pinch#testZoomIn | tail -2
sleep 1
"$ADB" exec-out screencap -p > "$OUT/2-zoomed-in.png"
"$ADB" shell uiautomator runtest /data/local/tmp/pinch.jar -c Pinch#testZoomOut | tail -2
sleep 1
"$ADB" exec-out screencap -p > "$OUT/3-zoomed-out.png"
rm -rf "$WORK"
