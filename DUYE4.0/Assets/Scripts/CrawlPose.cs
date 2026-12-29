using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using Q = UnityEngine.Quaternion;
using V = UnityEngine.Vector3;

public partial class Ash
{
    partial class Rig
    {
        public void Crawl(Unit u,float seconds,float breath)
        {
            SelectDetail(u);
            lastPose=-1;
            visibleYaw=Atan2(u.d.x,u.d.z)*Rad2Deg;
            root.SetPositionAndRotation(Surface41(u.p),Q.AngleAxis(visibleYaw,Y));
            if(player!=null){player.Crawl(u,seconds,breath);return;}
            // Procedural fallback for installations without the three skinned rigs.
            V hip=Y*.38f-Z*.12f;
            Q lean=Q.AngleAxis(70-6*breath,X);
            hips.SetLocalPositionAndRotation(hip,lean);body.SetLocalPositionAndRotation(hip,lean);
            head.SetLocalPositionAndRotation(hip+lean*Y*.77f,Q.AngleAxis(36,X));
            sword.localPosition=-Y*4;
            for(int i=0;i<2;i++){
                float side=i*2-1,beat=side*u.run*Sin(u.pace);
                V shoulder=hip+lean*Y*.49f+X*(side*.27f);
                V palm=new V(side*.35f,.11f,.60f+beat*.21f);
                V elbow=Joint(shoulder,palm,X*side-Z,.35f);
                pauldron[i].SetLocalPositionAndRotation(shoulder,lean);
                Link(arm[i],shoulder,elbow,.341f);Link(sleeve[i],elbow,palm,.309f);
                hand[i].localPosition=palm;
                V thigh=hip+X*side*.13f,knee=new V(side*(.31f-.1f*beat),.15f,-.45f-.12f*beat);
                V boot=knee-Z*.43f;
                Link(leg[i],thigh,knee,.45f);Link(shin[i],knee,boot,.45f);
                foot[i].SetLocalPositionAndRotation(boot,Q.AngleAxis(155,X));
            }
        }
    }

    sealed partial class SwordActor
    {
        const int Prone=-2;
        readonly CrawlSkeleton _crawl;
        GameObject _stringObject;
        float _fallTime;

        // Use the existing skins and neutral joint orientations, captured before sampling
        // the first clip. Only the host advances the stride, from distance actually moved.
        sealed class CrawlSkeleton
        {
            readonly Transform _hip,_neck,_weapon;
            readonly Transform[] _arm,_elbow,_wrist,_thigh,_knee,_ankle,_toe;
            readonly Q[] _bindRotation;
            readonly V[] _bindPosition;
            readonly V _weaponScale;
            public CrawlSkeleton(Transform[] bones,Transform pelvis,int id)
            {
                bool hammer=id==2;
                Transform Bone(string name)=>bones.First(t=>t.name==name);
                Transform[] Pair(string name)=>new[]{Bone(name+"_L"),Bone(name+"_R")};
                _hip=pelvis;_neck=Bone(hammer?"neck_0":"neck1");
                _arm=Pair(hammer?"arm_upper":"bicep");_elbow=Pair(hammer?"arm_lower":"elbow");
                _wrist=Pair(hammer?"hand":"wrist");_thigh=Pair(hammer?"leg_upper":"thigh");
                _knee=Pair(hammer?"leg_lower":"knee");_ankle=Pair("ankle");_toe=Pair(hammer?"ball":"toeBase");
                _weapon=Bone(id==0?"sword_1":hammer?"weapon_0":"Bow1_0");
                _weaponScale=_weapon.localScale;
                _bindRotation=new Q[bones.Length];_bindPosition=new V[bones.Length];
                for(int i=1;i<bones.Length;i++){
                    _bindRotation[i]=bones[i].localRotation;_bindPosition[i]=bones[i].localPosition;
                }
            }

