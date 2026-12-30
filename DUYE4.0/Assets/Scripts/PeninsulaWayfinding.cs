using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    static bool PathBlocked41(V from,V to)=>_terrain!=null&&_terrain.Hit(from,to,.25f,true);
    static V Aim41(V from,V aim){
        if(_terrain!=null&&_terrain.Guide41(from,aim,out V d,true))
            return from+V.ClampMagnitude(d,Min(5,Dist(from,aim)));
        return aim;
    }
    sealed partial class Wildland
    {
        // Shared lazy 1 m grid. Trace short, collision-tested lines only around
        // obstacles. The long-distance plan still follows the authored roads.
        const int NavWidth41=219,NavCount41=NavWidth41*310;
        readonly int[] _fifo41=new int[NavCount41],_visit41=new int[NavCount41],_next41=new int[NavCount41];
        readonly ushort[] _edges41=new ushort[NavCount41];
        int _query41;
        static readonly int[] Dirs41={1,-1,NavWidth41,-NavWidth41,NavWidth41+1,NavWidth41-1,-NavWidth41+1,-NavWidth41-1};
        static int Tile41(V a)=>RoundToInt(a.x)+171+NavWidth41*(RoundToInt(a.z)+234);
        static V GridPos41(int i)=>Pt41(i%NavWidth41-171,i/NavWidth41-234);
        int Seed41(V p,bool waypoint=false){
            int at=Tile41(p),best=-1;float dist=100;
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                int k=at+i+j*NavWidth41;V q=GridPos41(k);float e=(q-p).sqrMagnitude;
                if(e>=dist||q.z<Coast(q.x)+1.1f||Hit(p,q,waypoint?.32f:.24f,true)||(Push(q)-q).sqrMagnitude>.0001f)continue;
                best=k;dist=e;
            }
            return best;
        }
        int Neighbors41(int k){
            if(_edges41[k]!=0)return _edges41[k];
            int m=256;V p=GridPos41(k);
            if(p.x> -170&&p.x<46&&p.z> -233&&p.z<74){
                for(int j=0;j<8;j++){
                    V q=GridPos41(k+Dirs41[j]);
                    if(q.z>=Coast(q.x)+1.1f&&!Hit(p,q,.355f,true))m|=1<<j;
                }
            }
            _edges41[k]=(ushort)m;return m;
        }
        internal bool Guide41(V p,V goal,out V steer,bool waypoint=false){
            steer=V.zero;
            if(p.x< -161||p.x>32||p.z>58||p.z< -225||goal.x< -166||goal.x>41||goal.z>67||goal.z< -225||
               !Hit(p,goal,waypoint?.32f:.29f,true))return false;
            p.y=goal.y=0;
            int end=Seed41(p,waypoint),start=Seed41(Push(goal),waypoint);
            if(start<0||end<0||start==end)return false;
            _query41++;int read=0,tail=1;
            _fifo41[0]=start;_visit41[start]=_query41;_next41[start]=-1;
            while(read<tail&&read<5000&&_visit41[end]!=_query41){
                int k=_fifo41[read++],edges=Neighbors41(k);
                for(int d=0;d<8;d++){
                    if((edges&(1<<d))==0)continue;
                    int j=k+Dirs41[d];if(_visit41[j]==_query41)continue;
                    _visit41[j]=_query41;_next41[j]=k;_fifo41[tail++]=j;
                }
            }
            if(_visit41[end]!=_query41)return false;
            V next=p;
            for(int k=end;k!=-1;k=_next41[k]){
                V q=GridPos41(k);
                if((q-p).sqrMagnitude>160)break;
                if(Hit(p,q,waypoint?.32f:.285f,true)){
                    // Match the avatar's collision radius, then approach the
                    // last visible part of a tight corner instead of reversing
                    // toward a grid cell centre a few centimetres behind us.
                    if(waypoint&&next!=p&&(next-p).sqrMagnitude<9){
                        for(int i=7;i>0;i--){
                            V part=V.Lerp(next,q,i*.125f);
                            if(!Hit(p,part,.32f,true)){next=part;break;}
                        }
                    }
                    break;
                }
                next=q;
            }
            if((next-p).sqrMagnitude<.0001f)return false;
            steer=waypoint?next-p:(next-p).normalized;return true;
        }
    }
}
