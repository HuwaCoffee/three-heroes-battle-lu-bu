using System;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Ash
{
    void DawnMarketWalk(){
        // Plans no longer prescribe a guaranteed shopping list. Check all 36
        // layouts, then really play the merchant interactions on varying roads.
        int kits=0,stalls=0,trades=0;
        for(int hero=0;hero<3;hero++)for(int style=0;style<4;style++){
            Menu();role=hero;StartRun(false,true);wh.port.held=Relic.None;
            wild.seed=4139+hero*23+style;
            for(int stage=0;stage<=2;stage++){
                var plan=DawnExample(style,stage);int price=DawnSticker(plan);
                if(stage==0&&price>DB.start||price<=0)throw new Exception("invalid plan price "+price);
                for(int k=0;k<16;k++)if(plan.socket[k]!=0&&!plan.lit[k])
                    throw new Exception("grey plan "+hero+"/"+style+"/"+stage+"/"+k);
                if(hero==0&&style==0){
                    DawnPage(-1);SatchelPage(4);_dawnStyleIndex=0;_dawnStage=stage;
                    WildShot(stage==0?"24-start":stage==1?"25-middle":"26-full");wildPage=0;
                }
                kits++;
            }
            foreach(int slot in DawnLocations){
                if(slot==32||slot==33||!Posted(slot))continue;
                if(slot>0){
                    wild.towers|=1u<<slot;wild.done|=1u<<slot;
                    DawnCredit(slot,Max(30,DawnBounty(slot)));
                }
                h.p=DawnSite(slot);
                int at=DawnNear();
                if(at!=slot)throw new Exception("bad merchant proximity "+slot+"/"+at);
                var goods=Wares(at,hero);stalls++;
                int row=0;
                foreach(var a in goods){
                    if(a.price>Gear.cash||Gear.Carries(a.code))continue;
                    row=a.hero>=0?a.slot:SuggestedLine(a);
                    int balance=Gear.cash,left=UnitsLeft(at,a);
                    int ticket=DawnRequest(DawnOp.Buy,a.code,at*4+row);
                    WildCommand(0,ticket,V.zero);
                    if(Gear.cash!=balance-a.price||!Gear.Carries(a.code)||UnitsLeft(at,a)!=left-1)
                        throw new Exception("purchase "+a.name);
                    WildCommand(0,ticket,V.zero);  // delivery retry, same buyer revision
                    if(UnitsLeft(at,a)==0)WildCommand(0,DawnRequest(DawnOp.Store,a.code,at*4+row),V.zero);
                    if(Gear.cash!=balance-a.price||UnitsLeft(at,a)!=left-1)throw new Exception("duplicate charge "+a.name);
                    if(a.id=="awl"&&Gear.open[0]<4){
                        int was=Gear.open[0];WildCommand(0,DawnRequest(DawnOp.Unlock,0,was),V.zero);
                        if(Gear.open[0]!=was+1||Chisels>0)throw new Exception("cannot use chisel");
                    }
                    trades++;
                }
                if(Gear.cash<0||Gear.paid+Gear.cash!=DB.start+Gear.earned)throw new Exception("lost currency");
            }
            WildAssert(true,"valid wish lists and varied road purchases "+DawnSets[hero,style]);
        }
        Debug.Log($"DAWN_PLANS_PASS {kits} layouts, {stalls} merchants, {trades} transactions");
    }
    void DawnLab(){
        UnityEngine.Random.InitState(6149);role=0;Menu();WildShot("00-title");
        DawnStudy();WildAssert(_dawnSchool&&wh.level==15&&Gear.Installed==13,"study gives a full, temporary kit");
        WildShot("01-study");DawnPage(0);WildShot("02-study-shop");wildPage=0;
        int pairs=0,fit=0,attachments=0,coreCount=0,styles=0;
        void Step(int count,int keys,V point,bool rising=true){
            for(int j=0;j<count;j++){
                ApplyCombat(new CombatInput{keys=keys,pressed=j==0&&rising?keys:0,point=point});
                Sim(1/120f);clock+=1/120f;
            }
        }
        void Clean(){
            fx.Clear();nums.Clear();jobs.Clear();
            foreach(var a in mob){a.hp=a.max;a.hurt=0;}
        }
        Step(29,0,h.p+Z);Clean();
        Step(4,CombatInput.LeftMouse,h.p+Z*9);
        for(int i=0;i<120&&shots.Count<3;i++)Step(1,0,h.p+Z*9);
        WildAssert(shots.Count==3,"three physical split arcs in preset");
        for(int i=0;i<100&&shots.Count==3&&Dist(shots[0].p,h.p)<5.25f;i++)Step(1,0,h.p+Z*9);
        WildShot("03-crimson");
        Step(15,0,h.p+Z*9);WildShot("04-crimson-hit");
        Step(15,0,h.p+Z*9);WildShot("05-crimson-pass");
        Step(26,0,h.p+Z*9);WildShot("06-crimson-back");
        Step(590,0,h.p+Z*9);
        WildAssert(!DawnBusy&&Gear.Installed==13&&mob[0].hp<500000,"return clears, center dummy hit");
        var originalKit=Gear;var untouched=(byte[])Gear.socket.Clone();
        int previous=SampleDamage;
        for(int stage=0;stage<=4;stage++){
            DawnCompareNext();
            WildAssert(_priorDamage==previous&&SampleDamage==0&&spirit==100&&h.hp==h.max,"comparison resets encounter "+stage);
            WildAssert(Gem(0,'n')==Min(2,stage)&&Art("q11")== (stage>=3)&&Art("q13")== (stage>=4)&&
                Art("e14")&&Art("r23")&&Art("d0")&&Gem(3,'l')==2&&Gem(3,'c')==1,"one active row changes "+stage);
            for(int x=0;x<16;x++)if(originalKit.socket[x]!=untouched[x])throw new Exception("comparison touched source kit");
            Step(29,0,h.p+Z);Clean();
            Step(4,CombatInput.LeftMouse,h.p+Z*9);
            for(int i=0;i<120&&shots.Count==0;i++)Step(1,0,h.p+Z*9);
            WildAssert(shots.Count==1+Min(2,stage),"comparison wave count "+stage);
            for(int i=0;i<100&&shots.Count>0&&Dist(shots[0].p,h.p)<5.25f;i++)Step(1,0,h.p+Z*9);
            WildShot("compare-"+stage);
            Step(520,0,h.p+Z*9);
            previous=SampleDamage;
            Debug.Log($"DAWN_COMPARE stage={stage} total={previous} hits={hits[0]}");
            if(previous<=0)throw new Exception("comparison missed target");
        }
        WildAssert(Gear==originalKit&&Gear.Installed==13,"last gem restores the live kit");
        for(int i=1;i<4;i++){
            DawnSelectAction();DawnCompareNext();
            WildAssert(_sampleRow==i&&_sampleKit!=null&&Gem(0,'n')==2&&Gear.socket[i*4]==0&&Gear.cores[i]==originalKit.cores[i],"any row supports preview "+i);
        }
        DawnPage(-1);
        WildAssert(_sampleKit==null&&Gear==originalKit&&Gear.Installed==13,"open backpack restores unmodified live kit");
        wildPage=0;
        // Check all known universal/core pairs and each exclusive, including dormant states.
        for(int hero=0;hero<3;hero++){
            for(int style=0;style<4;style++){
                DawnPreset(hero,style);styles++;
                for(int i=0;i<16;i++)if(Gear.socket[i]!=0&&!Gear.lit[i])
                    throw new Exception($"dark preset {hero}/{style}/{i} "+Token(Gear.socket[i]).name);
            }
            foreach(var a in DB.items){
                if(a.Archived||!a.Core||a.hero!=hero)continue;
                int row=a.slot,p=row*4;coreCount++;Gear.cores[row]=a.code;
                Array.Clear(Gear.socket,0,16);
                for(int i=0;i<4;i++)if(i!=row)Gear.cores[i]=DB.basic[role,i];
                foreach(var b in DB.items){
                    if(b.Archived||b.Core||b.Tool)continue;
                    Gear.socket[p]=b.code;Gear.socket[p+1]=0;
                    if(b.id=="q14")Gear.socket[p+1]=Token("n").code;
                    Gear.Rebuild();
                    if(b.Universal){
                        pairs++;
                        if(Gear.lit[p]!=(a.valid.Contains(b.id.Substring(0,1))))throw new Exception("wrong universal "+a.id+"/"+b.id);
                        if(Gear.lit[p])fit++;
                    }else{
                        if(Gear.lit[p]!=(a.id==b.parent))throw new Exception("wrong modifier "+a.id+"/"+b.id);
                        if(Gear.lit[p])attachments++;
                    }
                }
                Array.Clear(Gear.socket,0,16);
                int n=p;
                if(a.id=="q1")Gear.socket[n++]=Token("n").code;
                foreach(var extra in DB.items)if(extra.parent==a.id&&n<p+4)Gear.socket[n++]=extra.code;
                if(n<p+4&&a.valid.Contains("n"))Gear.socket[n++]=Token("n").code;
                _dawnCrowd=false;DawnStudyReset();_dawnSentry=false;Clean();
                V start=h.p,aim=h.p+Z*(row==1&&role==2?3.1f:2.3f);
                Unit front=mob[0];front.p=aim;
                mob[1].p=aim-X*1.13f;mob[2].p=aim+X*1.1f;
                if(a.id=="q4")swordStep=2;
                int key=row==0?CombatInput.LeftMouse:row==1?CombatInput.Skill:row==2?CombatInput.Ultra:CombatInput.Roll|4;
                int held=role==1&&row<=1||a.id=="hq2"?168:2;
                Step(held,key,aim);
                int normal=held<3?12:4;
                Step(normal,0,aim);
                if(a.id=="e2")WildAssert(DawnContact(front,front.p,false),"counter triggered inside early window");
                if(a.id=="d3")EnemyHit(0,20,front.p,front,false);
                if(a.id=="r3")WildAssert(_dawn.field>0&&DawnBlockBolt(start+Z*5.3f,start+Z*4.6f),"ward blocks incoming shot");
                if(a.id=="br1")WildAssert(high,"ice highground started");
                if(a.id=="br2")WildAssert(_dawn.focus>0,"eagle started");
                if(a.id=="e3")WildAssert(DawnBlockBolt(front.p,aim)&&_dawn.block==2,"rift blocks one bolt");
                Step(35,0,aim);
                if(a.id=="d2"||a.id=="e3"||a.id=="he2")Step(1,row==3?CombatInput.Roll:CombatInput.Skill,aim);
                if(a.id=="d2")WildAssert(Dist(h.p,start)<.2f&&_dawn.ward>0,"recast returns and shields");
                if(a.id=="bd1")WildAssert(_dawn.quick>0,"swift arrow ready");
                if(a.id=="bd2")WildAssert(_dawn.frost>0,"frost field active");
                if(a.id=="hd2")WildAssert(_dawn.ward>0,"shield granted");
                if(a.id=="e3"||a.id=="r2"||a.id=="r3"||a.id=="hr2"||a.id=="d2"||a.id=="bd2")WildShot("skill-"+a.id);
                Step(row==2?470:373,0,aim);
                int sum=0;
                for(int j=0;j<4;j++)sum+=(int)amount[j];
                Debug.Log($"DAWN_SKILL {a.id} {a.name} damage={sum} move={Dist(h.p,start)} hp={front.hp} act={h.act} use={string.Join("/",uses)} cd={cd[1]:f3}/{cd[3]:f3} flags={_dawn.dodged} spent={100-spirit}");
                if(a.valid.Contains("d")&&sum<=0)throw new Exception($"No hit from {a.id} {a.name}");
                if(row==3&&a.id!="d2"&&Dist(start,h.p)<1)throw new Exception($"No movement from {a.id}");
                if(row==2&&uses[2]<1)throw new Exception("No ultimate: "+a.id);
                Step(660,0,aim);
                if(DawnBusy)throw new Exception("lingering state locks gear after "+a.id);
            }
        }
        WildAssert(coreCount==31&&attachments==87&&pairs==558&&styles==12,"full roster coverage");
        Menu();WildAssert(!_dawnSchool&&Gear==null,"study cleared on return");
        StartRun(false,true);
        WildAssert(!_dawnSchool&&Gear.open[0]==1&&Gear.cash==100&&wh.level==1&&Gear.Installed==0,"no free gear leaked into voyage");
        DawnMarketWalk();Menu();
        Debug.Log($"DAWN_LAB_PASS {coreCount} cores, {attachments} exclusives, {pairs} pairs ({fit} active), {styles} presets");
    }
}
