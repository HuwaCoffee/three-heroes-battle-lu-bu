using System;
using System.IO;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;

public partial class Ash
{
    const string BookName="渡夜数值.xlsx";
    string _bookWarning="";
    static string BalancePath(){
        // Resolve the current user's actual Desktop, including Windows folder redirection.
        string desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if(string.IsNullOrEmpty(desktop))throw new DirectoryNotFoundException("无法定位桌面");
        return Path.Combine(desktop,BookName);
    }

    sealed class BalanceRow
    {
        public string location;
        public readonly Dictionary<char,string> cells=new();
        public string Text(char col){
            if(!cells.TryGetValue(col,out var s)||string.IsNullOrWhiteSpace(s))throw new InvalidDataException(location+" 缺少 "+col+" 列");
            return s.Trim();
        }
        public float Value(char col,float min=0,float max=10000){
            if(!float.TryParse(Text(col),NumberStyles.Float,CultureInfo.InvariantCulture,out float value)
                ||!float.IsFinite(value)||value<min||value>max)
                throw new InvalidDataException($"{location} 的 {col} 列超出范围 {min}～{max}");
            return value;
        }
        public int Whole(char col,int min=1,int max=10000){
            float value=Value(col,min,max);
            if(value!=(int)value)throw new InvalidDataException(location+" 的 "+col+" 列应填整数");
            return (int)value;
        }
    }

