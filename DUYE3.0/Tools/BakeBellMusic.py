"""Bake Grey Bell / Nocturne. Python 3 + NumPy. No samples or network required.
Run from anywhere. Stems share a 44.1 kHz timeline; tails wrap into the next bar.
"""
from pathlib import Path
from functools import lru_cache
import wave
import numpy as np

root=Path(__file__).resolve().parents[1]/'Assets/Resources/BellAudio'
S=44100
tau=2*np.pi
sine=np.sin
exp=np.exp
rng=np.random.default_rng(170441)
def tvec(sec):
    return np.arange(round(S*sec))/S
def hz(k):
    return 440*2**((k-69)/12)
def osc(t,f):
    return sine(tau*f*t)
def envelope(t,attack,release):
    return np.minimum(1,t/attack)**.76*np.minimum(1,(len(t)/S-t)/release)**1.3
def noise(t,lo,hi):
    f=np.fft.rfftfreq(len(t),1/S)
    shape=(1-exp(-(f/lo)**4))*exp(-(f/hi)**2)
    v=np.fft.irfft(np.fft.rfft(rng.standard_normal(len(t)))*shape,n=len(t))
    return v/max(.001,v.std())
def write(name,x,level,loop=False):
    x=x.copy()
    if not loop:
        x[:40]*=np.linspace(0,1,40)
        x[-882:]*=np.linspace(1,0,882)
    x-=np.mean(x,axis=0)
    if loop:
        x=.93*np.tanh(x*(level/.93)/np.sqrt(np.mean(x*x)))
    else:
        x=np.tanh(x*.9/np.percentile(abs(x),99.92))
        x*=level/np.max(abs(x))
    with wave.open(str(root/(name+'.wav')),'wb') as w:
        w.setparams((x.shape[1] if x.ndim==2 else 1,2,S,0,"NONE",""))
        w.writeframes(np.rint(x*32767).astype('<i2').tobytes())
    print(name,round(len(x)/S,3),'s  rms',round(float(np.sqrt((x*x).mean())),3),' peak',round(float(abs(x).max()),3),flush=True)

def put(bus,x,time,gain=1,pan=0):
    i=round(S*time)%len(bus)
    if bus.ndim==2 and x.ndim==1:
        x=x[:,None]*np.sqrt(np.array([1-pan,1+pan],np.float32))
    a=min(len(bus)-i,len(x))
    bus[i:i+a]+=gain*x[:a]
    if a<len(x):
        bus[:len(x)-a]+=gain*x[a:]

def hall(dry,decay=2.4,level=.39):
    # A different early reflection pattern at each ear followed by diffuse, darker returns.
    out=dry.copy()
    B=131072
    t=tvec(min(2.85,decay))
    for c in range(2):
        ir=noise(t,155,4600)*exp(-t*9/decay)+noise(t,90,1500)*exp(-t*5.6/decay)
        ir*=np.clip((t-.042)/.08,0,1)
        ir*=level/np.sqrt(sum(ir**2))
        for j in range(8):
            ir[int(S*(.027+j*.016+rng.uniform(-.005,.005)))]+=(.118-.01*j)*(-1)**j
        filt=np.fft.rfft(ir,2*B)
        mono=dry[:,c]*.62+dry[:,1-c]*.38
        for pos in range(0,len(mono),B):
            wet=np.fft.irfft(np.fft.rfft(mono[pos:pos+B],2*B)*filt,2*B)
            put(out[:,c],wet,pos/S)
    return out

def toll(t,f,decay=2.2):
    x=np.zeros_like(t)
    for i,(ratio,vol,d) in enumerate([(.501,.44,1.32),(1,1,1),(1.192,.41,.83),(1.501,.23,.66),(2.005,.52,.56),(2.723,.32,.42),(3.012,.17,.38),(4.184,.14,.25),(5.47,.07,.14),(7.53,.05,.08)]):
        x+=vol*(osc(t,f*ratio)+.68*osc(t,f*ratio*1.0031))*exp(-t/(d*decay))
    return .45*x*envelope(t,.004,.18)+.25*noise(t,150,4100)*exp(-80*t)
