using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

// The design is 1920 x 1080. Sketch coordinates, click targets and keyboard
// selection share this space even when the rest of the game uses a 16:10 canvas.
public partial class Ash
{
    static readonly Color FsPaper=Ink(0xeee7d7),FsIvory=Ink(0xf5e3c2),FsGold=Ink(0xe6c897),
        FsNumber=Ink(0xffd277),FsBlue=Ink(0xa2d6d3),FsGrey=Ink(0xb8b7b0),FsOrange=Ink(0xe9b587);
    static Color ForgeHue(int kind)=>kind switch{1=>FsBlue,2 or 3=>FsGold,_=>FsIvory};
    readonly Dictionary<string,Texture2D> _forgeImages=new();
    Font _forgeSerif;
    static readonly string[] ForgeSerifNames={"STZhongsong","华文中宋","SimSun","宋体","Microsoft YaHei","Arial"};
    string ForgeAxis=>_forgeAcross?"h":"v";
    Texture2D ForgeTexture(string id){
        if(_forgeImages.TryGetValue(id,out var existing))return existing;
        string path=Path.Combine(Application.streamingAssetsPath,"ForgeUI",id+".png");
        if(!File.Exists(path)){
            Debug.LogError("Missing court UI component "+path);
            _forgeImages.Add(id,null);return null;
        }
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,true){name="ForgeUI/"+id,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,mipMapBias=-.48f};
        if(!ImageConversion.LoadImage(tex,File.ReadAllBytes(path),true))Debug.LogError("Invalid court UI component "+id);
        _forgeImages.Add(id,tex);return tex;
    }
    void ReleaseForgeSkin(){
        foreach(var sprite in _forgeImages.Values)if(sprite!=null)Destroy(sprite);
        _forgeImages.Clear();
        if(_forgeSerif!=null)Destroy(_forgeSerif);
        _forgeSerif=null;
    }
    void ForgeImage(string id,float x,float y,float w=0,float ht=0,float alpha=1){
        var tex=ForgeTexture(id);if(tex==null)return;
        RectTex(x,y,w>0?w:tex.width,ht>0?ht:tex.height,A(Color.white,alpha),tex,0,0,1,1);
    }
    static string ForgeArt(string id)=>id switch{
        "JQ" or "JQ1"=>"art5","JQ2" or "JQ3"=>"art6",
        "JE" or "JE1" or "JE2"=>"art7","JR" or "JR1" or "JR2"=>"art8",
        "RQ" or "RQ1" or "RQ2" or "RQ3"=>"art10","RE" or "RE1" or "RE2"=>"art11","RR" or "RR1"=>"art12",
        "HQ" or "HQ1" or "HQ2"=>"art13","HE" or "HE1" or "HE2" or "HE3"=>"art14",
        "HR" or "HR1"=>"art15",
        "JQ1A" or "RE2A" or "RD1A"=>"art16","JE1A" or "HE2B" or "HE3B" or "JQ3A"=>"art17",
        "JD1A" or "JQ2A" or "RQ1A" or "RR1B" or "HE1A" or "D1A"=>"art18",
        "JQ1B" or "JQ2B" or "HE3A" or "HQ1B"=>"art19",
        "JR2A" or "HR1A" or "HE1B" or "RR1A"=>"art20",
        "RQ1B" or "RQ2A" or "RE1B" or "RQ3B"=>"art21",
        "JE2B" or "JE1B" or "JR1A" or "HQ1A" or "RQ3A" or "JQ3B"=>"art22",
        "JD1B" or "RQ2B" or "RE1A" or "RD1B" or "HQ2A" or "HD1A" or "D1B"=>"art23",
        "RE2B"=>"art25","JE2A" or "HR1B"=>"art27","HQ2B" or "HE2A"=>"art31",
        "U03"=>"art24","U01"=>"art26","U04"=>"art28","U09"=>"art29","U06"=>"art30",
        _=>"art9"
    };
    void ForgePicture(string art,float x,float y,float w,float ht,float fade=1){
        var tex=ForgeTexture(art);if(tex==null)return;
        float scale=Min(w/tex.width,ht/tex.height);
        var iw=tex.width*scale;var ih=tex.height*scale;x+=(w-iw)*.5f;y+=(ht-ih)*.5f;
        RectTex(x+1,y+3,iw,ih,A(Color.black,.65f*fade),tex,0,0,1,1);
        RectTex(x,y,iw,ih,A(Color.white,fade),tex,0,0,1,1);
    }
    // Keep numeric values with their unit and avoid dangling punctuation when the
    // same text is shown on the narrow detail pane and the wider confirmation.
    readonly List<int> _forgeBreaks=new();
    readonly List<float> _forgeWidths=new();
    static bool ForgeNumber(char c)=>c>='0'&&c<='9'||c=='%'||c=='°'||c=='.';
    static bool ForgeLatin(char c)=>c>='A'&&c<='Z'||c>='a'&&c<='z';
    float ForgeMeasure(string str,int px,float gap,float width){
        _forgeBreaks.Clear();_forgeWidths.Clear();
        float len=0;int start=0;
        for(int i=0;i<str.Length;i++){
            char c=str[i];
            float step=_forgeSerif.GetCharacterInfo(c,out var ch,px)?ch.advance/sc+gap:0;
            if(c=='\n'||(i>start&&len+step-gap>width+.05f)){
                int end=i;
                if(c!='\n'){
                    if("。！），、？％」】".IndexOf(c)>=0&&i>start+1)end--;
                    if(ForgeLatin(c))while(end>start&&ForgeLatin(str[end-1]))end--;
                    if("米秒次点道支个层孔".IndexOf(c)>=0&&end>start&&str[end-1]==' ')end--;
                    if(ForgeNumber(c)||end<i)while(end>start&&ForgeNumber(str[end-1]))end--;
                    if(end==start)end=i;
                }
                for(int j=end;j<i;j++)if(_forgeSerif.GetCharacterInfo(str[j],out var back,px))len-=back.advance/sc+gap;
                _forgeBreaks.Add(end);_forgeWidths.Add(Max(0,len-gap));len=0;
                if(c=='\n'){start=i+1;continue;}
                start=end;i=end-1;continue;
            }
            len+=step;
        }
        _forgeBreaks.Add(str.Length);_forgeWidths.Add(Max(0,len-gap));
        return _forgeWidths[0];
    }
    // align 0 centre, 1 left, 2 right. A single-line control scales down only
    // when a translated label really exceeds its allotted space.
    void ForgeText(string str,float x,float y,float width,float ht,int size,Color color,int align=0,
        float gap=1,bool wrap=false,bool numbers=false,float leading=1.5f){
        if(string.IsNullOrEmpty(str))return;
        if(_forgeSerif==null)_forgeSerif=Font.CreateDynamicFontFromOSFont(ForgeSerifNames,32);
        int px=Max(10,RoundToInt(size*sc));float step;
        while(true){
            _forgeSerif.RequestCharactersInTexture(str,px);
            float length=ForgeMeasure(str,px,gap,wrap?width:float.PositiveInfinity);
            step=px/sc*leading;
            if(px<=10||(wrap?(_forgeBreaks.Count-1)*step+px/sc<=ht+1:length<=width+.1f))break;
            px--;
        }
        if(wrap&&_forgeWidths.Count>1&&_forgeWidths[_forgeWidths.Count-1]<width*.27f){
            int oldRows=_forgeWidths.Count;
            ForgeMeasure(str,px,gap,width*.84f);
            if(_forgeWidths.Count>oldRows)ForgeMeasure(str,px,gap,width);
        }
        glyph.mainTexture=_forgeSerif.material.mainTexture;glyph.SetPass(0);GL.Begin(GL.QUADS);
        int first=0;
        for(int row=0;row<_forgeBreaks.Count;row++){
            float len=_forgeWidths[row],pen=x+(align==1?0:align==2?width-len:(width-len)*.5f);
            float baseline=y+ht*.5f+px/sc*.354f+(row-(_forgeBreaks.Count-1)*.5f)*step;
            for(int j=first;j<_forgeBreaks[row];j++){
                char c=str[j];if(c=='\n'||!_forgeSerif.GetCharacterInfo(c,out var g,px))continue;
                float left=Round(pen*sc)/sc,baseY=Round(baseline*sc)/sc;
                float l=left+g.minX/sc,r=left+g.maxX/sc,t=baseY-g.maxY/sc,b=baseY-g.minY/sc;
                var face=numbers&&ForgeNumber(c)?A(FsNumber,color.a):color;
                for(int k=0;k<3;k++){
                    float dx=k==0?.7f:k==1?.76f/sc:0,dy=k==0?1.8f:0;
                    GL.Color(k==0?A(Color.black,color.a*.84f):k==1?A(face,face.a*.43f):face);
                    Vertex(l+dx,t+dy,g.uvTopLeft.x,g.uvTopLeft.y);Vertex(r+dx,t+dy,g.uvTopRight.x,g.uvTopRight.y);
                    Vertex(r+dx,b+dy,g.uvBottomRight.x,g.uvBottomRight.y);Vertex(l+dx,b+dy,g.uvBottomLeft.x,g.uvBottomLeft.y);
                }
                pen+=g.advance/sc+gap;
            }
            first=_forgeBreaks[row];
        }
        GL.End();
    }
}