    // Only read stored values. Resolve tab names and stable IDs so sorting cannot reassign stats.
    sealed class BalanceBook:IDisposable
    {
        readonly ZipArchive zip;
        readonly Dictionary<string,string> paths=new();
        readonly string[] strings;
        static readonly XNamespace x="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static readonly XNamespace rel="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        XDocument Xml(string path){
            var entry=zip.GetEntry(path)??throw new InvalidDataException("表格结构不完整");
            using var stream=entry.Open();
            using var reader=XmlReader.Create(stream,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=4000000});
            return XDocument.Load(reader);
        }
        public BalanceBook(Stream file){
            zip=new ZipArchive(file,ZipArchiveMode.Read,true);
            try{
                var links=Xml("xl/_rels/workbook.xml.rels").Root.Elements().ToDictionary(a=>(string)a.Attribute("Id"),a=>(string)a.Attribute("Target"));
                foreach(var sheet in Xml("xl/workbook.xml").Descendants(x+"sheet")){
                    var dst=links[(string)sheet.Attribute(rel+"id")];
                    paths.Add((string)sheet.Attribute("name"),dst.StartsWith("/")?dst.Substring(1):"xl/"+dst);
                }
                strings=zip.GetEntry("xl/sharedStrings.xml")==null?Array.Empty<string>():
                    Xml("xl/sharedStrings.xml").Descendants(x+"si").Select(n=>n.Value).ToArray();
            }catch{zip.Dispose();throw;}
        }
        public void Dispose()=>zip.Dispose();
        void ReadCells(XElement record,BalanceRow row){
            foreach(var cell in record.Elements(x+"c")){
                string addr=(string)cell.Attribute("r"),type=(string)cell.Attribute("t");
                if(addr==null||addr.Length<2||!char.IsDigit(addr[1]))continue;
                string v=(string)cell.Element(x+"v");
                if(type=="inlineStr")v=cell.Element(x+"is")?.Value;
                if(string.IsNullOrEmpty(v))continue;
                row.cells[addr[0]]=type=="s"?strings[int.Parse(v)]:v;
            }
        }
        // The timing controls sit above the sortable moves table. Old sheets have only B3.
        public BalanceRow BowTiming(){
            var row=new BalanceRow{location="招式 第 3 行"};
            var header=Xml(paths["招式"]).Descendants(x+"row").FirstOrDefault(r=>(int)r.Attribute("r")==3);
            if(header!=null)ReadCells(header,row);
            return row;
        }
        public Dictionary<string,BalanceRow> Rows(string name,int expected){
            if(!paths.TryGetValue(name,out var path))throw new InvalidDataException("缺少工作表 "+name);
            var result=new Dictionary<string,BalanceRow>();
            foreach(var record in Xml(path).Descendants(x+"row")){
                int n=(int)record.Attribute("r");if(n<7)continue;
                var row=new BalanceRow{location=name+" 第 "+n+" 行"};
                ReadCells(record,row);
                if(row.cells.Count==0)continue;
                string id=row.Text('B');
                if(result.ContainsKey(id))throw new InvalidDataException(row.location+" 编号重复 "+id);
                result.Add(id,row);
            }
            if(result.Count!=expected)throw new InvalidDataException($"{name} 应有 {expected} 行数据");
            return result;
        }
    }
    static BalanceRow Lookup(Dictionary<string,BalanceRow> rows,string id){
        if(!rows.TryGetValue(id,out var row))throw new InvalidDataException("缺少编号 "+id);
        return row;
    }
    // The Excel preview may have an empty or stale formula cache. Render from the same
    // template and the validated parameters, once per import, before committing the book.
    static string CardDescription(BalanceRow row,string id,float[] values,Form[] moves){
        if(!row.cells.ContainsKey('Q'))return row.Text('M'); // Original six-sheet workbook.
        string text=row.Text('Q');
        string Number(float n)=>((decimal)n).ToString("0.######",CultureInfo.InvariantCulture);
        for(int i=0;i<values.Length;i++)
            text=text.Replace("{"+(i+1)+"}",Number(values[i]));
        switch(id){
            case "R02" when values[2]<0:
                text=$"箭矢最多弹射{Number(values[1])}次，每次弹射的伤害比上一次降低{Number(-values[2])}%。";
                break;
            case "H07":text=text.Replace("。、","。");break;
            case "J03":
            case "J04":
                var move=Array.Find(moves,f=>f.id==id);
                if(id=="J04"&&move.angle<360)
                    text=$"第{Number(values[0])}刀原地跳劈，对前方{Number(move.angle)}°内的敌人造成{Number(move.power)}%攻击力伤害。";
                text=text.Replace("{倍率}",Number(move.power)).Replace("{前摇}",Number(move.wind));
                break;
            case "H04":text=text.Replace("{满蓄}",Number(values[1]*2));break;
            case "F06":text=text.Replace("{总倍率}",Number(status[1].power+values[0]));break;
            case "W05":text=text.Replace("{总倍率}",Number(status[5].power+values[1]));break;
            case "D10":text=text.Replace("{总倍率}",Number(status[4].power+values[0]));break;
        }
        if(text.Contains("{")||text.Contains("}"))throw new InvalidDataException(row.location+" 的说明模板含未知占位符");
        return text;
    }
    static void ImportBalance(Stream stream){
        using var book=new BalanceBook(stream);
        var hero=book.Rows("角色属性",stats.Length);
        var foes=book.Rows("怪物",4);
        var attacks=book.Rows("招式",forms.Length+6);
        var timing=book.BowTiming();
        bool hasTiming=timing.cells.ContainsKey('C')||timing.cells.ContainsKey('E')||timing.cells.ContainsKey('H');
        float interval=hasTiming?timing.Value('E',TapTime,10):DefaultTapInterval;
        float recovery=hasTiming?timing.Value('H',.01f,10):DefaultBowRecovery;
        var waves=book.Rows("守军波次",6);
        var amounts=new int[4];var plans=new Party.RoundPlan[6];
        for(int i=0;i<6;i++){
            var r=Lookup(waves,"B0"+(i+1));var original=Party.Rounds[i];
            if(i<4)amounts[i]=r.Whole('D',1,500);
            int size=r.Whole('F',1,Party.MaxFoes),mages=r.Whole('G',0,size),elites=r.Whole('H',0,size);
            if(mages+elites>size)throw new InvalidDataException(r.location+" 法师和精英超过每批人数");
            plans[i]=new Party.RoundPlan(original.Title,original.Shape,r.Whole('E',1,30),size,mages,elites,r.Whole('I'),r.Whole('J',0,3));
        }
        var weapon=book.Rows("武器词条",24);var blessing=book.Rows("元素赐福",catalog.Length-24);
        var attributes=new Stat[stats.Length];
        var units=new EnemyStats[enemies.Length];
        var rewards=new Reward[catalog.Length];var moves=new Form[forms.Length];var skills=(Skill[])kit.Clone();
        for(int i=0;i<stats.Length;i++){
            var a=stats[i];var r=Lookup(hero,a.id);
            if(a.id=="EN"){attributes[i]=a;continue;}
            float min=a.id=="HP"||a.id=="ATK"||a.id=="MS"?1:0;
            float upper=a.id switch{"CD"=>95,"DV"=>100,"DR"=>100,"CR"=>100,"MS"=>10,"AS"=>150,"CM"=>500,"LS"=>25,_=>10000};
            float cap=r.Value('H',min,upper);
            attributes[i]=new Stat(a.id,a.name,r.Value('D',min,cap),r.Value('E',min,cap),r.Value('F',min,cap),a.unit,cap,a.rule,
                a.id=="CM"?0:r.Value('I',.001f),a.id=="CM"?0:r.Whole('J',0,100));
        }
        for(int i=1;i<units.Length;i++){
            var r=Lookup(foes,"E0"+i);
            float min=r.Value('F',.01f,30);
            units[i]=new EnemyStats(r.Whole('D',1,65000),r.Whole('E'),min,r.Value('G',min,30),
                r.Value('H',.1f,40),r.Value('I',.05f,40),r.Value('J',.15f,30),r.Value('K',.05f,60),
                r.Value('L',.1f,20),r.Value('M',.1f,20));
            if(units[i].Life(2)>65535||units[i].Life(3)>65535)throw new InvalidDataException(r.location+" 联机生命不能超过 65535");
        }
        for(int i=0;i<forms.Length;i++){
            var a=forms[i];var r=Lookup(attacks,a.id);
            float rate=a.id=="AR1"||a.id=="J01"?a.rate:1/r.Value('K',.08f,15);
            float wind=r.Value('L',a.id=="AR1"?TapTime+.001f:.01f,a.id=="AR1"?10:.98f/rate);
            moves[i]=new Form(a.id,a.name,r.Value('D',1),rate,a.count,a.maxHits,r.Value('H',.1f,40),
                a.angle==0?a.angle:a.id=="J04"&&!r.cells.ContainsKey('M')?360:r.Value('M',1,360),a.speed>0?r.Value('N',1,100):0,
                a.pierce,r.Value('J',0,100),r.Value('I',0,100),wind);
        }
        for(int i=0;i<skills.Length;i++){
            if(i%4<2)continue;
            var a=kit[i];var r=Lookup(attacks,a.id);
            float life=r.Value('F',.1f,60);
            float period=a.period>0?r.Value('G',.02f,life):0;
            if(period>0&&life/period>250)throw new InvalidDataException(r.location+" 单次段数过多");
            skills[i]=new Skill(a.id,a.name,a.power>0?r.Value('D',1):0,a.cd>0?r.Value('E',.1f,60):0,
                life,period,r.Value('H',.1f,40),a.proc>0?r.Value('J',0,100):0,a.energy>0?r.Value('I',0,100):0);
        }
        for(int i=0;i<catalog.Length;i++){
            var a=catalog[i];var r=Lookup(a.pool==0?weapon:blessing,a.id);
            var values=(float[])a.value.Clone();
            for(int k=0;k<values.Length;k++){
                if(values[k]==0||k==0&&(a.id=="I06"||a.id=="I10")||k==1&&a.id=="I07")continue;
                char col=(char)('I'+k);
                // Negative R02 changes compound on each bounce. Legacy positive values add a share of the original.
                values[k]=a.id=="R02"&&k==2?r.Value(col,-100,1000):r.Value(col,.01f,1000);
                if((k==0&&(a.id=="J04"||a.id=="W10"||a.id=="G01"||a.id=="L09"||a.id=="L10"))||
                    (k==1&&a.id=="R02"))values[k]=r.Whole(col,1,100);
            }
            if(a.id=="J13"&&Math.Floor(attributes[0].sword*(1-values[1]/100f))<1)throw new InvalidDataException(r.location+" 扣减后的主宰生命须至少为 1");
            if(a.id=="J01"&&(values[0]<=moves[1].wind||values[1]<=values[2]||values[0]>.6f||values[1]>.6f))
                throw new InvalidDataException(r.location+" 接刀时间须晚于前摇且不超过 0.6 秒");
            rewards[i]=new Reward(a.pool,a.id,a.name,a.owner,a.type,CardDescription(r,a.id,values,moves),a.needs,a.also,a.group,a.cooldown>0?r.Value('G'):0,r.Whole('F'),values);
        }
        // All-or-nothing. Invalid sheets never mix with live or default values.
        tapInterval=interval;bowRecovery=recovery;
        amounts.CopyTo(soloCounts,0);plans.CopyTo(Party.Rounds,0);
        attributes.CopyTo(stats,0);units.CopyTo(enemies,0);moves.CopyTo(forms,0);skills.CopyTo(kit,0);rewards.CopyTo(catalog,0);
    }
    void LoadBalance(){
        if(Application.isBatchMode&&Array.IndexOf(Environment.GetCommandLineArgs(),"-harborDefaults")>=0){
            Debug.Log("BALANCE DEFAULTS packaged values (batch verification)");
            return;
        }
        try{
            string path=BalancePath();
            if(!File.Exists(path)){Debug.Log("BALANCE DEFAULTS 未找到桌面数值表 "+path);return;}
            using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
            ImportBalance(file);
            Debug.Log($"BALANCE LOADED {path} HP={stats[0].sword} foe={enemies[1].hp} king3={enemies[4].Life(3)} ATK={stats[1].sword} Leap={forms[2].angle} Bounce={catalog[IndexOfReward("R02")].value[2]} TapInterval={tapInterval} Recovery={bowRecovery} J13={catalog[IndexOfReward("J13")].value[0]}");
        }catch(Exception error){
            Debug.LogWarning("BALANCE FALLBACK "+error);
            _bookWarning="数值表读取失败，使用默认值。"+(error is InvalidDataException?error.Message:"请检查桌面上的 "+BookName);
        }
    }
}