def drum(t,f):
    return (.69*sine(tau*(f*t+2.68*(1-exp(-t*49))))*exp(-6*t)+
        .28*osc(t,f*1.536)*exp(-9*t)+.25*noise(t,55,344)*exp(-10*t)+
        .28*noise(t,210,2840)*exp(-52*t)+.16*noise(t,1280,6000)*exp(-146*t))*envelope(t,.002,.053)

@lru_cache(maxsize=192)
def sample(inst,key,sec):
    f=hz(key)
    t=tvec(sec)
    x=np.zeros(len(t))
    if inst in ('gut','dulcimer'):
        bright=inst=='dulcimer'
        for h in range(1,14):
            amp=(.46+.55*abs(np.sin(h*1.08)))/h**(.95 if bright else 1.43)
            x+=amp*osc(t,f*h*(1+.000036*h*h))*exp(-t*(1.26+h*.6))
            x+=.41*amp*osc(t,f*h*1.0034)*exp(-t*(1.71+h*.44))
        x+=.09*noise(t,600,4600)*exp(-t*95)
        x*=envelope(t,.003,.12)
    elif inst=='bell':
        x=toll(t,f,1.48)*envelope(t,.003,.48)
    elif inst=='drum':
        x=drum(t,f)
    elif inst=='brush':
        x=noise(t,3800,8300)*exp(-t*16)*envelope(t,.009,.095)
    elif inst=='pipe':
        x=(osc(t,f)+.21*osc(t,f*2)+.053*osc(t,f*3.001)+.11*osc(t,.5*f))*envelope(t,.44,.46)
    else:
        choir=inst=='choir'
        short=inst=='spicc'
        lead=inst=='viol'
        n=3 if short else 5
        for voice in range(n):
            phase=rng.random()*tau
            pitch=f*(1+(voice-(n-1)*.5)*(.00275 if choir else .00184))
            flutter=(.00013 if short else .00019)*np.minimum(1,t*3)*sine(tau*t*rng.uniform(4.63,5.65)+phase)
            phase=tau*pitch*(t+flutter+.00051*exp(-t*27)+.0003*sine(phase+t*5))+phase
            for h in range(1,min(22,1+int(4600/f))):
                a=h*f
                if choir:
                    amp=(.35/h+.46*exp(-((a-578)/142)**2)+.22*exp(-((a-1036)/180)**2)+.055*exp(-((a-2610)/300)**2))/h**.53
                else:
                    amp=(.75+.4*exp(-((a-505)/210)**2)+.29*exp(-((a-2500)/760)**2))/h**(1.19 if lead or short else 1.58)
                x+=amp*sine(h*phase)/n
        x+=.011*noise(t,500,2700)
        x*=1+.12*osc(t,.74)
        x*=envelope(t,.024 if short else .16 if lead else .66 if choir else .47,.15 if short else .34 if lead else .8)
        if short:x*=exp(-t*6)
    return x.astype(np.float32)

# Bass, tenor, alto, fifth and upper colour. The leading C sharp resolves at the loop.
chords={
 'd':(38,45,53,57,62),'s':(38,45,52,57,62),'b':(34,41,50,53,57),
 'g':(31,43,50,58,65),'c':(36,43,52,55,62),'a':(33,45,52,57,61),
 'f':(29,41,48,57,64),'e':(39,46,51,55,62),'m':(33,45,52,57,60),
 'h':(35,43,50,55,62)}
# Grey Bell motive and answering descents, in beats.
lament=[
 [(0,62,2.7),(3,64,.9)],[(0,65,1.5),(1.5,69,2.5)],
 [(.5,67,1),(1.5,65,1),(2.5,62,1.5)],[(0,60,2.42),(3,57,.86)],
 [(0,58,3.45)],[(.5,62,1.35),(2,65,1),(3,64,1)],
 [(0,62,2),(2,60,1.94)],[(0,61,2.57)]]
