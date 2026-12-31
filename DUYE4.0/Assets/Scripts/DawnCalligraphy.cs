using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    // The company's original illustrations remain the anchors for these rows.
    // The two new sheets give every other move its own recognisable silhouette.
    static Texture2D _dawnBlades,_dawnHammers;
    void Inscription(int id,float x,float y,float w,float ht,float opacity=1){
        if(id<12&&!_dawnBlades)_dawnBlades=Resources.Load<Texture2D>("DawnBlades");
        if(id>=12&&!_dawnHammers)_dawnHammers=Resources.Load<Texture2D>("DawnHammers");
        var tex=id<12?_dawnBlades:_dawnHammers;if(!tex)return;
        int row=(id%12)/4,col=id%4;
        float top=row==0?4:row==1?318:615,end=row==0?316:row==1?611:914;
        float u=(426*col+5)/1706f,v=1-end/922f;
        float uw=417/1706f,uh=(end-top)/922f;
        float scale=Min(w/417,ht/(end-top));
        float tw=417*scale,th=(end-top)*scale;
        x+=(w-tw)*.5f;y+=(ht-th)*.5f;
        RectTex(x+1,y+2,tw,th,A(Color.black,.75f*opacity),tex,u,v,uw,uh);
        RectTex(x,y,tw,th,A(Color.white,opacity),tex,u,v,uw,uh);
    }
    void MoveIllustration(string id,float x,float y,float w,float ht,float opacity=1){
        int glyph=id switch{
            "q0"=>0,"q4"=>1,"e2"=>2,"e3"=>3,"r2"=>4,"r3"=>5,"d2"=>6,"d3"=>7,
            "bq2"=>8,"bq3"=>9,"be2"=>10,"br2"=>11,"bd1"=>12,"bd2"=>13,
            "hq2"=>14,"hq3"=>15,"he2"=>16,"hr2"=>17,"hd1"=>18,"hd2"=>19,_=>-1
        };
        if(glyph>=0){Inscription(glyph,x,y,w,ht,opacity);return;}
        string company=id switch{
            "q1"=>"art5","q2"=>"art6","e1"=>"art7","r1"=>"art8",
            "bq1"=>"art10","be1"=>"art11","br1"=>"art12",
            "hq1"=>"art13","he1"=>"art14","hr1"=>"art15",_=>"art9"
        };
        ForgePicture(company,x,y,w,ht,opacity);
    }
    void CharmIllustration(DawnItem a,float x,float y,float s,float alpha){
        // Identical visual verbs may recur on different moves. Within a move,
        // distinct signatures use distinct motifs, including the four blade effects.
        int mark=a.id switch{
            "q11"=>21,"q12" or "bq21" or "hq11"=>22,"q13" or "r13" or "d22" or "hq31"=>23,
            "q21"=>0,"q23" or "q44" or "r21"=>1,"q24" or "e21" or "d31"=>2,"q43" or "e33" or "r23"=>3,
            "q41" or "hq12" or "hr12"=>4,"q42" or "r33" or "d21"=>5,
            "e23" or "d23"=>6,"e22" or "d34"=>7,
            "bq22"=>8,"bq32"=>9,"be12"=>10,"br22" or "bq12"=>11,
            "bd11"=>12,"br12" or "bd21"=>13,"hq21"=>14,"hq32"=>15,
            "he21"=>16,"hr21"=>17,"hd11"=>18,"e24" or "hd21"=>19,"bq33" or "d32"=>20,_=>-1
        };
        if(mark>=0)Inscription(mark,x-s*.063f,y,s*1.13f,s,alpha);
        else{
            string pic=a.id switch{
                "q14" or "bq11"=>"art24","q22" or "e34" or "r12"=>"art28",
                "e11" or "e32" or "he13" or "hd22"=>"art17",
                "e12"=>"art7","e13" or "d24" or "hq22" or "hd12"=>"art27",
                "e14" or "r22" or "d33"=>"art18","e31" or "bq13" or "be23"=>"art25",
                "r11" or "r34" or "bq23" or "he22"=>"art26",
                "r14" or "hr11"=>"art15","r31" or "be21" or "bd12"=>"art23",
                "r32" or "bd22" or "br11" or "he11"=>"art20","bq31"=>"art16",
                "be11" or "br21"=>"art21","be13" or "be22" or "hq23"=>"art22",
                "he12" or "he23" or "hr22"=>"art31",_=>"art19"
            };
            ForgePicture(pic,x,y,s,s,alpha);
        }
    }
}
