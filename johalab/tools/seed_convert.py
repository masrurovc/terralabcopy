"""Muallifning avvalgi loyihasidan (Klinika) katalogni JohaLAB boshlang'ich to'plamiga aylantiradi.
python3 seed_convert.py klinika_seed.json chiqish.json"""
import json,sys,re,collections
d=json.load(open(sys.argv[1],encoding='utf-8'))
UZ={'WBC':'Leykotsitlar','RBC':'Eritrotsitlar','HGB':'Gemoglobin','HCT':'Gematokrit','PLT':'Trombotsitlar','MCV':"Eritrotsitning o'rtacha hajmi",'MCH':"Eritrotsitdagi o'rtacha gemoglobin",'MCHC':"Eritrotsitdagi gemoglobinning o'rtacha konsentratsiyasi",'RDW-CV':'Eritrotsitlar anizotsitozi (CV)','RDW-SD':'Eritrotsitlar anizotsitozi (SD)','MPV':"Trombotsitning o'rtacha hajmi",'PDW':'Trombotsitlar anizotsitozi','PCT':'Trombokrit','P-LCR':'Yirik trombotsitlar ulushi','P-LCC':'Yirik trombotsitlar soni','СОЭ':'Eritrotsitlar cho\'kish tezligi (EChT)','Lymph%':'Limfotsitlar, %','Gran%':'Granulotsitlar, %','Mid%':"O'rta hujayralar, %",'Lymph#':'Limfotsitlar, mutlaq','Gran#':'Granulotsitlar, mutlaq','Mid#':"O'rta hujayralar, mutlaq",'NEU%':'Neytrofillar, %','LYM%':'Limfotsitlar, %','MON%':'Monotsitlar, %','EOS%':'Eozinofillar, %','BAS%':'Bazofillar, %','NEU#':'Neytrofillar, mutlaq','LYM#':'Limfotsitlar, mutlaq','MON#':'Monotsitlar, mutlaq','EOS#':'Eozinofillar, mutlaq','BAS#':'Bazofillar, mutlaq','PRO':'Oqsil','SG':"Solishtirma og'irlik",'BIL':'Bilirubin','GLU':'Glyukoza','KET':'Keton tanachalari','URO':'Urobilinogen','NIT':'Nitritlar','LEU':'Leykotsitlar (test-tasma)','BLD':'Yashirin qon','pH':'Reaksiya (pH)','ASC':'Askorbin kislota','PT':'Protrombin vaqti','INR':'XNN (INR)','aPTT':'AQTV (APTT)','FIB':'Fibrinogen','TT':'Trombin vaqti','DD':'D-dimer'}
UZN={'Количество':'Miqdori','Цвет':'Rangi','Прозрачность':'Tiniqligi','Белок':'Oqsil','Удельный вес':"Solishtirma og'irlik",'Реакция':'Reaksiya (pH)','Реакция (pH)':'Reaksiya (pH)','Слизь':'Shilliq','Бактерии':'Bakteriyalar','Споры дрожжевых грибков':"Achitqi zamburug'lari sporasi",'Лейкоциты':'Leykotsitlar','Эритроциты':'Eritrotsitlar','Консистенция':'Konsistensiya','Форма':'Shakli','Запах':'Hidi','Мышечные волокна':'Mushak tolalari','Крахмал':'Kraxmal','Глюкоза':'Glyukoza','Билирубин':'Bilirubin','Кетоновые тела':'Keton tanachalari','Уробилиноген':'Urobilinogen','Нитриты':'Nitritlar','Скрытая кровь':'Yashirin qon'}
CONT=[('edta','EDTA (qon)','ЭДТА (кровь)','#8E5BD0',3.0,'EDTA'),('pedta','PZR EDTA (qon)','ПЦР ЭДТА','#B79AE6',3.0,'PEDTA'),('serum','Zardob, ivituvchi','Сыворотка, активатор','#D6303F',4.0,'SER'),('gel','Zardob, gelli','Сыворотка, гель','#E8B417',5.0,'GEL'),('citrate','Sitrat 1:9','Цитрат 1:9','#58A9E0',2.7,'CIT'),('esr','Sitrat EChT 1:4','Цитрат СОЭ 1:4','#23262E',1.6,'SOE'),('fluor','Ftorid (glyukoza)','Фторид (глюкоза)','#8C97A6',2.0,'GLU'),('hep','Geparin','Гепарин','#2E9E62',4.0,'HEP'),('urine','Siydik idishi','Контейнер мочи','#E5C94A',50,'URI'),('stool','Najas idishi','Контейнер кала','#8A6238',20,'KAL'),('smear','Surtma oynachasi','Мазок, стекло','#3DA79A',0,'MAZ'),('psmear','PZR surtma','ПЦР мазок','#147F74',1.5,'PMAZ'),('scrape','Qirma','Соскоб','#7A8794',0,'SOS'),('swab','Tampon (bak ekma)','Тампон (посев)','#C96B2C',0,'BAK'),('other','Boshqa idish','Другой контейнер','#A3ACBA',10,'LAB')]
DEPT=[('hem','Gematologiya','Гематология','#D6303F'),('bio','Biokimyo','Биохимия','#0B5CFF'),('coa','Koagulologiya','Коагулология','#58A9E0'),('ifa','Immunologiya (IFA, IXLA)','Иммунология (ИФА, ИХЛА)','#8E5BD0'),('pcr','PZR (molekulyar)','ПЦР','#147F74'),('cli','Klinik (umumiy)','Общеклинический','#E5A614'),('mic','Mikrobiologiya','Микробиология','#C96B2C'),('all','Allergologiya','Аллергология','#C2489A'),('exp','Ekspress testlar','Экспресс-тесты','#2E9E62')]
DM={'Gematologiya':'hem','Biokimyo':'bio','Koagulogramma':'coa','IFA / IXLA':'ifa','PZR (PCR)':'pcr','Klinik tahlillar':'cli','Bakteriologik ekma':'mic','Allergiya':'all','Ekspress testlar':'exp','Dermatologiya':'cli'}
FT={f:t['k'] for t in d['tubes'] for f in t['forms']}
TAT={'hem':3,'bio':4,'coa':3,'ifa':24,'pcr':24,'cli':3,'mic':120,'all':48,'exp':1}
OAK={'CBC':'oak','CBC-DIFF':'oakr','CBC5':'oak5','CBC,RET':'oakx'}
def num(s):
    return s
