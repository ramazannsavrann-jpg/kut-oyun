#!/bin/bash
# oyuna.sh "alp kam" "Alp,Kam" : modeli oyuna koy, içe al, resim çek
cd /home/claude/kut-oyun; D=unity/KUT/Assets/KUT/Gercek
for a in $1; do [ -f /tmp/mh/$a""2.blend ] && [ -z "$HAFIFSIZ" ] && python3 /tmp/mh/is/hafif2.py $a ${H:-6500} 2>&1 | grep "FBX $a"; cp /tmp/mh/cik/$a.fbx $D/Kisi/; [ -f /tmp/mh/cik/${a}_h.fbx ] && cp /tmp/mh/cik/${a}_h.fbx $D/Kisi/; cp /tmp/mh/cik/${a}_[rnm].png $D/Doku/; for f in $a ${a}_h; do m=$D/Kisi/$f.fbx.meta; [ -f $m ] && { g=$(grep -m1 '^guid' $m); printf 'fileFormatVersion: 2\n%s\n' "$g" > $m; }; done; done
rm -f unity/KUT/Temp/UnityLockfile; SATIR=60 araclar/unity.sh Aktar.Hepsi 2>&1 | grep -v ALSA | grep -E "error|Exception|taban|YOK|çıkış|Alp|Kam|Avci|Ocakli|Obur|Boga|konc"
rm -f unity/KUT/Temp/UnityLockfile; araclar/unity.sh ModelBak.Cek -cikti /tmp/mh/oy -kim $2 -boy ${B:-1.9} 2>&1 | grep -v ALSA | tail -4
