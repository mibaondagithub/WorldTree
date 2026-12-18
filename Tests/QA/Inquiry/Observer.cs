// Offline acceptance driver. Invoke the *built* signed game's own WordIndex,
// CaseStudy and InquiryTools via reflection. Nothing is injected into Unity.
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Web.Script.Serialization;

class Observer
{
    static Assembly game;
    static JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=40};
    const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    static Type T(string name)=>game.GetType("WorldTree."+name,true);
    static object Create(string name,params object[] args)=>Activator.CreateInstance(T(name),flags,null,args,null);
    static object Get(object obj,string name)=>obj.GetType().GetField(name,flags).GetValue(obj);
    static object Call(object target,string name,params object[] args)
    {
        var type=target is Type?(Type)target:target.GetType();
        return type.GetMethod(name,flags).Invoke(target is Type?null:target,args);
    }
    static object Parse(string type,string text)=>json.Deserialize(text,T(type));
    static void Main(string[] args)
    {
        game=Assembly.LoadFrom(args[0]);
        var book=Parse("Canopy",File.ReadAllText(args[1]));
        var registry=Parse("InquiryRegistry",File.ReadAllText(args[2]));
        var index=Create("WordIndex",book);
        var blank=Create("BranchBook");
        var hits=new List<int>();
        var map=new Dictionary<string,object>();
        foreach(object p in (Array)Get(registry,"profiles"))map[(string)Get(p,"fieldCode")]=p;
        object tools=null;
        string line;
        while((line=Console.ReadLine())!=null)
        {
            string[] t=line.Split('\t');
            object result=null;
            switch(t[0])
            {
                case "rank":
                    Call(index,"Find",t[1],-1,0,blank,hits);
                    result=hits.GetRange(0,Math.Min(3,hits.Count));break;
                case "citation":
                    var lesson=Call(book,"Lesson",int.Parse(t[1]));
                    if(t[2]!="idea"&&t[2]!="example")throw new ArgumentException();
                    result=Call(T("InquiryCitation"),"Matches",Get(lesson,t[2]),t[3]);break;
                case "run":
                    string code=t[1]; var p=map[code];
                    var a=Call(T("CaseStudy"),"Run",code,"A");
                    var b=Call(T("CaseStudy"),"Run",code,t[2]);
                    if(b==null)break;
                    object[] inputs={p,a,b,null};
                    string change=(string)Call(T("CaseStudy"),"Compare",inputs);
                    result=new {change,comparison=inputs[3],observationA=Get(a,"Facts"),observationB=Get(b,"Facts"),
                        valueA=Get(a,"Value"),valueB=Get(b,"Value"),unit=Get(a,"Unit")};break;
                case "new":
                    var profile=map[t[1]];
                    string[] variants=Array.ConvertAll("ABDEFGHI".Substring(1,((Array)Get(profile,"variants")).Length-1).ToCharArray(),c=>c.ToString());
                    tools=Create("InquiryTools",t[2],Get(profile,"profileId"),(int)Get(profile,"revision"),t[3],variants);
                    result=true;break;
                case "offer":result=Call(tools,"Offer",Parse("InquiryReply",t[1]));break;
                case "confirm":result=Call(tools,"Confirm",t[1]);break;
                case "compare":result=Call(tools,"Compare",Parse("InquiryReply",t[1]));break;
                case "explain":result=Call(tools,"Explain",Parse("InquiryReply",t[1]),t[2]);break;
                case "stop":return;
                default:throw new ArgumentException();
            }
            Console.WriteLine(json.Serialize(result));
        }
    }
}