def refs(nr):
    out=[]
    for s in d['norm'].get(nr or '',[]) or []:
        if s.get('lo') is None and s.get('hi') is None and not s.get('zach'):continue
        a0,a1=s.get('amin'),s.get('amax')
        if s.get('grp')=='adult' and a0 is None and a1 is None:a0=18
        if s.get('grp')=='child' and a0 is None and a1 is None:a1=18
        if s.get('grp')=='newborn' and a0 is None and a1 is None:a1=0.08
        r={}
        if s.get('sex'):r['sex']=1 if s['sex']=='M' else 2
        if a0:r['a0']=round(a0*365.25)
        if a1:r['a1']=round(a1*365.25)
        if s.get('ph'):r['phase']={'fol':1,'ovu':2,'lut':3,'meno':4}[s['ph']];r['sex']=2
        if s.get('preg'):r['preg']=1;r['sex']=2
        if s.get('wmin') or s.get('wmax'):r['preg']=1;r['sex']=2;r['w0']=s.get('wmin') or 1;r['w1']=s.get('wmax') or 42
        if s.get('lo') is not None:r['lo']=s['lo']
        if s.get('hi') is not None:r['hi']=s['hi']
        if s.get('zach'):r={'text':s['text'],'preg':1,'sex':2}
        out.append(r)
    return out
