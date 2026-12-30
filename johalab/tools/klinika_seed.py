# Klinika katalogidan (cat.json) JohaLAB uchun xizmat, xona va shablonlar to'plamini tuzadi.
# Ishlatish: python3 klinika_seed.py cat.json ../src/JohaLab.Server/Seed/klinika.json
import json,re,sys
o=json.load(open(sys.argv[1],encoding='utf8')); k=lambda s: re.sub(r'[^\w]+','',(s or '').lower()); cap=lambda s:s[:1].upper()+s[1:]
def clean(t):
    # aniq shifokor ismi, sana va imzo qatorlari shablonda qolmaydi
    out=[l.rstrip() for l in (t or '').replace('\r','').split('\n') if not re.match(r'^\s*(Врач|Дата|Подпись|ФИО|Ф\.И\.О)\b',l)]
    s='\n'.join(out); s=re.sub(r'\n{3,}','\n\n',s).strip(); assert not re.search(r'[А-ЯЁ][а-яё]+(ов|ев|ин)\s+[А-ЯЁ]\.\s?[А-ЯЁ]',s),s[-200:]; return s
rooms=[]
for q in o['DQ_DEF']: rooms.append(dict(k=q['k'],n=q['uz'],ru=q['ru'],pre=q['pre'],kind=3 if q.get('t')=='doc' else 4,spec=q['uz'] if q.get('t')=='doc' else '',min=15 if q['k'] not in('mrt','endo','mskt','neuro') else 30))
rooms.append(dict(k='anest',n='Anesteziolog-reanimatolog',ru='Анестезиолог-реаниматолог',pre='AN',kind=3,spec='Anesteziolog',min=15))
S=[];seen={}
def add(cat,grp,uz,ru,en,price,act,room,kind):
    key=(kind,k(ru))
    if key in seen:
        s=seen[key]; s['price']=s['price'] or price; s['active']=s['active'] or act; return
    s=dict(cat=cat,group=grp,uz=cap(uz.strip()),ru=re.sub(r'\s+',' ',ru).strip(),en=en,price=price,active=act,room=room,kind=kind); seen[key]=s; S.append(s)
RG={'Ultratovush (UZI)':('uzi','uzd'),'Dopler':('uzi','uzd'),'MSKT / KT':('nur','mskt'),'Elektrokardiografiya (EKG)':('func','func')}
SP=[(r['ru'].split(' (')[0].lower()[:6],r['k']) for r in rooms if r['kind']==3]
for x in o['LAB_PRICES']:
    if x[7]=='lab': continue
    if x[7]=='diag': c,r=RG[x[0]]; add(c,x[0],x[1],x[2],x[9],x[3],x[8],r,4)
    elif x[7]=='proc': add('muolaja',x[0],x[1],x[2],x[9],x[3],x[8],'proc',5)
    else: r=next((b for a,b in SP if a in x[2].lower()),'nevr' if 'НЕВРОПАТ' in x[2] else 'ter'); add('shifokor','Shifokor konsultatsiyasi',x[1],x[2],x[9],x[3],x[8],r,3)
CT={'rg':('nur','Rentgen'),'mrt':('nur','MRT'),'func':('func','Funksional diagnostika'),'neuro':('func','EEG va neyrofiziologiya'),'endo':('endo','Endoskopiya'),'uzd':('uzi','Ultratovush (UZI)')}
for x in o['DIAG_CAT']: c,g=CT[x[5]]; add(c,g,x[2],x[3],x[4],0,0,x[5],4)
for s in o['services']:
    if s['cat']=='consult': add('shifokor','Shifokor konsultatsiyasi',s['name_uz'],s['name_ru'],s.get('name_en') or '',s['price'] or 0,1 if s['active'] else 0,s['q'],3)
for n in o['OP_TPL']: add('oper','Kichik operatsiyalar',n[0],n[1],'',0,0,'oper',7)
pre={r['k']:r['pre'] for r in rooms}; pre.update(proc='PRC',oper='OPR'); num={}
for s in S: num[s['room']]=num.get(s['room'],0)+1; s['code']=f"{pre[s['room']]}-{num[s['room']]:02d}"
T=[]
for t in o['DQ_TPL_DEF']:
    if any(t['q']==d['q'] for d in o['DOC_TPL_DEF']): continue
    T.append(dict(kind=4,room=t['q'],n=t['n'],body=clean(t['p']),concl=clean(t['c'])))
for t in o['DOC_TPL_DEF']:
    f=t['f']; T.append(dict(kind=3,room=t['q'],n=t['n'],body=clean(f"Жалобы: {f['zh'] or '___'}\nАнамнез: {f['an'] or '___'}\n\nОбъективно:\n{f['ob']}"),concl=clean(f"Диагноз: {f['ds'] or '___'}\nРекомендации: {f['tv'] or '___'}")))
for n in o['OP_TPL']: T.append(dict(kind=7,room='',n=n[0]+' ('+n[2]+')',body=clean(n[3]),concl=''))
PN=dict(abd="Qorin bo'shlig'i",kid='Buyrak',thy='Qalqonsimon bez',breast="Ko'krak bezi",gyn='Ginekologiya',scrot='Moyak',nsg='Neyrosonografiya',prost='Prostata',preg='Homiladorlik')
P=[dict(room='uzd',n=PN[a],text=clean(v)) for a,L in o['DQ_CONCL_PRESETS'].items() for v in L]
cats=[dict(k='lab',n='Laboratoriya',ru='Лаборатория',icon='flask-conical',kind=0),dict(k='shifokor',n='Shifokor qabuli',ru='Приём врача',icon='stethoscope',kind=3),dict(k='uzi',n='UZD va dopler',ru='УЗИ и допплер',icon='scan-line',kind=4),dict(k='nur',n='MSKT, MRT, rentgen',ru='МСКТ, МРТ, рентген',icon='radar',kind=4),dict(k='func',n='Funksional diagnostika',ru='Функциональная диагностика',icon='activity',kind=4),dict(k='endo',n='Endoskopiya',ru='Эндоскопия',icon='eye',kind=4),dict(k='muolaja',n='Muolaja',ru='Процедуры',icon='syringe',kind=5),dict(k='oper',n='Operatsiya',ru='Операции',icon='slice',kind=7)]
json.dump(dict(cats=cats,rooms=rooms,services=S,templates=T,phrases=P),open(sys.argv[2],'w',encoding='utf8'),ensure_ascii=False,separators=(',',':'))
import collections; print(len(S),collections.Counter((s['cat'],s['active']) for s in S),len(T),len(P)); print('takror kod',len(S)-len({s['code'] for s in S}))
