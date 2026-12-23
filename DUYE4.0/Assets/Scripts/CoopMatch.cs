using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // 试炼房的战斗规则独立于单机存档。每秒 60 步，仅房主调用 Step。
    sealed class Party
    {
        internal const int Waiting=0, Fight=1, Pick=2, Won=3, Lost=4;
        internal const int Fire=16, Skill=32, Roll=64, Ultra=128;
        internal const int MaxFoes=12;
        internal int Stage, Wave, Kills, Cycle, Tick;
        internal readonly Body[] Players = { new(), new(), new() };
        internal readonly Body[] Foes = new Body[MaxFoes];
        internal int Count { get {int n=0; foreach(var p in Players) if(p.Active)n++;return n;} }
        internal int Left { get {int n=0; foreach(var e in Foes) if(e.Active)n++;return n;} }
        internal Party(){for(int i=0;i<MaxFoes;i++) Foes[i]=new Body();}

        internal sealed class Body
        {
            internal bool Active;
            internal V P,D=Z,Target;
            internal int Kind, Hp, MaxHp, Action, Elapsed, Duration, HitAt, Cool, Special, Dodge, Dash,
                Energy, Damage, Choice, Power, Haste, Serial, Invincible, Charge;
            internal int Keys, Press, LastPacket;
            internal bool Manual, Running, Alternate;
            internal V Aim;
            internal float Phase => Duration>0 ? Clamp01((float)Elapsed/Duration):0;
            internal void Start(int action,int duration,int release)
            {
                Action=action; Elapsed=0; Duration=duration; HitAt=release;
                if(action==1) Alternate=!Alternate;
            }
            internal void UpdateTimers()
            {
                if(Cool>0)Cool--; if(Special>0)Special--; if(Dodge>0)Dodge--;
                if(Invincible>0)Invincible--; if(Dash>0)Dash--;
                if(Action>0 && ++Elapsed>=Duration) Action=0;
            }
            internal void Write(BinaryWriter w)
            {
                w.Write(Active); if(!Active)return;
                w.Write((byte)Kind); w.Write(P.x);w.Write(P.z);w.Write(D.x);w.Write(D.z);
                w.Write(Target.x);w.Write(Target.z);
                w.Write((ushort)Hp);w.Write((ushort)MaxHp);w.Write((byte)Action);
                w.Write((byte)Elapsed);w.Write((byte)Duration);w.Write((byte)HitAt);
                w.Write((ushort)Special);w.Write((byte)Dodge);w.Write((byte)Dash);w.Write((byte)Energy);
                w.Write(Damage);w.Write((byte)Choice);w.Write(Serial);w.Write(Running);w.Write(Alternate);
                w.Write((byte)Charge);w.Write((byte)Invincible);
            }
            static V Point(BinaryReader r)
            {
                float x=r.ReadSingle(),z=r.ReadSingle();
                if(!(Abs(x)<40 && Abs(z)<40))throw new InvalidDataException();
                return new V(x,0,z);
            }
            internal void Read(BinaryReader r,bool player)
            {
                Active=r.ReadBoolean(); if(!Active)return;
                Kind=r.ReadByte(); if(player?Kind>2:Kind<1||Kind>4)throw new InvalidDataException();
                P=Point(r);D=Point(r);Target=Point(r);
                Hp=r.ReadUInt16();MaxHp=r.ReadUInt16();Action=r.ReadByte();
                Elapsed=r.ReadByte();Duration=r.ReadByte();HitAt=r.ReadByte();
                Special=r.ReadUInt16();Dodge=r.ReadByte();Dash=r.ReadByte();Energy=r.ReadByte();
                Damage=r.ReadInt32();Choice=r.ReadByte();Serial=r.ReadInt32();Running=r.ReadBoolean();Alternate=r.ReadBoolean();
                Charge=r.ReadByte();Invincible=r.ReadByte();
                if(MaxHp<=0 || Hp>MaxHp || Choice>3 || Action>6 || (Action!=0 && Duration==0))
                    throw new InvalidDataException();
            }
        }

        internal void Write(BinaryWriter w)
        {
            w.Write((byte)Stage);w.Write((byte)Wave);w.Write(Kills);w.Write(Cycle);w.Write(Tick);
            foreach(var p in Players)p.Write(w);
            foreach(var e in Foes)e.Write(w);
        }
        internal void Read(BinaryReader r)
        {
            Stage=r.ReadByte();Wave=r.ReadByte();Kills=r.ReadInt32();Cycle=r.ReadInt32();Tick=r.ReadInt32();
            if(Stage>Lost || Wave>5)throw new InvalidDataException();
            foreach(var p in Players)p.Read(r,true);
            foreach(var e in Foes)e.Read(r,false);
        }

        internal void Occupy(int id,bool connected)
        {
            int role=id;
            if(connected)
                for(int j=0;j<3;j++)if(!Array.Exists(Players,p=>p.Active && p.Kind==j)){role=j;break;}
            Players[id]=Fresh(id,role,connected);
        }
        static Body Fresh(int seat,int role,bool active) => new Body{
            Active=active, Kind=role, Hp=250, MaxHp=250, Invincible=75,
            P=new V((seat-1)*2.6f,0,-2.4f), D=Z
        };

        internal void Begin()
        {
            Cycle++; Wave=0; Kills=0;
            for(int i=0;i<3;i++)Players[i]=Fresh(i,Players[i].Kind,Players[i].Active);
            NextWave();
        }
        void NextWave()
        {
            Stage=Fight; Wave++;
            foreach(var p in Players)
            {
                if(!p.Active)continue;
                p.Hp=Min(p.MaxHp,Max(p.Hp,40)+70);p.Invincible=65;
                p.Dodge=p.Dash=p.Action=p.Cool=p.Special=p.Keys=p.Press=p.Choice=p.Charge=0;
            }
            int count=Wave==5?1:4+2*Wave;
            for(int i=0;i<MaxFoes;i++)
            {
                Foes[i]=new Body();
                if(i>=count)continue;
                int kind=Wave==5?4:Wave>=3&&i%6==0?3:Wave>=2&&i%4==1?2:1;
                int hp=kind==4?3650:kind==3?380:kind==2?115:105;
                V pos=kind==4?Z*4.5f:Dir(i*2*PI/count+Wave*.3f)*6.7f;
                Foes[i]=new Body{Active=true,Kind=kind,Hp=hp,MaxHp=hp,P=pos,D=-pos.normalized,Cool=38+i*5};
            }
        }

        internal void Input(int index, int keys, bool manual, V aim, int selection, int wave, int cycle)
        {
            var p=Players[index]; if(!p.Active || wave!=Wave || cycle!=Cycle)return;
            if(selection>=1 && selection<=3)
            {
                if(Stage==Waiting)p.Kind=selection-1;
                if(Stage==Pick && p.Choice==0)
                {
                    p.Choice=selection;
                    if(selection==1)p.Power++;
                    if(selection==2){p.MaxHp+=55;p.Hp=Min(p.MaxHp,p.Hp+55);}
                    if(selection==3)p.Haste++;
                }
            }
            if(Stage!=Fight)return;
            p.Press|=keys & ~p.Keys; p.Keys=keys; p.LastPacket=Tick;
            p.Manual=manual;p.Aim=aim.normalized;
        }

        internal Body Near(V pos)
        {
            Body best=null;float dist=1000;
            foreach(var e in Foes)if(e.Active && (pos-e.P).sqrMagnitude<dist)
            {best=e;dist=(pos-e.P).sqrMagnitude;}
            return best;
        }
        internal static float Radius(int kind)=>kind==1?1.9f:kind==2?1.7f:kind==3?3.1f:4.1f;
        internal void Step()
        {
            Tick++;
            if(Stage==Pick)
            {
                if(!Array.Exists(Players,p=>p.Active && p.Choice==0)) NextWave();
                return;
            }
            if(Stage!=Fight)return;
            foreach(var p in Players)if(p.Active && p.Hp>0) Hero(p);
            foreach(var e in Foes)if(e.Active) EnemyStep(e);
            if(Left==0)Stage=Wave==5?Won:Pick;
            else if(!Array.Exists(Players,p=>p.Active&&p.Hp>0))Stage=Lost;
        }

        void Hero(Body p)
        {
            p.UpdateTimers();
            if(Tick-p.LastPacket>30)p.Keys=p.Press=p.Charge=0;
            int held=p.Keys, edge=p.Press;p.Press=0;
            V move=new V(((held&2)>0?1:0)-((held&1)>0?1:0),0,((held&4)>0?1:0)-((held&8)>0?1:0)).normalized;
            if((edge&Roll)!=0 && p.Dodge==0)
            {
                p.Dodge=63;p.Dash=10;p.Invincible=18;p.Action=p.Charge=0;
                p.Target=move.sqrMagnitude>.1f?move:p.D;
            }
            if(p.Dash>0){p.P=ClampArena(p.P+p.Target*.285f);p.Running=true;return;}
            var near=Near(p.P);
            V aim=p.Manual?p.Aim:near!=null?(near.P-p.P).normalized:p.D;
            if(p.Action==0)
            {
                if(move.sqrMagnitude>.1f)p.D=move;
                if(((edge|held)&Fire)!=0 || p.Charge>0 || (edge&(Skill|Ultra))!=0)
                    if(aim.sqrMagnitude>.1f)p.D=aim;
                if((edge&Ultra)!=0 && p.Energy>=100){p.Energy=0;p.Charge=0;p.Start(6,57,23);}
                else if((edge&Skill)!=0 && p.Special==0)
                {p.Charge=0;p.Special=360;p.Start(5,48,17);}
                else if(p.Cool==0)
                {
                    if(p.Kind==1 && (held&Fire)!=0)p.Charge=Min(27,p.Charge+1);
                    else if(p.Kind==1?(p.Charge>0 || (edge&Fire)!=0):p.Kind==0?(edge&Fire)!=0:((held|edge)&Fire)!=0)
                    {
                        int length=p.Kind==2?46:p.Kind==1?17:36;
                        p.Cool=Max(10,RoundToInt(length/(1+.14f*p.Haste)));
                        p.Start(1,p.Kind==0?16:p.Kind==2?25:10,p.Kind==1?2:p.Kind==0?8:12);
                    }
                }
            }
            if(p.Action!=0 && p.Elapsed==p.HitAt)Strike(p);
            float speed=p.Action!=0 && p.Kind!=1?0:p.Charge>0?3.5f:5.9f;
            p.Running=speed>0 && move.sqrMagnitude>.01f;
            p.P=ClampArena(p.P+move*(speed/60));
        }
        void Strike(Body p)
        {
            p.Serial++;
            bool ult=p.Action==6,skill=p.Action==5,bow=p.Kind==1;
            float radius=ult?6.4f:skill?(bow?12:4.7f):bow?5+9*p.Charge/27f:p.Kind==0?3.05f:3.8f;
            float dot=ult||skill&&!bow?-1.1f:skill?.88f:bow?.96f:p.Kind==0?.05f:-.18f;
            int baseHit=ult?270:skill?145:bow?45+3*p.Charge:p.Kind==0?69:98;
            int hit=RoundToInt(baseHit*(1+.22f*p.Power));
            p.Target=ClampArena(p.P+p.D*radius);
            Body first=null;
            foreach(var e in Foes)
            {
                if(!e.Active)continue;
                var v=e.P-p.P;
                if(v.magnitude>radius+.18f*e.Kind || (v.magnitude>.6f && V.Dot(v.normalized,p.D)<dot))continue;
                if(bow && !skill && !ult)
                {
                    if(first==null || v.sqrMagnitude<(first.P-p.P).sqrMagnitude)first=e;
                }
                else Damage(p,e,hit);
            }
            if(first!=null){p.Target=first.P;Damage(p,first,hit);}
            p.Charge=0;
            if(ult && p.Kind==2)foreach(var who in Players)
                if(who.Active && who.Hp>0 && (p.P-who.P).magnitude<=6.4f)who.Hp=Min(who.MaxHp,who.Hp+70);
        }
        void Damage(Body p,Body e,int damage)
        {
            damage=Min(damage,e.Hp);e.Hp-=damage;p.Damage+=damage;
            if(p.Action!=6)p.Energy=Min(100,p.Energy+(p.Action==5?12:9));
            if(e.Hp==0){e.Active=false;Kills++;}
        }
        void EnemyStep(Body e)
        {
            e.UpdateTimers();
            Body target=null;float distance=float.MaxValue;
            foreach(var p in Players)if(p.Active&&p.Hp>0 && (e.P-p.P).magnitude<distance)
            {distance=(e.P-p.P).magnitude;target=p;}
            if(target==null)return;
            bool mage=e.Kind==2, king=e.Kind==4;
            float r=Radius(e.Kind);
            if(e.Action==0)
            {
                if(distance>.01f)e.D=(target.P-e.P).normalized;
                e.Running=distance>(mage?7.5f:r*.74f);
                if(e.Running)e.P+=e.D*((king?3.25f:2.18f)/60);
                if(e.Cool==0 && distance<(mage?9:r))
                {
                    e.Target=mage?target.P:e.P;
                    e.Start(e.Kind>=3?5:1,king?80:65,king?44:mage?39:29);
                    e.Cool=king && e.Hp<e.MaxHp/2?84:king?117:103;
                    e.Running=false;
                }
                foreach(var b in Foes)if(b.Active && b!=e)
                {
                    V v=e.P-b.P;
                    if(v.sqrMagnitude<1.1f)e.P+=v.normalized*.021f;
                }
                e.P=ClampArena(e.P);
                return;
            }
            if(e.Elapsed!=e.HitAt)return;
            e.Serial++;
            foreach(var p in Players)
            {
                if(!p.Active||p.Hp<=0||p.Invincible>0||(e.Target-p.P).magnitude>r)continue;
                p.Hp=Max(0,p.Hp-(king?34:e.Kind==3?24:14));
                p.Invincible=28;
                p.P=ClampArena(p.P+(p.P-e.Target).normalized*.34f);
            }
        }
    }
}
