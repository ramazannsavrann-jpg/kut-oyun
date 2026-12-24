"""Oyunun müzikleri: hepsi CC0 (opengameart.org). İndirir, sesini eşitler, sonunu başına bağlar, Resources/Muzik altına yazar.
menu ve koy, kar: RandomMind; dev: Juhani Junkala (SubspaceAudio)."""
import subprocess, os, sys, json, re
H = 'https://opengameart.org/sites/default/files/'
P = {  # ad: (dosya, baş, son sessizliği atılır, bindirme sn)
    'menu': ('Lament_for_a_Warriors_Soul_REUPLOAD.mp3', 4),
    'koy': ('Exploration.wav', 4),
    'kar': ('Rising_Moon_0.mp3', 4),
    'dev': ('Juhani%20Junkala%20-%20Epic%20Boss%20Battle%20%5BSeamlessly%20Looping%5D.wav', 0),
}
K = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'KUT', 'Assets', 'KUT', 'Resources', 'Muzik'); T = '/tmp/muzik'; os.makedirs(K, exist_ok=True); os.makedirs(T, exist_ok=True)
def c(*a): return subprocess.run(a, capture_output=True, text=True)
def sure(f): return float(c('ffprobe', '-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', f).stdout)
for ad, (f, b) in P.items():
    h = f'{T}/{ad}' + os.path.splitext(f)[1]
    if not os.path.exists(h): c('curl', '-sL', '-A', 'Mozilla/5.0', '-o', h, H + f)
    t = f'{T}/{ad}_t.wav'  # baştaki ve sondaki sessizlik atılır
    s = 'silenceremove=start_periods=1:start_threshold=-55dB,areverse,silenceremove=start_periods=1:start_threshold=-50dB,areverse' if b else 'anull'
    c('ffmpeg', '-y', '-i', h, '-af', s + ',aresample=44100', '-ac', '2', t); L = sure(t)
    o = f'{K}/{ad}.ogg'; n = 'loudnorm=I=-19:TP=-2:LRA=9,aresample=44100'
    if b:  # son b saniye başın üstüne bindirilir: döngü duyulmaz
        g = f'[0]asplit=3[x][y][z];[x]atrim={L-b}:{L},asetpts=PTS-STARTPTS,afade=t=out:d={b}:curve=qsin[s];[y]atrim=0:{b},asetpts=PTS-STARTPTS,afade=t=in:d={b}:curve=qsin[i];[s][i]amix=2:normalize=0[k];[z]atrim={b}:{L-b},asetpts=PTS-STARTPTS[o];[k][o]concat=n=2:v=0:a=1,{n}[c]'
        r = c('ffmpeg', '-y', '-i', t, '-filter_complex', g, '-map', '[c]', '-c:a', 'libvorbis', '-q:a', '5', o)
    else: r = c('ffmpeg', '-y', '-i', t, '-af', n, '-c:a', 'libvorbis', '-q:a', '5', o)
    if r.returncode: print(r.stderr[-400:])
    print(ad, f'{L:.1f} sn -> {sure(o):.1f} sn, {os.path.getsize(o)//1024} KB')