def param(r,i,uzname=None):
    if 's' in r:return {'t':'h','ru':r['s'],'uz':r['s']}
    c=(r.get('c') or '').strip();n=(r.get('n') or '').strip();g=(r.get('g') or '').strip();full=(g+': '+n) if g and g!=n else n
    p={'code':c,'ru':full,'uz':uzname or UZ.get(c) or UZN.get(n) or full,'en':d['enc'].get(c) or d['enn'].get(n) or ''}
    if g and not uzname and c not in UZ:p['uz']=full
    u=(r.get('u') or '').strip()
    if u:p['unit']=u
    R=refs(r.get('nr'));o=r.get('o');nr=(r.get('nr') or '').strip()
    if o:p['t']='c';p['choices']=o
    elif R or u:p['t']='n'
    elif nr and not re.search(r'\d',nr):
        p['t']='c';p['choices']={'Отрицательно':['Отрицательно','Положительно','Сомнительно'],'Не обнаружено':['Не обнаружено','Обнаружено'],'не обнаружено':['не обнаружено','обнаружено'],'Abs':['Abs','-','+','++','+++']}.get(nr,[nr])
    else:p['t']='n' if not nr else 't'
    if R:p['refs']=R
    elif nr:p['refs']=[{'text':nr}]
    if r.get('d'):p['def']=r['d']
    elif p['t']=='c' and nr in p.get('choices',[]):p['def']=nr
    dec=[len(m.split(',')[1]) for m in re.findall(r'\d+,\d+',nr)];
    if p['t']=='n' and dec:p['dec']=max(dec)
    l=d['lnd'].get(c+'|'+u) or d['lnd'].get(c)
    if l and isinstance(l,str):p['loinc']=l
    k=d['crit'].get(c)
    if k and p['t']=='n' and not (c in('PRO','GLU','K') and u==''):
        if 'lo' in k:p['cl']=k['lo']
        if 'hi' in k:p['ch']=k['hi']
    return p
tests=[];groups=[];used=collections.Counter()
for P in d['prices']:
    grp,uz,ru,price,form,code,_,cat,act,en,sec,nr,unit=(P+['']*13)[:13]
    if cat!='lab':continue
    if form=='grib' and re.match(r'f\d+',code):form='gen'
    if sec not in DM:continue
    dep=DM[sec]
    if grp not in groups:groups.append(grp)
    kind=1 if form=='bak' and not re.match(r'BRU-',code) else 0
    if form=='gen':
        if dep=='pcr':cont='pedta' if 'gepatit' in grp.lower() else 'psmear'
        elif dep=='cli':cont='urine' if 'Siydik' in grp else 'stool' if 'Najas' in grp else 'scrape' if 'Dermat' in grp else 'other'
        else:cont={'hem':'edta','bio':'serum','coa':'citrate','ifa':'serum','all':'serum','exp':'serum'}.get(dep,'other')
    elif form=='bak':cont='urine' if 'siydik' in uz.lower() else 'stool' if 'najas' in uz.lower() else 'serum' if code.startswith('BRU') else 'swab'
    else:cont=FT.get(OAK.get(code,form),'other')
    ps=[]
    if kind==1:pass
    elif form in('gen','bak'):
        cs=[x for x in code.split(',') if x] or ['']
        for i,c in enumerate(cs):
            q={'n':ru if len(cs)==1 else ru+' · '+c,'c':c,'nr':nr,'u':unit};ps.append(param(q,i,uz if len(cs)==1 else uz+' · '+c))
    else:
        b=d['blanks'][OAK.get(code,form) if form=='oak' else form]
        rows=b['rows'];want=[x for x in code.split(',')] if b.get('byOrder') else None
        for i,r in enumerate(rows):
            if want and r.get('c') not in want:continue
            ps.append(param(r,i))
        if not ps:ps=[{'code':code,'t':'t','ru':ru,'uz':uz,'en':en}]
    seen=collections.Counter()
    for i,p in enumerate(ps):
        if p.get('t')=='h':continue
        c=p.get('code') or 'P%02d'%(i+1);seen[c]+=1;p['code']=c if seen[c]==1 else f'{c}~{seen[c]}'
    base=re.sub(r'\s+','',code) or 'T';used[base]+=1;tc=base if used[base]==1 else f'{base}-{used[base]}'
    t={'code':tc,'uz':uz,'ru':ru,'en':en,'group':grp,'dept':dep,'cont':cont,'price':price,'active':1 if act else 0,'tat':TAT[dep],'params':ps}
    if kind:t['kind']=1
    if re.search(r'HIV|\bОИВ\b|ВИЧ',code+' '+ru) or code in('RW','TPHA','SYPH'):t['restricted']=1
    tests.append(t)
