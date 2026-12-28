using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Ash {
    void PeninsulaAudit41(){
        _classicView41=true;_viewScale=1;_viewPitch=48;role=2;UnityEngine.Random.InitState(81741);StartRun(false,true);MeasureChoose();
        void At(float x,float z,string name){
            h.p=WildBound(new V(x,0,z));h.d=Z;wild.sweep=0;h.iframe=60;
            ApplyCombat(default);
            for(int j=0;j<82;j++){Sim(1/120f);clock+=1/120f;fx.Clear();nums.Clear();}
            h.d=Z;noticeT=0;WildShot(name);
            if(name=="05-wood"||name=="10-bridge"||name=="06-store"||name=="01-harbor"||name=="11-forge"){
                clean=true;WildShot(name+"-clean");clean=false;
            }
            Debug.Log($"PASS41 PHOTO {name} {h.p} floor={Floor41(h.p)}");
        }
        At(0,-211,"01-harbor");At(0,-195,"02-market");At(0,-181,"03-camp");
        At(-49,-90,"04-pass");At(-93,-87,"05-wood");At(-87,-75,"06-store");At(-107,-71,"07-slope");
        At(-87,-60,"08-yard");At(-84,-21,"09-ridge");At(-85,3,"10-bridge");
        At(-85,13,"11-forge");At(-77,21,"12-deck");At(-109,9,"13-west");
        At(-92,-84,"14-gates");At(-85,7,"15-arch");
        At(-87,-90,"16-main");At(-86,6,"17-south");
        At(0,-105,"18-lookout");At(-92,-151,"19-chapel");At(-150,-23,"20-westtower");
        At(-23,10,"21-arcade");At(-90,-86,"22-fork");
        _classicView41=false;At(-85,3,"23-lens");_classicView41=true;
        At(-82,0,"24-pines");At(-85,5,"25-threshold");
        clean=true;
        At(-88,-81,"chamber-wood");
        At(-85,16,"chamber-gate");
        for(int id=0;id<Isles.Length;id++){
            V stop=Isles[id].p-Z*2.55f;
            if(id==0)stop=Isles[id].p;
            if(id==13)stop=Isles[id].p-Z*3.06f;
            if(id==2)stop-=X*3;
            if(id==19)stop+=X*4;
            At(stop.x,stop.z,"landmark-"+id.ToString("00"));
            WildAssert(Dist(WildBound(Isles[id].p),Isles[id].p)<.48f,"open center "+id);
        }
        foreach(bool ortho in new[]{true,false})foreach(int pitch in new[]{42,48,56}){
            _classicView41=ortho;_viewPitch=pitch;
            foreach(V at in new[]{new V(0,0,-181),new V(-107,0,-79),new V(-77,0,21)}){
                h.p=at;focus=Surface41(at)+Z*.8f;WildView(.25f);
                float worst=0;
                foreach(V d in new[]{Z,-Z,X,-X,V.zero}){
                    var p=at+d*1.25f;
                    V foot=cam.WorldToScreenPoint(Surface41(p));
                    worst=Mathf.Max(worst,Dist(GroundPointer42(foot),p));
                }
                WildAssert(worst<.012f,$"aim {ortho} pitch {pitch} at {at} error {worst:F5}");
            }
        }
        _classicView41=true;_viewPitch=48;
        wild.phase=5;wild.radius=800;h.p=WildFinal;focus=h.p;
        WildShot("final-chamber");
        wild.phase=0;WildNight(true);
        if(boss!=null){
            h.iframe=60; h.p=WildFinal-Z*5.4f;
            focus=Surface41(h.p);boss.p=WildFinal+Z*1.7f;
            for(int j=0;j<98;j++){Sim(1/120f);clock+=1/120f;}
            WildShot("final-king");
            zoom=.80f;WildShot("final-zoom");zoom=1;
            for(int j=0;j<480;j++){
                Sim(1/120f);clock+=1/120f;
                if(j%60==20)WildShot("throne-"+j);
            }
        }
        clean=false;
        for(int j=0;j<3;j++){
            V a=Isles[13].p+X*(j-1)*1.6f;
            WildAssert(!PathBlocked41(a-Z*18,a-Z*2),"triple bridge "+j);
            V b=Isles[29].p+X*(2+(j-1)*1.6f);
            WildAssert(!PathBlocked41(b-Z*21,b-Z*2),"triple sawmill "+j);
        }
        WildAssert(!PathBlocked41(new V(-109,0,1),new V(-109,0,15)),"west bridge passable");
        WildAssert(!PathBlocked41(new V(-77,0,15),new V(-77,0,22)),"terrace passable");
        WildAssert(Floor41(new V(-107,0,-71))>2.8f,"west trail elevated");
        WildAssert(Floor41(new V(-77,0,21))>2.45f,"east terrace elevated");
        WildAssert(PathBlocked41(new V(-92,0,2),new V(-92,0,16)),"gorge stops movement");
        WildAssert(!PathBlocked41(new V(-85,0,1),new V(-85,0,19)),"main bridge passable");
        WildAssert(!PathBlocked41(new V(-87,0,-90),new V(-87,0,-63)),"warehouse aisle passable");
    }
}
