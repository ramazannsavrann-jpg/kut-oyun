#!/bin/bash
# Kahraman ve canavar üretiminin ham verisi (hepsi CC0) /tmp/mh altına iner; ardından:
#   cp araclar/gercek/insan/* /tmp/mh/is/ && cd /tmp/mh/is && python3 pul.py && python3 doku2.py && python3 doku3.py
#   python3 alp.py            -> /tmp/mh/cik/alp.fbx, alp_r/n/m.png     (kam, avci, ocakli, obur, konco, boga, rahip, kurt2 aynı)
#   RENK=kizil python3 avci.py -> kostüm rengi: kos_avci_kizil_r.png     (rahip: duman turkuaz fildisi, ocakli: altin gumus kan, kurt2: boz ak)
#   python3 alp.py esya        -> çanta resimleri; sonra araclar/gercek/esya_renk.py
#   ./oyuna.sh "alp kam" Alp,Kam -> oyuna koyar, oyun içinde resim çeker (/tmp/mh/oy)
set -e; mkdir -p /tmp/mh/{is,cik,dok,th,acg,pk,x} && cd /tmp/mh
[ -d mh ] || { git clone -q --depth 1 --filter=blob:none --sparse https://github.com/makehumancommunity/makehuman mh; (cd mh && git sparse-checkout set makehuman/data/3dobjs makehuman/data/targets makehuman/data/rigs); }
B=http://files.makehumancommunity.org/asset_packs
[ -d x/sys ] || { curl -sL -o sys.zip $B/makehuman_system_assets/makehuman_system_assets_cc0.zip; mkdir -p x/sys; unzip -qo sys.zip -d x/sys; }
for p in suits02 shoes01 skins01 skins02 pants01; do [ -d x/$p ] || { curl -sL -o pk/$p.zip $B/$p/${p}_cc0.zip; mkdir -p x/$p; unzip -qo pk/$p.zip -d x/$p; }; done
for a in Chainmail004 Leather033C Leather033A Leather026 Fabric045 Fabric066 Metal024 Metal021 Metal017 Metal048C Metal054A PaintedWood008C PaintedWood005; do [ -d acg/$a ] || { curl -sL -A kut -o acg/$a.zip "https://ambientcg.com/get?file=${a}_1K-JPG.zip"; mkdir -p acg/$a; unzip -qo acg/$a.zip -d acg/$a; }; done
mkdir -p /tmp/model/ham/wolf-1/x; [ -f /tmp/model/ham/wolf-1/x/wolf.blend ] || { u=$(curl -sL -A Mozilla/5.0 https://opengameart.org/content/wolf-1 | grep -oE 'https?://opengameart.org/sites/default/files/[^"]*wolf[^"]*\.zip' | head -1); curl -sL -A Mozilla/5.0 -o /tmp/model/ham/wolf-1/wolf.zip "$u"; unzip -qo /tmp/model/ham/wolf-1/wolf.zip -d /tmp/model/ham/wolf-1/x; }
