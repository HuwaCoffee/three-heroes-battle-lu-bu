using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;
using V=UnityEngine.Vector3;

public partial class Ash {
    // Group nearby physical drops in map space. Clicking always points to a
    // particular real drop; it never transfers items from a distance.
    readonly XY[] _dawnAt=new XY[DawnGroundMax];
    readonly int[] _dawnCount=new int[DawnGroundMax],_dawnBin=new int[DawnGroundMax];
    readonly DawnStone[] _dawnFirst=new DawnStone[DawnGroundMax];
    int _dawnGroups;
    XY DawnStackPoint(V point){
        var p=WLand(point);
        p.x+=p.x>_wOrigin.x+_wScale*271?-37:37;
        p.y=Clamp(p.y-1,_wOrigin.y-240*_wScale+21,_wOrigin.y+240*_wScale-21);
        return p;
    }
    int DawnStackAt(XY cursor){
        _dawnGroups=0;
        int hover=-1;
        for(int j=0;j<wild.stones.Count;j++){
            var s=wild.stones[j];_dawnBin[j]=-1;
            if(s.at.z>290||wild.elapsed<s.born+DawnArc)continue;
            var pt=DawnStackPoint(s.at);
            int i=0;
            while(i<_dawnGroups&&(_dawnAt[i]-pt).sqrMagnitude>=31*31)i++;
            if(i==_dawnGroups){
                _dawnAt[i]=pt;_dawnCount[i]=0;_dawnFirst[i]=s;
                if((cursor-pt).sqrMagnitude<=16*16)hover=i;
                _dawnGroups++;
            }
            _dawnBin[j]=i;_dawnCount[i]++;
        }
        return hover;
    }
    void DawnMapItems(int hover){
        for(int i=0;i<_dawnGroups;i++){
            var point=_dawnAt[i];
            var hue=i==hover?wWhite:DawnActive;
            var basePoint=WLand(_dawnFirst[i].at);
            WBegin();WEdge(XY.Lerp(basePoint,point,.33f),point,1.4f,A(hue,.72f));
            WSeal(point,14,DawnPanelDeep,true);
            WArc(point,14,1.5f,hue,0,2*PI,6);GL.End();
            if(_dawnCount[i]==1)DawnIcon(Token(_dawnFirst[i].item).icon,point.x-12,point.y-12,24);
            else WOneLine(_dawnCount[i].ToString(),point.x-15,point.y-14,30,28,17,hue,0,true);
        }
        if(hover<0)return;
        int count=_dawnCount[hover],limit=Min(count,6);
        var center=_dawnAt[hover];float wide=357,ht=limit*42+96;
        float x=Clamp(center.x-145,_wOrigin.x-300*_wScale+7,_wOrigin.x+300*_wScale-wide-7);
        float y=center.y-ht-23;
        if(y<_wOrigin.y-240*_wScale+6)y=center.y+24;
        WPaper(x,y,wide,ht,DawnActive);
        WOneLine("地上物品    "+count+" 件",x+17,y+9,220,38,21,creamDawn,1,true);
        WOneLine(CeilToInt(Dist(h.p,_dawnFirst[hover].at))+" 米",x+218,y+9,118,38,18,wSilver,2);
        int line=0;
        for(int j=0;j<wild.stones.Count&&line<limit;j++){
            if(_dawnBin[j]!=hover)continue;
            var s=wild.stones[j];var a=Token(s.item);
            float top=y+49+line++*42;
            DawnIcon(a.icon,x+14,top,36);
            WOneLine(a.name,x+58,top,155,36,18,DawnTint(a),1,true);
            string hero=a.hero<0?"通用":Titles[a.hero];
            WOneLine((_inRoom?"P"+(s.owner+1)+"   ·   ":"")+hero,x+198,top,141,36,16,wSilver,2);
        }
        WOneLine((count>6?"另有 "+(count-6)+" 件    ·    ":"")+"点击标记    靠近后按 F 拾取",x+10,y+ht-44,wide-20,35,16,wWarm);
    }
    void DawnNearbyTag(){
        if(!_inRoom||wild.phase==5||h.hp<=0)return;
        for(int i=wild.stones.Count-1;i>=0;i--){
            var s=wild.stones[i];
            if(wild.elapsed-s.born>7)break;
            if(s.owner==WSelf||wild.elapsed<s.born+DawnArc||Dist(h.p,s.at)<6.6f)continue;
            WTag(s.at,"P"+(s.owner+1)+" · "+Token(s.item).name,DawnActive);
            return;
        }
    }
}
