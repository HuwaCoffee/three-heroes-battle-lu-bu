using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // Optional home screen setting. These anchors sit on the southern approach roads.
    readonly V[] beaches={new V(-9700,12900),new V(-7629,11308),new V(-2926,13582),new V(2973,15094),new V(9700,9500)};
    static readonly string[] beachNames={"白盐南岸","芦苇滩","南堤","炉湾","东汊"};
    const float shoreScale=.041f, reachFromAnchor=1320;
    static readonly V shoreOrigin=new V(640,-80);
    static readonly Rect beachButton=new Rect(73,485,414,42);
    static readonly Rect backButton=new Rect(1038,640,155,43);
    readonly byte[] beachCells=new byte[Side*Side];
    Texture2D shoreMap;
    bool choosing,invalidBeach;
    int beach;
    V chosen;
    static V ShorePoint(V p)=>shoreOrigin+p*shoreScale;
    static V ShoreWorld(V p)=>(p-shoreOrigin)/shoreScale;
    void SelectShore(int index){
        beach=(index+beaches.Length)%beaches.Length;chosen=beaches[beach];invalidBeach=false;
    }
    bool SafeCell(int i){
        if(!walk[i])return false;
        for(int dy=-2;dy<=2;dy++)
        for(int dx=-2;dx<=2;dx++)if(!walk[i+Side*dy+dx])return false;
        V p=Cell(i);
        if(BesideSpan(p)||p.sqrMagnitude>16600*16600)return false;
        foreach(var m in province.points){
            if(m.id=="P")continue;
            float buffer=m.id[0] switch {'L'=>2480,'S'=>1680,'F'=>1460,'N'=>1980,_=>710};
            if((m.Pos-p).sqrMagnitude<buffer*buffer)return false;
        }
        return true;
    }
    void PrepareShore(){
        beaches[0]=points["P"].Pos;
        var pixels=atlasMap.GetPixels32();
        var queue=new System.Collections.Generic.Queue<int>();
        for(int k=0;k<beaches.Length;k++){
            V home=beaches[k];
            int root=Id(home);
            if(!SafeCell(root))throw new System.InvalidOperationException("Blocked landing "+beachNames[k]);
            // Flood only safe cells connected to the approach. Picker and preview share this mask.
            beachCells[root]=(byte)(k+1);queue.Enqueue(root);
            while(queue.Count>0){
                int current=queue.Dequeue();
                foreach(int step in cardinal){
                    int n=current+step;
                    if(beachCells[n]!=0||(Cell(n)-home).sqrMagnitude>reachFromAnchor*reachFromAnchor||!SafeCell(n))continue;
                    beachCells[n]=(byte)(k+1);queue.Enqueue(n);
                }
            }
        }
        for(int i=Side+1;i<beachCells.Length-Side-1;i++){
            int pix=(Side-1-i/Side)*Side+i%Side;
            if(beachCells[i]==0){
                Color c=pixels[pix];c*=.67f;c.a=1;pixels[pix]=c;continue;
            }
            bool edge=false;
            foreach(int n in cardinal)if(beachCells[i+n]!=beachCells[i])edge=true;
            pixels[pix]=edge?Hex(0xa1e4ce):Hex(0x428e7d);
        }
        shoreMap=new Texture2D(Side,Side,TextureFormat.RGBA32,false);
        shoreMap.SetPixels32(pixels);shoreMap.Apply(false,true);
        SelectShore(0);
    }
    bool PickBeach(V click){
        if(backButton.Contains(click)){choosing=invalidBeach=false;return true;}
        V p=ShoreWorld(click);
        int i=Id(p);
        if(beachCells[i]==0){invalidBeach=true;return false;}
        beach=beachCells[i]-1;
        chosen=(p-beaches[beach]).sqrMagnitude<110*110?beaches[beach]:Cell(i);
        choosing=invalidBeach=false;
        return true;
    }
    void BeachMap(){
        Fill(0,0,1280,720,A(Black,.94f));
        float size=Side*Pitch*shoreScale;
        Picture(shoreMap,shoreOrigin-V.one*(size*.5f),size,size,new Rect(0,0,1,1),Color.white);
        foreach(var road in roads)Stroke(ShorePoint(road.a),ShorePoint(road.b),1.4f,A(Ivory,.32f));
        foreach(var m in province.points){
            V p=ShorePoint(m.Pos);
            if(m.id=="P"||p.y<122||p.y>586||p.x<55||p.x>1225)continue;
            Color c=m.id[0]=='L'?Coral:m.id[0]=='H'?Mint:Ivory;
            Seal(p,6,c,m.id[0]=='L'?4:8);Fill(p.x-2,p.y-2,4,4,c);
            Fill(p.x-51,p.y-35,102,22,A(Black,.65f));Center(p.x,p.y-24,m.name,15,c);
        }
        for(int k=0;k<beaches.Length;k++){
            V p=ShorePoint(beaches[k]);
            V label=p+new V(k==1?36:k==0?-19:0,k==3?-73:67);
            Seal(p,6,A(Ivory,.8f),4);
            Fill(label.x-54,label.y-14,108,28,A(Black,.85f));
            Center(label.x,label.y,beachNames[k],17,k==beach?Gold:Ivory);
        }
        V current=ShorePoint(chosen),mouse=MousePoint();
        Seal(current,15,Gold,28);Gem(current,7,10,Gold);Gem(current,3,5,Ink);
        if(beachCells[Id(ShoreWorld(mouse))]>0)Seal(mouse,9,Ivory);
        Fill(0,0,1280,95,Ink);Fill(0,95,1280,1,A(Gold,.64f));
        Txt(62,22,450,48,"灰钟领    /    南岸落点",30,Ivory,false,true);
        Txt(567,27,647,37,"点击浅绿色区域选定位置     ·     金色菱标为当前落点",18,Gold,true);
        Fill(0,614,1280,106,Ink);Fill(0,614,1280,1,A(Gold,.64f));
        Txt(66,637,290,45,"当前    "+beachNames[beach],23,Gold);
        Txt(365,638,644,43,invalidBeach?"这里无法落地，请点击浅绿色区域":"选定后返回避难所    ·    直接按 Enter 从当前落点出征",17,invalidBeach?Coral:Steel);
        Button(backButton,"返回    Esc",false);
    }
}
