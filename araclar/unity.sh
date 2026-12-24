#!/bin/bash
# Unity'yi ekransız çalıştırır: ./unity.sh Aktar.Hepsi | OyunKur.Dene | OyunKur.Android
cd "$(dirname "$0")/.."; U=${UNITY:-$(ls -d ~/Unity/Hub/Editor/6000.3.31f1/Editor/Unity)}; L=/tmp/unity-${1#*.}.log; [ -f /opt/lavapipe/lvp_icd.json ] && export VK_ICD_FILENAMES=/opt/lavapipe/lvp_icd.json; Q=-quit; case $1 in *Dene|*Android|*Ios|*Cek) Q=;; esac; [ "${1#*.}" = Android ] && T="-buildTarget Android"; [ "${1#*.}" = Ios ] && T="-buildTarget iOS"
[ -f ~/.gradle/gradle.properties ] && [ -n "$HTTPS_PROXY" ] && sed -i "s/proxyPort=.*/proxyPort=${HTTPS_PROXY##*:}/" ~/.gradle/gradle.properties
xvfb-run -a "$U" -batchmode $Q $T -projectPath "$PWD/unity/KUT" -executeMethod Kut.Duzenleyici.$1 -logFile $L "${@:2}" >/dev/null 2>&1; k=$?; grep -aE "error CS|^KUT:|Shader error|Exception:|error:" $L | sort -u | head -${SATIR:-40}; echo "çıkış $k"
