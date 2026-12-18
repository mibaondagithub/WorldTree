using System;
using WorldTree;

static class Words
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("keyword check "+why);}
    public static void Run()
    {
        var rows=new InquiryWords{bookHash="v",readings=new string[336],headwords=new string[336]};
        var book=new Canopy{fields=new Canopy.Trail[42]};
        var queries=new string[336];
        for(int n=0;n<336;n++)
        {
            if(n%8==0)book.fields[n/8]=new Canopy.Trail{lessons=new Canopy.Leaf[8]};
            var t=Console.ReadLine().Split('\t');
            Need(t.Length==6,"input");
            book.fields[n/8].lessons[n%8]=new Canopy.Leaf{
                title=t[0],idea=t[1],example=t[2],link="固有のリンク文章",quiz=null};
            rows.headwords[n]=t[3];
            rows.readings[n]=t[4];
            queries[n]=t[5];
        }
        Need(!rows.Valid("other")&&rows.Valid("v"),"different edition");
        int first=0,top=0;
        for(int n=0;n<336;n++)
        {
            var t=book.Lesson(n);
            var found=rows.Search(book,t.title);
            Need(found.Length>0&&found.Length<=3&&found[0]==n,"title "+n);
            if(queries[n].Length==0)continue;
            found=rows.Search(book,queries[n]);
            int rank=Array.IndexOf(found,n);
            if(rank>=0)top++;
            if(rank==0)first++;
            else Console.WriteLine("Saved words chapter "+n+" rank "+(rank+1)+" results "+String.Join(",",found));
        }
        Console.WriteLine("Keyword search titles 336, exhibition prompts "+first+"/42 first, "+top+"/42 top three");
        Need(top==42,"exhibition prompts");
        foreach(string q in new[]{"","。！？","固有のリンク文章","何がどうなる？","紅茶を飲みたい","電車の時刻表を調べて","ペンギンはどこ","日本の首都を教えて"})
            Need(rows.Search(book,q).Length==0,"unrelated "+q);
        foreach(string q in new[]{"落ちる水から軸の仕事を取り出すには？","水車　軸　仕事","水車のｴﾈﾙｷﾞｰ収支"})
            Need(rows.Search(book,q)[0]==19,"water");
        Need(rows.Search(book,"別のことを選んで手放した価値は？")[0]==233,"opportunity");
        Need(new InquiryWords().Search(book,book.Lesson(19).title)[0]==19,"missing supplement");
    }
}