answer=[
 [(0,69,3.9)],[(.1,70,1.25),(1.5,69,1.5),(3,65,1)],
 [(0,67,1.4),(1.5,62,2.5)],[(0,64,3.24)],
 [(0,65,1.54),(1.5,67,.5),(2,69,1.9)],[(.13,67,.87),(1,65,1.2),(2.5,62,1.5)],
 [(0,63,1.4),(1.5,62,2.4)],[(0,61,2),(2,57,1)]]
def stem(name,progression,beat):
    field=name=='Salt'
    title=name=='Title'
    watch=name=='Watch'
    pulse=name=='Pulse'
    body=np.zeros((round(S*len(progression)*4*beat),2),np.float32)
    for i,token in enumerate(progression):
        base=i*4*beat
        chord=chords[token]
        section=i//8
        def note(inst,k,pos,duration,vel,pan=0):
            put(body,sample(inst,k,round(duration,3)),base+pos*beat,vel,pan)
        if pulse or watch:
            pattern=[(0,36,.79),(1.5,43,.54),(2,31,.65),(3.5,46,.37)]
            if i%2:pattern=[(0,33,.91),(.75,43,.32),(2.5,38,.56),(3,45,.33)]
            if i%4==3:pattern.extend([(3.25,50,.23),(3.75,45,.4)])
            for j,k,vol in pattern:
                note('drum',k,j,1.33,vol*(1.18 if watch else 1),rng.uniform(-.24,.24))
            for n in range(8):
                if n%3==0 or i%4>1:note('brush',60,n/2+.01,.32,.047 if n%3==0 else .027,.54*(-1)**n)
            for j in [0,.5,1.5,2,2.5,3,3.5]:
                if not watch and j==2.5:continue
                k=chord[int(j*2)%2] if watch else [38,45][int(j*2)%2]
                note('spicc',k,j,.42,.85 if j%1==0 else .48,-.32)
                if watch:
                    note('spicc',k+12,j+.25,.28,.58 if j%1==0 else .35,.38)
                    if i%4==3:note('drum',47,j+.245,.85,.29,.18)
                if j in (0,1.5,3):note('spicc',k+12,j+.019,.38,.39,.22)
            if pulse:continue
        intensity=1 if title else [1,.8,1.04,.77,1.06,.86][section%6]
        note('pipe',chord[0],-.16,4*beat+.68,(.14 if field else .27)*intensity)
        for j,k in enumerate(chord[:4]):
            note('bow',k,-.25+.05*j,4*beat+.79,[.63,.47,.38,.29][j]*intensity*(.53 if field else .73 if watch else 1),[-.18,.29,-.6,.68][j])
        if title or watch or section in (1,4,5):
            for j in (2,3,4):
                note('choir',chord[j],-.28+.051*j,4*beat+.97,(.91 if watch else .5 if title else .23)*intensity,.62*(j-3))
        if i%8==0 or i%8==4 and (watch or title):
            note('bell',50 if i%8==0 else 45,.025,6.37,.24 if title else .18,-.29)
        if field:
            # High harp over the open fifth. Leave two sections open to the sound of rain.
            for j,k in ([(.76,3),(1.23,4),(2,2),(2.75,3)] if i%2==0 else [(1,3),(2,4)]):
                if section in (1,3) and i%2:continue
                note('gut',chord[k]+12,j,2.74,.208 if j<2 else .106,-.57)
            if i%4==3:note('dulcimer',chord[2]+12,3.25,2.54,.115,-.15)
        if not watch:
            pattern=[(0,1),(.5,2),(1,3),(2.5,4),(3,3)] if i%2==0 else [(0,2),(.5,3),(1.5,4),(3,2)]
            if section in (1,4):pattern=[(0,2),(1.5,4),(2,3),(2.5,2),(3.5,3)]
            if not title and section in (2,5):pattern=[(0,1),(2.5,3)]
            for j,k in pattern:
                note('gut',chord[k],j+rng.uniform(-.019,.019),2.74,(.4 if title else .32)*rng.uniform(.64,1),.52)
        if title or watch or section in (2,4):
            for j,k,d in (answer if section%2 or section==4 else lament)[i%8]:
                note('viol',k-12 if title and section==0 or section==2 else k,j,d*beat+.26,.39 if field else .52,-.26)
                if watch or title or section==4:
                    note('dulcimer',k+12,j+.018,2.55,.132 if title else .079,.29)
        elif i%2==0:
            note('dulcimer',chord[4]+12,2.5,3.04,.163,-.54)
            note('gut',chord[3]+12,3.5,2.05,.18,-.42)
        if watch and i%4 in (0,2):
            note('drum',30,0,1.75,.68)
            note('bow',chord[0]+12,0,1.43,1.05,.04)
        if not title and not watch and section in (2,3) and i%2:
            note('drum',31,0,1.28,.18)
    write(name,hall(body,1.32 if pulse else 2.73,.26 if pulse else .47),.136 if pulse else .17,True)

