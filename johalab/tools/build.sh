#!/usr/bin/env bash
# JohaLAB ni Windows (x64) uchun yig'adi va o'rnatgichini tayyorlaydi. Linuxda ishlaydi: .NET SDK 10, makensis, python3 (cairosvg, pillow).
set -euo pipefail
cd "$(dirname "$0")/.."; VER=$(sed -n 's/.*<Version>\(.*\)<.*/\1/p' Directory.Build.props); OUT=dist/app; rm -rf dist/app dist/c dist/s; mkdir -p dist
P="-c Release -r win-x64 --self-contained true -p:DebugType=none -p:DebugSymbols=false -p:PublishReadyToRun=true -p:SatelliteResourceLanguages=en --nologo -v q"
dotnet publish src/JohaLab.Server $P -o dist/s; dotnet publish src/JohaLab.Client $P -o dist/c
# ikkala dastur bitta papkada: umumiy .NET fayllari takrorlanmaydi
python3 - <<'PY'
import os,shutil,hashlib
h=lambda p:hashlib.sha256(open(p,'rb').read()).hexdigest(); os.makedirs('dist/app',exist_ok=True); bad=[]
for d in ('dist/s','dist/c'):
    for r,_,fs in os.walk(d):
        for f in fs:
            s=os.path.join(r,f); t=os.path.join('dist/app',os.path.relpath(s,d)); os.makedirs(os.path.dirname(t),exist_ok=True)
            if f.endswith(('.pdb','.xml')) or f in('web.config','createdump.exe'): continue
            if os.path.exists(t) and h(t)!=h(s): bad.append((f,os.path.getsize(t),os.path.getsize(s)))
            shutil.copy2(s,t)
print('farqli umumiy fayllar:',bad)
PY
mkdir -p "$OUT/litsenziyalar"; find assets -name "*OFL*.txt" -exec cp {} "$OUT/litsenziyalar/" \;; cp assets/LICENSE-lucide.txt assets/LICENSE-pdfium.txt "$OUT/litsenziyalar/"; cp docs/QOLLANMA.txt "$OUT"/ 2>/dev/null || true
python3 - <<'PY'
import os,io
from PIL import Image,ImageDraw
import cairosvg
os.makedirs('installer/rasm',exist_ok=True)
def svg(p,w): return Image.open(io.BytesIO(cairosvg.svg2png(url=p,output_width=w))).convert('RGBA')
def grad(w,h,a,b):
    im=Image.new('RGB',(w,h)); d=ImageDraw.Draw(im)
    for y in range(h): t=y/(h-1); d.line([(0,y),(w,y)],fill=tuple(round(a[i]+(b[i]-a[i])*t) for i in range(3)))
    return im
S=3; im=grad(164*S,314*S,(13,30,92),(5,11,40)); m=svg('assets/johalab-mark.svg',128*S); im.paste(m,(18*S,70*S),m); im.resize((164,314),Image.LANCZOS).save('installer/rasm/chap.bmp')
im=Image.new('RGB',(150*S,57*S),'white'); a=svg('assets/johalab-app.svg',46*S); im.paste(a,(98*S,5*S),a); im.resize((150,57),Image.LANCZOS).save('installer/rasm/tepa.bmp')
L=[]; dirs=set()
for r,ds,fs in os.walk('dist/app'):
    rel=os.path.relpath(r,'dist/app').replace('/','\\'); pre='$INSTDIR\\' if rel=='.' else '$INSTDIR\\'+rel+'\\'
    if rel!='.': dirs.add(rel)
    L+= [f'Delete "{pre}{f}"' for f in sorted(fs)]
L+=[f'RMDir "$INSTDIR\\{d}"' for d in sorted(dirs,key=len,reverse=True)]; open('installer/ochirish.nsh','w',encoding='utf-8-sig').write('\n'.join(L)+'\n')
PY
(cd installer && makensis -V2 -INPUTCHARSET UTF8 ${TEZ:+-DTEZ=1} -DVER="$VER" johalab.nsi); du -sh dist/app; ls -la dist/*.exe
