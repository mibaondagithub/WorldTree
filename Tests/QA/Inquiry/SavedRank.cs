// Independent observer operating on the installed player's assembly. Questions
// arrive over stdin; never print a question, an answer, a hint or model prose.
using System;
using System.IO;
using System.Reflection;
using System.Web.Script.Serialization;
class SavedRank
{
    static void Main(string[] args)
    {
        var assembly=Assembly.LoadFrom(args[0]);
        var json=new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=40};
        var book=json.Deserialize(File.ReadAllText(args[1]),assembly.GetType("WorldTree.Canopy",true));
        var type=assembly.GetType("WorldTree.InquiryWords",true);
        var words=json.Deserialize(File.ReadAllText(args[2]),type);
        if(!(bool)type.GetMethod("Valid").Invoke(words,new object[]{args[3]}))throw new ArgumentException("book");
        var find=type.GetMethod("Search");
        string s;
        while((s=Console.ReadLine())!=null)
            Console.WriteLine(json.Serialize(find.Invoke(words,new object[]{book,s})));
    }
}
