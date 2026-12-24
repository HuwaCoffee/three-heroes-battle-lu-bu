using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // Gameplay distances remain in metres. Only the perimeter and its scenery expand.
    const float TeamScale = 1.32f;
    void DrawTrialWarnings()
    {
        for(int i=0;i<_party.BrandCount;i++){
            var at=_party.Brands[i]+Y*.09f;
            float t=1-_party.BrandTicks/(float)Party.WarningTicks;
            Warn(at,Party.BrandRadius,t);
            glow.Halo(at,Party.BrandRadius+.12f,.055f,A(gold,.9f));
            for(int arm=0;arm<4;arm++){
                V d=Dir(arm*PI*.5f+clock*.55f);
                glow.Beam(at+d*.34f,at+d*(Party.BrandRadius-.27f),.075f,A(fire,.78f));
            }
        }
        foreach(var p in _party.Players)if(p.Active&&p.Hp==0&&!p.Rescued){
            V at=p.P+Y*.11f;
            dark.Disc(at,Party.RescueRadius,A(Ink(0x07453c),.76f),true);
            glow.Halo(at,Party.RescueRadius,.07f,A(jade,.84f));
            glow.Halo(at,Party.RescueRadius-.21f,.14f,jade,0,PI*2*p.Rescue/Party.RescueTicks);
            glow.Beam(at-X*.57f,at+X*.57f,.19f,jade);
            glow.Beam(at-Z*.75f,at+Z*.75f,.21f,jade);
        }
    }
    void RescueHints()
    {
        for(int id=0;id<3;id++){
            var p=_party.Players[id];
            if(!p.Active||p.Hp>0||p.Rescued)continue;
            Vector2 at=Project(p.P);
            float y=at.y-67;
            bool near=Party.InRescueRange(_party.Players[MySeat],p);
            string hint=p.Rescue>0?$"救援 {p.Rescue*100/Party.RescueTicks}%":near?$"按住 F {Party.RescueSeconds} 秒":"倒地";
            Box(at.x-80,y,160,34,A(shadow,.9f));
            T($"P{id+1}  {hint}",at.x-80,y,160,34,16,jade);
        }
    }

    sealed partial class Party
    {
        internal enum Formation { Gates, Flanks, Ring, NorthSouth }
        internal sealed class RoundPlan
        {
            internal readonly string Title;
            internal readonly Formation Shape;
            internal readonly int Packs, Size, Mages, Elites, SoldierHP, MageHP, EliteHP, Strike, Brands;
            internal RoundPlan(string title, Formation shape, int packs, int size, int mages, int elites,
                int soldierHP, int mageHP, int eliteHP, int strike, int brands)
            {
                Title=title; Shape=shape; Packs=packs; Size=size; Mages=mages; Elites=elites;
                SoldierHP=soldierHP; MageHP=mageHP; EliteHP=eliteHP; Strike=strike; Brands=brands;
            }
        }

        // Per pack: size includes mages and elites. Brands lock different players' positions.
        internal static readonly RoundPlan[] Rounds={
            new("破门", Formation.Gates,      3,8,0,0,  145,  0,   0, 11,0),
            new("两翼", Formation.Flanks,     4,7,2,0,  165,185,   0, 12,0),
            new("重卫", Formation.NorthSouth, 4,8,1,1,  180,205, 760, 13,0),
            new("落火", Formation.Ring,       4,9,3,0,  195,220,   0, 14,1),
            new("夹击", Formation.Flanks,     5,8,2,2,  210,240, 900, 15,2),
            new("合围", Formation.Ring,       5,9,3,2,  230,260,1050, 16,3)
        };
        internal static int BossWave=>Rounds.Length+1;
        internal const int KingHP=19500, KingHit=36;
        internal static readonly int[] KingPhases={65,30};
        const int EarlyTicks=6*60, BackupTicks=10*60;
        internal const int RescueSeconds=4, RescueTicks=RescueSeconds*60, WarningTicks=84;
        // Host-only, indexed by helper and downed player. Only the leading progress is sent.
        readonly int[,] _rescueHeld=new int[3,3];
        internal const float RescueRadius=2.6f, BrandRadius=2.55f;
        internal RoundPlan Plan=>Rounds[Wave-1];
        internal int Batch, BrandCount, BrandTicks, FightTicks;
        internal readonly V[] Brands=new V[3];
        internal int Remaining=>Left+(Wave==BossWave?0:(Plan.Packs-Batch)*Plan.Size);
        int lastSpawn, nextFire, firstTarget;

        void StartTrialWave()
        {
            Batch=BrandCount=BrandTicks=firstTarget=0;
            nextFire=Tick+6*60;
            System.Array.Clear(_rescueHeld,0,_rescueHeld.Length);
            foreach(var p in Players){p.Rescue=0;p.Rescued=false;}
            if(Wave==BossWave){
                // Never drop the king directly onto the party after the last draft.
                V site=Z*6;
                foreach(var option in new[]{-Z*6,X*9,-X*9})
                    if(NearestHero(option)>NearestHero(site))site=option;
                SpawnGuard(0,4,KingHP,site,72);
            }else SendPack();
        }

        float NearestHero(V pos)
        {
            float nearest=float.MaxValue;
            foreach(var p in Players)if(p.Active&&p.Hp>0)nearest=Min(nearest,Dist(pos,p.P));
            return nearest;
        }

        // Search around the intended gate for a clear spot. The fallback is bounded even
        // when all three players camp an entrance or knock a guard back into it.
        V Gate(float angle)
        {
            float best=-1;V point=V.zero;
            for(int k=0;k<48;k++){
                float a=angle+(k%2==0?1:-1)*((k+1)/2)*(2*PI/48);
                V pos=world.ClampArena(new V(14.5f*Sin(a),0,9.35f*Cos(a)));
                float gap=NearestHero(pos)/4.5f;
                foreach(var other in Foes)if(other.Active)gap=Min(gap,Dist(pos,other.P)/1.65f);
                if(gap>=1)return pos;
                if(gap>best){best=gap;point=pos;}
            }
            return point;
        }

        void SpawnGuard(int slot,int kind,int hp,V pos,int cool)
        {
            // A slot can be reused before the next network frame. Batch identifies its occupant.
            var e=Foes[slot]=new Body{Active=true,Kind=kind,Cool=cool,Group=Batch};
            for(int seat=0;seat<3;seat++)world._ailments[seat,slot]=new Ailments();
            e.unit=world.AddFoe(slot,kind,pos);
            e.unit.hp=e.unit.max=hp;e.unit.d=-pos.normalized;
            world.Ring(pos,kind>=3?1.45f:.88f,kind==2?violet:gold,.54f);
        }

        void SendPack()
        {
            bool king=Wave==BossWave;
            int count=king?5:Plan.Size, mages=king?2:Plan.Mages, elites=king?0:Plan.Elites;
            Formation shape=king?Formation.Ring:Plan.Shape;
            Batch++;lastSpawn=Tick;
            int slot=0;
            for(int i=0;i<count;i++){
                while(Foes[slot].Active)slot++;
                int kind=i<elites?3:i<elites+mages?2:1;
                int hp=king?(kind==2?250:220):kind==3?Plan.EliteHP:kind==2?Plan.MageHP:Plan.SoldierHP;
                float a;
                if(shape==Formation.Ring)a=2*PI*i/count+Batch*.71f;
                else if(shape==Formation.Gates)a=(Batch-2)*PI*.5f+(i-(count-1)*.5f)*.21f;
                else {
                    // Alternate sides so opposing formations each get a front line.
                    float flank=shape==Formation.Flanks?PI*.5f:0;
                    a=flank+((i+Batch)%2)*PI+(i/2-(count/2-1)*.5f)*.32f;
                }
                SpawnGuard(slot++,kind,hp,Gate(a),52+i*5);
            }
        }

        void Reinforcements()
        {
            if(Wave==BossWave){
                var king=Foes[0];
                if(king.Active&&Batch<KingPhases.Length&&king.Hp*100<=KingHP*KingPhases[Batch])SendPack();
                return;
            }
            if(Batch==Plan.Packs)return;
            int left=Left,age=Tick-lastSpawn;
            if(left==0 || (left+Plan.Size<=MaxFoes && (age>=BackupTicks || left<=2&&age>=EarlyTicks)))
                SendPack();
        }

        // Announce fixed impact circles to everyone. A leap or high ground won't move the circles.
        void FireStep()
        {
            bool king=Wave==BossWave;
            int count=king?3:Plan.Brands;
            if(count==0)return;
            if(BrandTicks>0){
                if(--BrandTicks>0)return;
                for(int i=0;i<BrandCount;i++){
                    V at=Brands[i];
                    world.Ring(at,BrandRadius,fire,.34f);
                    world.Impact(at,fire,.14f);
                    foreach(var p in Players)if(p.Active&&p.Hp>0&&Dist(p.P,at)<=BrandRadius)
                        p.fighter.Hurt(king?27:Plan.Strike+6,at);
                }
                BrandCount=0;
            }else if(Tick>=nextFire){
                for(int n=0;n<3&&BrandCount<count;n++){
                    var p=Players[(firstTarget+n)%3];
                    if(p.Active&&p.Hp>0)Brands[BrandCount++]=p.P;
                }
                firstTarget=(firstTarget+1)%3;
                BrandTicks=WarningTicks;
                nextFire=Tick+60*(king?(Batch==2?5:7):10);
            }
        }

        internal static bool InRescueRange(Body ally,Body fallen)=>
            ally.Active&&ally.Hp>0&&Dist(ally.P,fallen.P)<=RescueRadius;

        void RescueStep()
        {
            for(int target=0;target<Players.Length;target++){
                var p=Players[target];
                if(!p.Active||p.Hp>0)continue;
                var c=p.fighter;
                if(!p.Down){
                    p.Down=true;p.Input=default;c.StopBlade();c.h.act=0;c.h.dash=0;
                }
                if(p.Rescued)continue;
                p.Rescue=0;
                for(int helper=0;helper<Players.Length;helper++){
                    var ally=Players[helper];
                    bool helping=(ally.Input.keys&CombatInput.Interact)!=0&&InRescueRange(ally,p);
                    int held=helping?_rescueHeld[helper,target]+1:0;
                    _rescueHeld[helper,target]=held;
                    p.Rescue=Max(p.Rescue,held);
                }
                if(p.Rescue<RescueTicks)continue;
                p.Rescue=0;p.Rescued=true;p.Down=false;
                c.h.hp=Ceil(c.h.max*.4f);c.h.iframe=1.5f;c.h.v=V.zero;
                world.Ring(p.P,RescueRadius,jade,.55f);
            }
        }

        int StrikeDamage(int kind)
        {
            if(kind==4)return KingHit;
            int hit=Wave==BossWave?16:Plan.Strike;
            return hit+(kind==3?11:kind==2?2:0);
        }
    }
}
