using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    // Saved ids and bits are permanent. New editions must migrate them, not reorder them.
    enum Relic : byte { None, Mold, Compass, Flask, Clasp, Bell, Lantern }
    const int PortAll=63;
    static int PortBit(Relic key)=>key==Relic.None?0:1<<((int)key-1);
    static int PortCount(int mask){
        int n=0;
        for(uint m=(uint)mask;m!=0;m&=m-1)n++;
        return n;
    }
    static bool PortHas(int mask,Relic key)=>(mask&PortBit(key))!=0;
    static Relic PortFirst(int mask){
        for(int i=1;i<=6;i++)if((mask&(1<<(i-1)))!=0)return (Relic)i;
        return Relic.None;
    }
    static string PortName(Relic item)=>item==Relic.None?"未携带":PortInfo[(int)item-1].name;

    // A log belongs to this installation's player. Inactive co-op actors only have
    // a voyage, never a file or a copy of their owner's collection.
    [Serializable] sealed class PortEntry {
        public int hero,party,phase,seconds,sites,damage,gear,lights,letters,duos,legends;
        public int delivery;
        public bool measured;
        public int uses;
        public float impact;
        public string special;
        public int[] route;
        public DawnLog dawn;
        public string[] picks;
        public int target;
        public bool prerequisites;
        public bool won;
        public bool Valid()=>hero>=0&&hero<3&&(party==1||party==3)&&phase>=0&&phase<=5&&
            seconds>=0&&sites>=0&&sites<=31&&damage>=0&&gear>=0&&gear<=6&&delivery>=0&&delivery<=12&&
            (lights&~PortAll)==0&&(letters&~PortAll)==0&&(duos&~32767)==0&&(legends&~63)==0&&
            target>=0&&target<=21&&uses>=0&&uses<65536&&impact>=0&&impact<1e8f&&
            (special==null||special.Length<=16)&&
            (picks==null||picks.Length<=40&&Array.TrueForAll(picks,key=>!string.IsNullOrEmpty(key)&&key.Length<=16))&&
            (route==null||route.Length<=34&&Array.TrueForAll(route,point=>point>=0&&point<=0x00ffffff&&(point&128)==0));
    }
    [Serializable] sealed class PortBook {
        public int version,lights,unread,duos,legends,runs,wins,guide,want;
        public int order,banners,trim,farCloth;
        public bool patchwork;
        public bool quiet,planFar;
        public int[] gear,letters,heroWins;
        public List<PortEntry> log;
        public int Letters=>letters[0]|letters[1]|letters[2];
        public int Seals=>PortCount(letters[0])+PortCount(letters[1])+PortCount(letters[2]);
        public static PortBook Fresh()=>new PortBook{
            version=1,gear=new int[3],letters=new int[3],heroWins=new int[3],log=new List<PortEntry>()
        };
        public bool Valid(){
            if(version!=1||gear==null||letters==null||heroWins==null||log==null||
               gear.Length!=3||letters.Length!=3||heroWins.Length!=3||log.Count>8||
               (lights&~PortAll)!=0||(unread&~lights)!=0||(duos&~32767)!=0||(legends&~63)!=0||
               runs<0||wins<0||wins>runs||guide<0||guide>6||want<0||want>21||runs<log.Count)return false;
            for(int i=0;i<3;i++)
                if(gear[i]<0||gear[i]>6||gear[i]!=0&&!PortHas(lights,(Relic)gear[i])||
                   heroWins[i]<0||heroWins[i]>wins||(letters[i]&~lights)!=0)return false;
            if((farCloth&~PortShoreMask(banners,true))!=0||patchwork&&PortFamilies(banners)!=PortAll)return false;
            if((banners&~4095)!=0||order<0||order>6||order>0&&!PortHas(Letters,(Relic)order)||
                trim<0||trim>12||trim>0&&(banners&(1<<(trim-1)))==0)return false;
            for(int i=0;i<6;i++)if((banners&(3<<(i*2)))!=0&&(Letters&(1<<i))==0)return false;
            foreach(var e in log)if(e==null||!e.Valid())return false;
            return true;
        }
        public Relic Equipped(int hero)=>hero>=0&&hero<3?(Relic)gear[hero]:Relic.None;
        public bool Wear(int hero,Relic pick){
            if(hero<0||hero>=3||(byte)pick>6||pick!=Relic.None&&!PortHas(lights,pick))return false;
            gear[hero]=(int)pick;
            return true;
        }
        public bool Land(int skin){
            int family=PortFamily(skin),bit=1<<(family-1);
            int prior=PortCloth(banners,farCloth,family);
            if(PortGold(prior==0?skin:prior))farCloth|=bit;else farCloth&=~bit;
            if((banners&(1<<(skin-1)))==0&&trim==0&&!patchwork)trim=skin;
            banners|=1<<(skin-1);
            return prior==0&&PortFamilies(banners)==PortAll;
        }
        public void Add(PortEntry e){
            if(log.Count>=8)log.RemoveAt(log.Count-1);
            log.Insert(0,e);
            runs++;
            if(e.won){wins++;heroWins[e.hero]++;}
        }
    }
    sealed class PortStorage {
        readonly string _file;
        FileStream _ownership;
        bool _recovered,_readOnly;
        public string status="";
        public PortStorage(string file){_file=file;}
        // Two normal instances on the same PC must never rotate away each
        // other's progress. The OS releases this handle even on a crash.
        public void Acquire(){
            if(string.IsNullOrEmpty(_file)||_ownership!=null)return;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(_file));
                _ownership=new FileStream(_file+".lock",FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);
            }catch(Exception ex){
                _readOnly=true;
                status="存档被占用或不可写，本窗口进度仅临时保留。";
                Debug.LogWarning("白帆渡存档暂不可写 "+ex.GetType().Name);
            }
        }
        public void Release(){_ownership?.Dispose();_ownership=null;}
        enum State { Absent, Valid, Corrupt, Future }
        static State Read(string path,out PortBook book){
            book=null;
            if(!File.Exists(path))return State.Absent;
            try{
                if(new FileInfo(path).Length>131072)return State.Corrupt;
                var data=JsonUtility.FromJson<PortBook>(File.ReadAllText(path));
                if(data!=null&&data.version>1)return State.Future;
                if(data==null||!data.Valid())return State.Corrupt;
                book=data;return State.Valid;
            }catch(Exception ex){Debug.LogWarning("白帆渡存档读取失败 "+ex.GetType().Name);return State.Corrupt;}
        }
        // A trial can inherit an existing harbor once, without ever rotating the
        // original's primary, backup or lock. A damaged trial must use its own recovery.
        public PortBook LoadTrial(params string[] originals){
            if(_readOnly||string.IsNullOrEmpty(_file)||File.Exists(_file)||File.Exists(_file+".bak"))return Load();
            foreach(string original in originals){
                if(string.IsNullOrEmpty(original))continue;
                var state=Read(original,out var copy);
                if(state!=State.Valid&&state!=State.Future)state=Read(original+".bak",out copy);
                if(state!=State.Valid)continue;
                if(!Save(copy))status="白帆渡进度已读取，试玩存档暂时无法写入。";
                return copy;
            }
            return PortBook.Fresh();
        }
        public PortBook Load(){
            if(string.IsNullOrEmpty(_file))return PortBook.Fresh();
            var state=Read(_file,out var book);
            if(state==State.Valid)return book;
            var backup=Read(_file+".bak",out var prior);
            if(state==State.Future||backup==State.Future){
                _readOnly=true;status="存档版本较新，原档受保护。本次进度仅在内存中。";
            }else if(backup==State.Valid){
                _recovered=true;status="已从备用存档恢复。";return prior;
            }else if(state==State.Corrupt||backup==State.Corrupt){
                _readOnly=true;status="存档无法读取，已保留原件。本次进度仅在内存中。";
            }
            return PortBook.Fresh();
        }
        public bool Save(PortBook data){
            if(_readOnly)return false;
            if(string.IsNullOrEmpty(_file))return true; // Standard batch audits are memory-only.
            string tmp=_file+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                if(!data.Valid())throw new InvalidDataException();
                Directory.CreateDirectory(Path.GetDirectoryName(_file));
                string json=JsonUtility.ToJson(data,true);
                using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                using(var writer=new StreamWriter(stream,new System.Text.UTF8Encoding(false))){
                    writer.Write(json);writer.Flush();stream.Flush(true);
                }
                if(File.Exists(_file)){
                    // Never rotate a corrupt primary over the last known good backup.
                    string old=_recovered?_file+"."+Guid.NewGuid().ToString("N")+".damaged":_file+".bak";
                    File.Replace(tmp,_file,old);
                }else File.Move(tmp,_file);
                _recovered=false;status="";return true;
            }catch(Exception ex){
                status="暂时无法保存。请检查磁盘空间和写入权限。";
                Debug.LogWarning("白帆渡存档写入失败 "+ex.GetType().Name);
                return false;
            }finally{
                try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
    }

    PortStorage _portStore;
    PortBook _port;
    bool _portPending,_portPreview;
    float _portRetry;
    // This review build may coexist with a live 4.2.1 player on the same PC.
    // Never take the live lock or rotate its backups when importing progress.
    static PortBook LoadStallProfile(string directory,out PortStorage storage){
        string target=directory==null?null:Path.Combine(directory,"harbor-market-425-trial.json");
        storage=new PortStorage(target);storage.Acquire();
        if(directory==null)return storage.Load();
        return storage.LoadTrial(Path.Combine(directory,"harbor-market-424-trial.json"),
            Path.Combine(directory,"harbor-market-423-trial.json"),
            Path.Combine(directory,"harbor-market-422-trial.json"),
            Path.Combine(directory,"harbor-market-42.json"),Path.Combine(directory,"harbor.json"));
    }
    void PortLoad(){
        _portSettings=PortSettings.Read();
        PortInfo=PortStories();
        PortIndexCards();
        _portPreview=!auto&&Array.IndexOf(Environment.GetCommandLineArgs(),"-harborPreview")>=0;
        string dir=Application.isBatchMode||auto||_portPreview?null:Path.Combine(Application.persistentDataPath,"WhiteSail");
        _port=LoadStallProfile(dir,out _portStore);
        if(_portPreview){
            _port.lights=PortAll;
            _port.letters[1]=21;_port.letters[2]=42;
            _port.banners=4095;_port.farCloth=42;
        }
    }
    void PortSave(){
        if(_portStore==null)return;
        _portPending=!_portStore.Save(_port);
        _portRetry=Time.unscaledTime+15;
    }
    void LateUpdate(){
        if(_port==null)return;
        if(_portPending&&Time.unscaledTime>=_portRetry)PortSave();
        if(wild==null||wh==null||_auditWorld)return;
        PortObserve();
    }
    void OnApplicationQuit(){
        if(_port==null)return;
        if(wild!=null&&wh!=null&&!_auditWorld)PortObserve();
        if(_portPending)PortSave();
        _portStore?.Release();
    }

    // Progress comes from the authoritative, cumulative facts of THIS seat. A
    // repeated snapshot, closing a menu or re-entering a camp cannot pay twice.
    void PortObserve(bool terminal=false,bool won=false){
        if(_port==null||wh==null||wild==null||h==null||_rescuePractice||practice||_dawnSchool||_dawnDrill)return;
        var trip=wh.port;
        // A spectator who joined an already-finished room didn't play this voyage.
        if(trip.reported||_inRoom&&!trip.sailed)return;
        PortNoticeCargo();
        bool changed=false;
        int fresh=trip.Lights&~_port.lights;
        if(fresh!=0){
            trip.newLights|=fresh;_port.lights|=fresh;_port.unread|=fresh;
            if(_port.guide>0&&PortHas(fresh,(Relic)_port.guide))_port.guide=0;
            changed=true;PortCelebrate(fresh,false);
        }
        var item=trip.held;
        if(item!=Relic.None&&PortHas(_port.lights,item)&&trip.Mastered&&
           !PortHas(_port.letters[trip.hero],item)){
            int bit=PortBit(item);
            trip.newLetters|=bit;
            _port.letters[trip.hero]|=bit;_port.unread|=bit;
            changed=true;PortCelebrate(bit,true);
        }
        if(trip.readRewards!=got.Count){
            trip.readRewards=got.Count;
            foreach(int index in got){
                if(index<0||index>=catalog.Length)continue;
                var card=catalog[index];
                if(card.type=="双重"){
                    int pos=Array.IndexOf(PortDuos,card.id);
                    if(pos>=0)trip.duos|=1<<pos;
                }else if(card.type=="传奇"){
                    int pos=Array.IndexOf(PortLegends,card.id);
                    if(pos>=0)trip.legends|=1<<pos;
                }
            }
            if((trip.duos&~_port.duos)!=0||(trip.legends&~_port.legends)!=0){
                trip.newDuos|=trip.duos&~_port.duos;trip.newLegends|=trip.legends&~_port.legends;
                _port.duos|=trip.duos;_port.legends|=trip.legends;changed=true;
            }
            int goal=PortRewardIndex(_port.want);
            if(goal>=0&&Has(catalog[goal].id)){
                _portToast="追踪完成  ·  "+catalog[goal].name;
                _portToastUntil=clock+4.2f;_port.want=0;changed=true;
            }
        }
        if(terminal){
            if(_portOpen)ClosePort();
            trip.reported=true;
            int damage=_inRoom&&Connected?_party.Players[MySeat].Damage:amount[0]+amount[1]+amount[2]+amount[3];
            int target=PortSuggestion(out bool ready);
            _port.Add(new PortEntry{
                hero=trip.hero,party=_inRoom?3:1,phase=wild.phase,seconds=Max(0,(int)wild.elapsed),won=won,
                route=wild.history.clears.ConvertAll(c=>(c.time<<8)|c.key).ToArray(),
                picks=got.ConvertAll(PortPickKey).ToArray(),target=target,prerequisites=ready,dawn=DawnRemember(),
                sites=PortCount((int)(wild.done|wild.raids)),damage=Max(0,damage),gear=(int)item,
                measured=true,uses=trip.procs,impact=trip.impact,special=trip.picked>=0?PortPickKey(trip.picked):"",
                lights=trip.newLights,letters=trip.newLetters,duos=trip.duos,legends=trip.legends,delivery=trip.delivery
            });
            changed=true;
        }
        if(changed)PortSave();
    }
    static readonly string[] PortDuos={"D01","D02","D03","D04","D05","D06","D07","D08","D09","D10","D11","D12","D13","D14","D15"};
    static readonly string[] PortLegends={"L10","F10","I10","P10","W10","G10"};
}
