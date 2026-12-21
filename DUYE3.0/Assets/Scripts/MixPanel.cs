using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    bool _mixTab;
    static readonly Rect MixTab=new Rect(780,121,250,43),MasterButton=new Rect(714,198,236,40);
    static Rect MixStep(int row,int step)=>new Rect(503+step*40,269+row*70,36,37);
    static Rect ShakeButton(int n)=>new Rect(504+n*151,416,142,41);
    void MixPanel(){
        Txt(320,196,360,43,"F1    全部声音",20,Gold);
        Button(MasterButton,muted?"静音中    /    点击恢复":"已开启    /    点击静音",false);
        for(int i=0;i<2;i++){
            int value=i==0?_music:_effects;
            Txt(320,269+i*70,179,37,(i==0?"音乐   ":"音效   ")+value*10+"%",18,Ivory);
            for(int j=0;j<=10;j++){
                var r=MixStep(i,j);
                Color c=r.Contains(MousePoint())?Ivory:i==0?Gold:Mint;
                Panel(r,c);
                if(j>0&&j<=value)Fill(r.x+3,r.y+3,r.width-6,r.height-6,A(c,muted?.25f:.9f));
                if(j==0)Txt(r.x,r.y,r.width,r.height,"0",17,c,true);
            }
        }
        Txt(320,416,165,41,"震屏强度",18,Ivory);
        for(int i=0;i<3;i++)Button(ShakeButton(i),i==0?"关闭":i==1?"轻微":"标准",_motion==i);
        Center(640,505,"音效包含风雨、攻击和敌方预警    ·    关闭声音仍保留地面预警",16,Steel);
    }
    bool MixClick(V m){
        if(MixTab.Contains(m)){_mixTab=true;helpTab=false;return true;}
        if(!_mixTab)return false;
        if(MasterButton.Contains(m)){ToggleMute();return true;}
        for(int i=0;i<2;i++)for(int j=0;j<=10;j++)if(MixStep(i,j).Contains(m)){
            if(i==0)_music=j;else _effects=j;
            ApplyMix();Save();return true;
        }
        for(int i=0;i<3;i++)if(ShakeButton(i).Contains(m)){_motion=i;Save();return true;}
        return false;
    }
}