            public void UnhideWeapon()=>_weapon.localScale=_weaponScale;
            static void Aim(Transform bone,Transform child,V direction)
            {
                bone.rotation=Q.FromToRotation(child.position-bone.position,direction)*bone.rotation;
            }
            // Solve with the real upper/lower lengths so wrists do not slide through
            // the floor and shorter forearms never stretch on the reach.
            static void Plant(Transform upper,Transform lower,Transform end,V target,V pole)
            {
                V a=upper.position,d=target-a;
                float l=Dist(a,lower.position),r=Dist(lower.position,end.position);
                float reach=Clamp(d.magnitude,Abs(l-r)+.001f,l+r-.001f);
                float along=(reach*reach+l*l-r*r)/ (2*reach);
                V dir=d.normalized,normal=V.ProjectOnPlane(pole,dir).normalized;
                Aim(upper,lower,dir*along+normal*Sqrt(Max(0,l*l-along*along)));
                Aim(lower,end,a+dir*reach-lower.position);
            }

            public void Pose(Transform[] bones,float phase,float run,float t,float breath)
            {
                for(int i=1;i<bones.Length;i++)bones[i].SetLocalPositionAndRotation(_bindPosition[i],_bindRotation[i]);
                var frame=bones[0];V forward=frame.forward,right=frame.right;
                float lift=Sin(t*3.7f)*.016f,roll=Sin(phase)*run;
                _hip.position=frame.position+Y*(.405f+lift+.025f*run)-forward*.10f+right*(.043f*roll);
                _hip.rotation=frame.rotation*Q.Euler(71+2*Sin(phase*2)*run-6*breath,6*roll,5*roll)*_hip.localRotation;
                _neck.rotation=Q.AngleAxis(-33-8*run+lift*160-3*breath,right)*_neck.rotation;
                // The variants share weapon bones even when a costume combines meshes.
                _weapon.localPosition=V.zero;_weapon.localScale=_weaponScale*.001f;
                for(int i=0;i<2;i++){
                    float side=i*2-1,reach=side*roll;
                    V outwards=right*side;
                    float recover=Max(0,side*Cos(phase))*run;
                    V palm=frame.position+outwards*(.335f+.065f*recover)+forward*(.61f+.20f*reach)+
                        Y*(.12f+.092f*recover);
                    Plant(_arm[i],_elbow[i],_wrist[i],palm,outwards*.78f-forward-Y*.24f);
                    V thigh=_thigh[i].position;
                    float length=Dist(thigh,_knee[i].position);
                    float down=Clamp(thigh.y-frame.position.y-.145f,.04f,length*.82f);
                    float spread=Clamp(.235f-.17f*reach,.06f,Sqrt(length*length-down*down)*.97f);
                    float back=Sqrt(Max(.001f,length*length-down*down-spread*spread));
                    Aim(_thigh[i],_knee[i],outwards*spread-forward*back-Y*down);
                    Aim(_knee[i],_ankle[i],-forward-outwards*(.18f-.34f*reach)+Y*(.025f+.1f*recover));
                    Aim(_ankle[i],_toe[i],-forward-Y*.46f+outwards*.32f);
                }
            }
        }

        public void Crawl(Unit u,float seconds,float breath)
        {
            if(_state!=Prone){
                _fallTime=_state<0?seconds-.25f:seconds;
                _state=Prone;_fade=_strideWeight=0;
                if(cord)_stringObject.SetActive(false);
                for(int i=1;i<_bones.Length;i++){
                    _pos[i]=_bones[i].localPosition;_rot[i]=_bones[i].localRotation;
                }
            }
            _lastPosition=u.p;
            _crawl.Pose(_bones,u.pace,u.run,seconds,breath);
            float weight=SmoothStep(0,1,(seconds-_fallTime)/.23f);
            if(weight<1)for(int i=1;i<_bones.Length;i++){
                var b=_bones[i];
                b.SetLocalPositionAndRotation(V.Lerp(_pos[i],b.localPosition,weight),Q.Slerp(_rot[i],b.localRotation,weight));
            }
            guard=tip=root.position;
        }
    }
}
