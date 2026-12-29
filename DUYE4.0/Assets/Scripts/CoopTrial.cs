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
        foreach(var p in _party.Players)if(p.CanRescue){
            V at=p.P+Y*.11f;
            // Only a soft contact shadow. The floating seal is the one progress display.
            dark.Disc(at,1.28f,A(Ink(0x20142e),.86f),true);
            // Show only the nearby part of the crawl boundary, and only to the casualty.
            if(p.fighter==this){
                V offset=p.P-p.DownAt;
                float reach=_party.Rules.crawlRadius;
                float fade=InverseLerp(reach*.68f,reach*.97f,offset.magnitude);
                if(fade>0){
                    float angle=Atan2(offset.x,offset.z);
                    // Break the arc at the body so the boundary cannot obscure its hands.
                    float gap=Min(.4f,.98f/reach);
                    for(int side=-1;side<=1;side+=2)
                        glow.Halo(p.DownAt+Y*.09f,reach,.055f,A(gold,fade*.86f),angle+(side<0?-.77f:gap),.77f-gap,16);
                }
            }
        }
    }
    sealed partial class Party
    {
        internal enum Formation { Gates, Flanks, Ring, NorthSouth }
        internal sealed class RoundPlan
        {
            internal readonly string Title;
            internal readonly Formation Shape;
            internal readonly int Packs, Size, Mages, Elites, FireHit, Brands;
            internal RoundPlan(string title, Formation shape,int packs,int size,int mages,int elites,int fireHit,int brands)
            {
                Title=title;Shape=shape;Packs=packs;Size=size;Mages=mages;Elites=elites;FireHit=fireHit;Brands=brands;
            }
        }
        internal static readonly RoundPlan[] Rounds={
            new("破门", Formation.Gates,3,8,0,0,17,0),
            new("两翼", Formation.Flanks,4,7,2,0,18,0),
            new("重卫", Formation.NorthSouth,4,8,1,1,19,0),
            new("落火", Formation.Ring,4,9,3,0,20,1),
            new("夹击", Formation.Flanks,5,8,2,2,21,2),
            new("合围", Formation.Ring,5,9,3,2,22,3)
        };
        internal static int BossWave=>Rounds.Length+1;
        internal int KingHP=>enemies[4].Life(Count);
        internal static readonly int[] KingPhases={65,30};
        const int EarlyTicks=6*60, BackupTicks=10*60;
        internal const int WarningTicks=84;
        internal const float BrandRadius=2.55f;
        internal RoundPlan Plan=>Rounds[Wave-1];
        internal int Batch, BrandCount, BrandTicks, FightTicks;
        internal readonly V[] Brands=new V[3];
        internal int Remaining=>Left+(Wave==BossWave?0:(Plan.Packs-Batch)*Plan.Size);
        int lastSpawn, nextFire, firstTarget;

        void StartTrialWave()
        {
            Batch=BrandCount=BrandTicks=firstTarget=0;
            nextFire=Tick+6*60;
            ResetRescue();
            if(world._rescuePractice)return;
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
            var e=Foes[slot]=new Body{Active=true,Kind=kind,Group=Batch};
            for(int seat=0;seat<3;seat++)world._ailments[seat,slot]=new Ailments();
            e.unit=world.AddFoe(slot,kind,pos);
            e.unit.cool=cool/60f;e.unit.hp=e.unit.max=hp;e.unit.d=-pos.normalized;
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
                int hp=enemies[kind].Life(Count);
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
            if(world._rescuePractice)return;
            if(Wave==BossWave){
                var king=Foes[0];
                if(king.Active&&Batch<KingPhases.Length&&king.Hp*100<=king.MaxHp*KingPhases[Batch])SendPack();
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
                        p.fighter.Hurt(king?27:Plan.FireHit,at);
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

    }
}
