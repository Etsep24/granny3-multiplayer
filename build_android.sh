#!/usr/bin/env bash
set -euo pipefail

# Automated Unity Android APK Build Script for Granny 3 Evolved Multiplayer
# Requires Unity Editor with Android Build Support (SDK, NDK, JDK) installed.

UNITY_BIN="${UNITY_PATH:-unity-editor}"
PROJECT_PATH="$(cd "$(dirname "$0")" && pwd)"

echo "[Build] Using Unity: $UNITY_BIN"
echo "[Build] Project Path: $PROJECT_PATH"

"$UNITY_BIN" \
  -batchmode \
  -quit \
  -projectPath "$PROJECT_PATH" \
  -buildTarget Android \
  -executeMethod Granny3.Multiplayer.Editor.AndroidBuildPipeline.BuildAndroidAPK \
  -logFile "$PROJECT_PATH/unity_android_build.log"

echo "[Build] Completed. Check Download/GrannyMultiplayer.apk"
