# Bir xil o'zbekcha nom olgan turli analizlarni ruscha asliga qarab ajratadi. seed.json ni o'zgartiradi, o'zgarishlarni klinika.json ga "rename" bo'lib yozadi.
import json,re,collections,sys
P='src/JohaLab.Server/Seed/'; d=json.load(open(P+'seed.json',encoding='utf8')); K=json.load(open(P+'klinika.json',encoding='utf8')); T=d['tests']; old={t['code']:t['uz'] for t in T}
M={"CBC-DIFF-2":"Kengaytirilgan qon tahlili (eski shakli)","CPN-G-2":"Chlamydia pneumoniae ga IgG antitelalar (IFA)","CHL-G-2":"Chlamydia trachomatis ga IgG antitelalar (IFA)","HBsAg-I-2":"HBsAg, gepatit B antigeni (IFA)","HBsAg-C":"HBsAg, tasdiqlovchi test (IXLA)","HBsAg-C-2":"HBsAg, tasdiqlovchi test (IFA)","aHBs-3":"HBsAg ga IgG antitelalar, anti-HBs (IFA)","aHBs-M":"HBsAg ga IgM antitelalar (IFA)","HBeAg-2":"HBeAg, gepatit B antigeni (IXLA)","aHBe-2":"HBeAg ga antitelalar, anti-HBe (IXLA)","aHCV-2":"Gepatit C ga umumiy antitelalar, anti-HCV (IFA)","aHCV-C":"Gepatit C, tasdiqlovchi test (IXLA)","APS-G-2":"Antifosfolipid antitelalar IgG (IXLA)","APS-M-2":"Antifosfolipid antitelalar IgM (IXLA)","ALG64-R-2":"Allergopanel 64, nafas yo'li allergenlari","CT,UU,MG":"Xlamidiya, ureaplazma, mikoplazma: kompleks PZR (sifatli)","CMV,HSV":"Sitomegalovirus va oddiy gerpes: kompleks PZR (sifatli)"}
MAT=[("носа и зева","Burun va tomoqdan"),("зева, ран, глаз","Tomoq, yara, ko'z, quloq, siydik va safrodan"),("зева","Tomoqdan"),("раневой","Yara yuzasidan"),("парадонтальн","Paradontal kanaldan"),("цервикальн","Servikal kanaldan"),("вагинальн","Qindan"),("полости рта","Og'iz bo'shlig'idan"),("уретры","Uretradan"),("левой молочной","Chap ko'krak sutidan"),("правой молочной","O'ng ko'krak sutidan"),("грудного молока","Ko'krak sutidan"),("испражнений","Najasdan"),("кала","Najasdan"),("мокроты","Balg'amdan"),("крови","Qondan"),("мочи","Siydikdan"),("биологического материала","Biologik materialdan")]
TG=[("дифтерию","difteriyaga"),("Bordetella","Bordetella pertussis ga"),("Neisseria","Neisseria meningitidis ga"),("стерильность","sterillikka"),("гемокультуру","gemokulturaga (tif, paratif)"),("иерсинии","iyersiniyaga"),("дисбактер","ichak disbakteriozga"),("брюшной тиф","qorin tifi va paratif A, B ga"),("энтеропатогенн","enteropatogen esherixiyaga"),("сальмонел","salmonellyozga"),("патогенную и условно","patogen va shartli patogen floraga"),("Candida","Candida zamburug'iga"),("противогрибков","Candida zamburug'iga"),("микрофлору","mikrofloraga")]
def bac(r):
    m=next((u for k,u in MAT if k in r),None)
    if not m: return None
    g=next((u for k,u in TG if k in r),"mikrofloraga"); s="sezgirliksiz" if "без определения" in r else "sezgirlik bilan" if "с определением" in r else "analizatorda" if "анализатор" in r else "qo'lda, sof kulturasiz" if "без выделения" in r else "qo'lda, sof kultura ajratib" if "выделение" in r else "qo'lda" if "ручн" in r else ""
    return f"{m} {g} bakteriologik ekma"+(f" ({s})" if s else "")
def meth(r):
    r=r.lower(); return "IXLA" if "хемилюм" in r else "IFA" if "ифа" in r else "analizatorda" if "анализатор" in r else "qo'lda" if "ручн" in r else ""
def dups(): 
    g=collections.defaultdict(list)
    for t in T: g[t['uz'].lower()].append(t)
    return [v for v in g.values() if len(v)>1]
for t in T: t['ru']=re.sub(r'^1111','',t['ru']); t['uz']=t['uz'].replace('ikroflorra','ikroflora').replace('florraga','floraga')
for t in T:
    if t['code'] in M: t['uz']=M[t['code']]
for v in dups():
    for t in v:
        if t['code'].startswith('BAC') and (n:=bac(t['ru'])): t['uz']=n
for v in dups():
    for t in v[0 if len({meth(x['ru']) for x in v})>1 else 0:]:
        m=meth(t['ru'])
        if m and m not in t['uz']: t['uz']=t['uz']+f" ({m})"
for v in dups():
    for i,t in enumerate(sorted(v,key=lambda x:-x['active'])):
        if i: t['uz']+=f", {t['code']}"
R=[]
for t in T:
    o=old[t['code']]
    if o!=t['uz']:
        R.append([t['code'],o,t['uz']])
        for p in t['params']:
            if p['uz']==o: p['uz']=t['uz']
# xizmatlar
S={"U-05":"UZI: jigar, o't pufagi, taloq, me'da osti bezi, buyraklar, prostata","U-11":"UZI: jigar, o't pufagi, taloq, me'da osti bezi, buyraklar, moyaklar, prostata","U-13":"UZI: jigar, o't pufagi, taloq, me'da osti bezi, buyraklar, bachadon va tuxumdonlar","U-47":"Dopler va sonoelastografiya: qalqonsimon bez","P-03":"Pediatr birlamchi qabuli"}
for s in K['services']: s['uz']=S.get(s['code'],s['uz'].replace(' — ',': ',1))
for r in K['rooms']:
    if r['k']=='uzd': r['n']='UZI xonasi'
    elif r['k'] in('mskt','rg','mrt'): r['n']=r['n']+' xonasi'
for c in K['cats']:
    if c['k']=='uzi': c['n']='UZI va dopler'
K['rename']=R or K.get('rename',[]); json.dump(d,open(P+'seed.json','w',encoding='utf8'),ensure_ascii=False,separators=(',',':')); json.dump(K,open(P+'klinika.json','w',encoding='utf8'),ensure_ascii=False,separators=(',',':'))
print('ozgardi',len(R),'qolgan takror',len(dups()),[ (v[0]['uz'],[x['code'] for x in v]) for v in dups()][:5]); g=collections.Counter(s['uz'].lower() for s in K['services']); print('xizmat takror',[k for k,n in g.items() if n>1])
