#!/bin/bash
# 烧玉米小游戏 · 安卓版构建脚本（开源版）
# 依赖：Android SDK build-tools（aapt2/d8/zipalign/apksigner/aapt）、android.jar、ecj.jar
# 请将工具放入 tools/ 或用环境变量指定；签名密钥与密码需自备。
set -e

BT="${ANDROID_BUILD_TOOLS:-$PWD/tools/build-tools}"
AJ="${ANDROID_JAR:-$PWD/tools/android.jar}"
ECJ="${ECJ_JAR:-$PWD/tools/ecj.jar}"

KS="${KEYSTORE:-$PWD/corn.keystore}"
KS_ALIAS="${KEYSTORE_ALIAS:-corn}"
KS_PASS="${KEYSTORE_PASS:-}"

mkdir -p build/classes build/dex build/assets
python3 make_icon.py
"$BT/aapt2" compile --dir res -o build/res.zip
"$BT/aapt2" link -o build/base.apk -I "$AJ" --manifest AndroidManifest.xml -R build/res.zip --auto-add-overlay
java -jar "$ECJ" -source 8 -target 8 -nowarn -cp "$AJ" -d build/classes src/com/laomushi/corn/MainActivity.java
"$BT/d8" --release --lib "$AJ" --output build/dex $(find build/classes -name '*.class')
cp assets/game.html build/assets/game.html
cp assets/zcool-game.ttf build/assets/zcool.ttf
cd build
cp dex/classes.dex classes.dex
zip -q base.apk classes.dex assets/game.html assets/zcool.ttf
"$BT/zipalign" -f 4 base.apk aligned.apk
if [ -z "$KS_PASS" ]; then
  echo "错误：请设置 KEYSTORE_PASS 环境变量（发布签名请使用自己的密钥）"
  exit 1
fi
"$BT/apksigner" sign --ks "$KS" --ks-pass pass:"$KS_PASS" --key-pass pass:"$KS_PASS" \
  --ks-key-alias "$KS_ALIAS" --out ../烧玉米.apk aligned.apk
cd ..
"$BT/apksigner" verify --print-certs 烧玉米.apk
"$BT/aapt" dump badging 烧玉米.apk | head -8
ls -la 烧玉米.apk
echo BUILD_OK