F={'BIL-I':'[BIL-T]-[BIL-D]','GLOB':'[TP]-[ALB]','VLDL-C':'[TG]/2.2','LDL-C':'if([TG]<4.5,[TC]-[HDL-C]-[TG]/2.2,na)','КА':'([TC]-[HDL-C])/[HDL-C]'}
for t in tests:
    if len(t['params'])==1 and t['params'][0].get('code') in F:t['params'][0]['formula']=F[t['params'][0]['code']]
ORG=[('eco','Escherichia coli','Enterobacterales'),('kpn','Klebsiella pneumoniae','Enterobacterales'),('kox','Klebsiella oxytoca','Enterobacterales'),('ecl','Enterobacter cloacae','Enterobacterales'),('eae','Klebsiella aerogenes','Enterobacterales'),('cfr','Citrobacter freundii','Enterobacterales'),('pmi','Proteus mirabilis','Enterobacterales'),('pvu','Proteus vulgaris','Enterobacterales'),('mmo','Morganella morganii','Enterobacterales'),('sma','Serratia marcescens','Enterobacterales'),('','Salmonella enterica','Enterobacterales'),('','Shigella flexneri','Enterobacterales'),('','Shigella sonnei','Enterobacterales'),('pae','Pseudomonas aeruginosa','Pseudomonas'),('aba','Acinetobacter baumannii','Acinetobacter'),('pma','Stenotrophomonas maltophilia','Stenotrophomonas'),('sau','Staphylococcus aureus','Staphylococcus'),('sep','Staphylococcus epidermidis','Staphylococcus'),('shl','Staphylococcus haemolyticus','Staphylococcus'),('sap','Staphylococcus saprophyticus','Staphylococcus'),('efa','Enterococcus faecalis','Enterococcus'),('efm','Enterococcus faecium','Enterococcus'),('spn','Streptococcus pneumoniae','Streptococcus'),('spy','Streptococcus pyogenes','Streptococcus'),('','Streptococcus agalactiae','Streptococcus'),('','Streptococcus viridans','Streptococcus'),('hin','Haemophilus influenzae','Haemophilus'),('mca','Moraxella catarrhalis','Moraxella'),('ngo','Neisseria gonorrhoeae','Neisseria'),('nme','Neisseria meningitidis','Neisseria'),('','Campylobacter jejuni','Campylobacter'),('','Yersinia enterocolitica','Enterobacterales'),('','Corynebacterium diphtheriae','Corynebacterium'),('','Bacteroides fragilis','Anaeroblar'),('','Clostridioides difficile','Anaeroblar'),('cal','Candida albicans','Candida'),('cgl','Candida glabrata','Candida'),('ckr','Candida krusei','Candida'),('ctr','Candida tropicalis','Candida'),('cpa','Candida parapsilosis','Candida'),('','Aspergillus fumigatus','Mog\'or zamburug\'lari')]
have={o[1].lower() for o in ORG}
for o in d['org']:
    if o.lower() not in have:ORG.append(('',o,o.split()[0]))
