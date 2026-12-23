#!/bin/bash
# APK'yı `apk` dalına koyar; telefondaki oyun surum.json dosyasına bakıp kendini günceller.
# ./yayinla.sh KUT.apk 3 "Türkçe not" "English note"
set -e; A=$(realpath "$1"); N=$2; R=$(git -C "$(dirname "$0")/.." remote get-url origin); D=$(mktemp -d); cd "$D"; git init -q -b apk; cp "$A" KUT.apk
python3 - "$N" "$3" "$4" <<'P'
import json,sys,hashlib,os
b=open('KUT.apk','rb').read(); json.dump(dict(no=int(sys.argv[1]),surum='0.1.'+sys.argv[1],mb=round(len(b)/1048576),sha256=hashlib.sha256(b).hexdigest(),tr=sys.argv[2],en=sys.argv[3]),open('surum.json','w'),ensure_ascii=False,indent=1)
P
printf '# KUT deneme sürümü\n\nAndroid 8 ve üstü, 64 bit telefon. Dosya: KUT.apk\n' > README.md; git add .; git -c user.name=Claude -c user.email=noreply@anthropic.com commit -qm "KUT deneme $N"; git push -qf "$R" apk; echo "yayımlandı: 0.1.$N"