def mist():
    t=tvec(24)
    out=np.zeros((len(t),2))
    for i in range(2):
        drift=.69+.2*osc(t,3/24)+.11*osc(t,7/24)+.06*osc(t,13/24)
        out[:,i]=(noise(t,66,280)*.72+noise(t,203,900)*.3)*drift+noise(t,1670,7550)*.24
        for _ in range(540):
            a=tvec(.072)
            put(out[:,i],noise(a,1000,4920)*envelope(a,.001,.025)*exp(-a*94),rng.random()*24,rng.random()*.91)
    write('Rain',out,.095,True)

def music():
    root.mkdir(parents=True,exist_ok=True)
    stem('Title','dbgc'+'bgsa'+'dbgc'+'fbea',.75)
    stem('Salt','dbgc'+'bgsa'+'dbgc'+'fbea'+'dbgc'+'bgsa'+'fbgs'+'bgea'+'dbgc'+'fbea'+'dbgc'+'bgsa',.75)
    stem('Pulse','dddddddd',.75)
    stem('Watch','debg'+'egsa'+'dbgc'+'fbea'+'ddge'+'bgsa'+'dbgc'+'fbea',.5625)
    mist()


def foley():
    global rng
    rng=np.random.default_rng(15423)
    sample.cache_clear()
    def bake(name,length,parts,gain=.74,room=.12):
        t=tvec(length)
        y=np.zeros(len(t))
        for at,x,vel in parts:
            i=round(S*at)
            if i<len(t):y[i:i+len(x)]+=x[:len(t)-i]*vel
        if room:
            z=y.copy()
            for i in range(11):
                shift=round(S*(.022+.018*i+rng.random()*.011))
                if shift<len(z):y[shift:]+=z[:-shift]*room*.8**i*(-1)**i
        write(name,y,gain)
    def airy(length,low,high,apex=.35):
        t=tvec(length)
        u=t/length
        body=np.minimum(u/apex,(1-u)/(1-apex))
        env=.5-.5*np.cos(np.pi*body)
        return (noise(t,low,high)*.73+noise(t,max(55,low/4),high*.35)*.56+noise(t,high,high*1.9)*.124*env)*env
    def impact(f=77,length=.62):
        t=tvec(length)
        return (drum(t,f)+.36*noise(t,145,744)*exp(-34*t)+.36*noise(t,1740,5900)*exp(-215*t)+
            .37*osc(t,f*2.31)*exp(-33*t)) * envelope(t,.0009,.028)
    def shard(f,life=.168,material=1):
        t=tvec(min(life*6,1.98))
        ratios=[1,1.66,2.178,3.069,4.428,5.37] if material else [1,1.237,1.859,2.003,3.786,4.73]
        x=np.zeros(len(t))
        for i,a in enumerate(ratios):
            x+=osc(t,f*a)*exp(-(1+i*.62)*t/life)/(i+1)**.59
        return (x+.43*noise(t,1060,6200)*exp(-210*t))*envelope(t,.0015,.04)
    def debris(n,duration,lo,hi,volume):
        return [(rng.uniform(.018,duration),shard(rng.uniform(lo,hi),rng.uniform(.027,.109),0),rng.uniform(.17,1)*volume) for i in range(n)]
    def arc(f1,f2,d,shape=1.35):
        t=tvec(d)
        return sine(tau*t*(f1+(f2-f1)*(t/d)**shape/(shape+1)))*envelope(t,.02,.04)
    def spark(note,dur=1.2):
        t=tvec(dur)
        return toll(t,hz(note),dur*.26)
    def horn(f1,f2,d):
        t=tvec(d)
        x=np.zeros(len(t))
        for detune in (.991,1.005,1):
            p=tau*(f1*t+(f2-f1)*(t/d)**2*t/3)*detune+.095*osc(t,4.71)
            for n in range(1,9):
                x+=sine(p*n)*(.32/(n**1.13))*(.54+.46*(t/d)**(.18*n))
        return (x+noise(t,170,974)*.092)*envelope(t,.075,.1)
    for n,m in enumerate((1,.892)):
        b=str(n)
        bake('Swing'+b,.39,[(0,airy(.188/m,370*m,2130*m),1),(.029,airy(.13,1070,4280,.31),.45),(.02,arc(496*m,117*m,.13),.29),(.031,shard(1948*m,.047),.121)],.56,.065)
        bake('Cut'+b,.44,[(0,impact(102*m),1),(.009,airy(.112,325,2790,.21),.62),(.012,shard(1364*m,.061),.275),(.026,shard(731*m,.043),.17),(.033,impact(186*m),.38)]+debris(3,.096,1650,2480,.069),.74)
        bake('Weight'+b,.87,[(0,impact(64*m),1.64),(.007,shard(692*m,.137),.37),(.015,shard(1741*m,.066),.176),(.021,impact(104),.86),(.02,airy(.27,159,1240,.26),.63),(.074,airy(.27,47,337),.38)]+debris(5,.15,709,2011,.143),.85,.19)
        bake('Shatter'+b,1.06,[(0,impact(71*m),1.81),(.014,shard(871*m,.19),.48),(.078,impact(107*m),.94),(.037,airy(.48,1100,4986,.14),.51)]+debris(19,.35,771,2940,.218),.84,.231)
    bake('Arrow',.39,[(0,shard(1142,.067),.3),(0,arc(2380,755,.122),.31),(.012,airy(.15,490,4660),.71),(.046,airy(.163,320,1393),.55)],.73)
    bake('Charge',.78,[(0,drum(tvec(.61),64),.8),(0,airy(.58,193,822,.69),.29),(.014,horn(132,161,.51),.44),(.037,horn(197,242,.52),.29),(.31,shard(869,.138),.15)],.74)
    bake('Outer',1,[(0,airy(1,70,560,.83),.4),(0,horn(109,148,1),.55),(0,horn(165,218,1),.42),(.02,airy(.96,492,2632,.89),.142)]+[(at,shard(712+164*i,.12),.19) for i,at in enumerate([.01,.37,.64,.825])],.82)
    bake('Break',1.01,[(0,shard(543,.19),.73),(.013,impact(85),1.5),(.036,airy(.175,632,3308,.23),.44),(.049,airy(.37,107,1520,.25),.61)]+debris(11,.29,980,2132,.17),.84,.22)
    bake('Choose',1.96,[(0,impact(147),.29),(.022,airy(.57,936,4180,.33),.067),(.0,spark(62,1.7),.49),(.086,spark(69,1.6),.31),(.216,spark(77,1.62),.23)],.6,.24)
    bake('Fall',2.15,[(0,impact(57),1.24),(0,airy(.94,61,493,.19),.39),(.12,spark(50,1.93),.57),(.4,spark(45,1.61),.41)],.8,.28)
    for name,f,length in [('Far',146.832,4.7),('Near',109.997,5.42)]:
        t=tvec(length)
        bell=toll(t,f,1.53 if name=='Far' else 1.8)
        if name=='Far':
            bell=np.convolve(bell,np.hanning(43)/21,'same')
        bake(name,length,[(.0,bell,1),(.006,impact(f/2),.85 if name=='Near' else .28),(.216,bell,.243),(.334,bell,.163),(.571,bell,.075)],.76,.24)
    def fx(i,d,parts,v=.69):
        bake('Foley'+str(i),d,parts,v)
    fx(0,.38,[(0,airy(.19,410,2503),1),(.014,arc(465,191,.166),.26),(.046,shard(790,.042),.19)],.48)
    fx(1,.48,[(0,airy(.243,146,1580),.8),(.023,arc(302,76,.185),.41),(.039,shard(521,.061),.23)],.58)
    fx(2,.52,[(0,airy(.287,156,909,.28),.91),(.032,airy(.27,1030,3040,.26),.33),(.078,arc(226,95,.207),.24),(.152,shard(987,.086),.071)],.56)
    fx(3,.64,[(0,impact(66),1.28),(.009,airy(.26,142,759,.19),.53),(.051,shard(406,.092),.184),(.048,impact(89),.71)],.8)
    fx(4,.41,[(0,impact(105),1),(.01,airy(.122,373,1690,.21),.35),(.012,shard(763,.05),.146)],.66)
    fx(5,.66,[(0,shard(855,.032),.15),(.001,spark(69,.59),.32),(.041,spark(76,.61),.116),(0,impact(195),.2)],.42)
    fx(6,.68,[(0,airy(.49,166,910,.64),.38),(.009,shard(365,.135),.46),(0,horn(221,312,.45),.42),(.13,shard(543,.114),.24)],.7)
    fx(7,.56,[(0,impact(120),.97),(.006,shard(816,.081),.42),(.023,shard(1287,.096),.29)]+debris(4,.114,989,2291,.115))
    fx(8,.59,[(0,airy(.22,210,2030),.84),(.017,arc(247,123,.226),.32)]+[(i*.035,shard(837+i*66,.024),.31) for i in range(6)])
    fx(9,1.08,[(0,impact(49),1.82),(.024,impact(70),.94),(.0,airy(.45,125,1400,.1),.69),(.05,airy(.73,50,265,.19),.41),(.02,shard(295,.164),.39)]+debris(7,.26,623,1993,.112),.86)
    fx(10,.62,[(0,airy(.36,203,1731,.39),.82),(.015,arc(512,127,.24),.21),(.15,shard(931,.099),.15)],.6)
    fx(11,.75,[(0,impact(94),.91),(.021,airy(.47,146,1293,.21),.59)]+[(rng.uniform(.02,.29),noise(tvec(.013),1800,6220)*exp(-330*tvec(.013)),.28) for _ in range(19)])
    # Knight, minstrel, frost mage, assassin, hunter.
    fx(12,.65,[(0,airy(.29,180,932),.62),(.022,shard(585,.096),.29),(.089,airy(.26,535,2948),.51),(.11,shard(1166,.075),.118)])
    fx(13,1.15,[(i*.043,sample('gut',k,1.04),.52-i*.086) for i,k in enumerate((57,62,65,69))]+[(.02,airy(.37,537,2700),.038)],.63)
    fx(14,.88,[(0,impact(121),.96),(.014,shard(1422,.146),.42),(.013,airy(.32,1337,5770,.17),.47)]+debris(13,.211,1530,3110,.227),.63)
    fx(15,.51,[(0,airy(.17,830,3450),.83),(.04,shard(1210,.083),.4),(.08,impact(158),.57),(.09,airy(.21,484,2830,.29),.58)],.64)
    fx(16,.74,[(0,impact(79),1.25),(.021,shard(311,.066),.51),(.08,impact(133),.74),(.03,airy(.3,180,791,.19),.55)]+debris(5,.134,573,1530,.147),.77)

if __name__=='__main__':
    music()
    foley()