ABX=[('AMP','Ampitsillin','Ампициллин','Penitsillinlar'),('AMC','Amoksitsillin/klavulanat','Амоксициллин/клавуланат','Penitsillinlar'),('PEN','Benzilpenitsillin','Бензилпенициллин','Penitsillinlar'),('OXA','Oksatsillin','Оксациллин','Penitsillinlar'),('TZP','Piperatsillin/tazobaktam','Пиперациллин/тазобактам','Penitsillinlar'),('FOX','Sefoksitin','Цефокситин','Sefalosporinlar'),('CXM','Sefuroksim','Цефуроксим','Sefalosporinlar'),('CRO','Seftriakson','Цефтриаксон','Sefalosporinlar'),('CTX','Sefotaksim','Цефотаксим','Sefalosporinlar'),('CAZ','Seftazidim','Цефтазидим','Sefalosporinlar'),('FEP','Sefepim','Цефепим','Sefalosporinlar'),('IPM','Imipenem','Имипенем','Karbapenemlar'),('MEM','Meropenem','Меропенем','Karbapenemlar'),('ETP','Ertapenem','Эртапенем','Karbapenemlar'),('GEN','Gentamitsin','Гентамицин','Aminoglikozidlar'),('AMK','Amikatsin','Амикацин','Aminoglikozidlar'),('TOB','Tobramitsin','Тобрамицин','Aminoglikozidlar'),('CIP','Siprofloksatsin','Ципрофлоксацин','Ftorxinolonlar'),('LVX','Levofloksatsin','Левофлоксацин','Ftorxinolonlar'),('MFX','Moksifloksatsin','Моксифлоксацин','Ftorxinolonlar'),('NOR','Norfloksatsin','Норфлоксацин','Ftorxinolonlar'),('NIT','Nitrofurantoin','Нитрофурантоин','Boshqa'),('FOS','Fosfomitsin','Фосфомицин','Boshqa'),('SXT','Ko-trimoksazol','Ко-тримоксазол','Boshqa'),('ERY','Eritromitsin','Эритромицин','Makrolidlar'),('AZM','Azitromitsin','Азитромицин','Makrolidlar'),('CLI','Klindamitsin','Клиндамицин','Linkozamidlar'),('VAN','Vankomitsin','Ванкомицин','Glikopeptidlar'),('TEC','Teykoplanin','Тейкопланин','Glikopeptidlar'),('LNZ','Linezolid','Линезолид','Oksazolidinonlar'),('TCY','Tetratsiklin','Тетрациклин','Tetratsiklinlar'),('DOX','Doksitsiklin','Доксициклин','Tetratsiklinlar'),('TGC','Tigetsiklin','Тигециклин','Tetratsiklinlar'),('CHL','Xloramfenikol','Хлорамфеникол','Boshqa'),('RIF','Rifampitsin','Рифампицин','Boshqa'),('COL','Kolistin','Колистин','Polimiksinlar'),('FLU','Flukonazol','Флуконазол','Antifungal'),('ITR','Itrakonazol','Итраконазол','Antifungal'),('VOR','Vorikonazol','Вориконазол','Antifungal'),('AMB','Amfoteritsin B','Амфотерицин B','Antifungal'),('NYS','Nistatin','Нистатин','Antifungal'),('CLO','Klotrimazol','Клотримазол','Antifungal')]
MODELS=[{'k':m['k'],'b':m['b'],'n':m['name'],'kind':m['kind'],'p':m['proto'],'c':m['conn']} for m in d['models']]
out={'departments':[dict(zip(('code','uz','ru','color'),x)) for x in DEPT],'containers':[dict(zip(('code','uz','ru','color','vol','short'),x)) for x in CONT],'groups':groups,'tests':tests,'organisms':[dict(zip(('code','name','grp'),x)) for x in ORG],'antibiotics':[dict(zip(('code','uz','ru','cls'),x)) for x in ABX],'models':MODELS,'alias':d['syn'],'conv':d['conv'],'icd':d['mkb'],'reject':[{'name':x['name'],'pre':1 if x.get('pre') else 0} for x in d['nr']]}
json.dump(out,open(sys.argv[2],'w',encoding='utf-8'),ensure_ascii=False,separators=(',',':'))
print('tahlil',len(tests),'faol',sum(t['active'] for t in tests),'korsatkich',sum(len(t['params']) for t in tests),'meyor',sum(len(p.get('refs',[])) for t in tests for p in t['params']),'guruh',len(groups),'model',len(MODELS),'maxfiy',sum(t.get('restricted',0) for t in tests),'loinc',sum(1 for t in tests for p in t['params'] if p.get('loinc')),'kritik',sum(1 for t in tests for p in t['params'] if 'cl' in p or 'ch' in p))
print(collections.Counter(p.get('t') for t in tests for p in t['params']),collections.Counter(t['cont'] for t in tests))
