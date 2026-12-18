using System;
using WorldTree;
class Domain {
    static void Check(bool ok){if(!ok)throw new Exception("domain invariant");}
    static void Main(){
        Words.Run();
        var permutations=new System.Collections.Generic.HashSet<int>();
        int[] starts=new int[7];
        for(int seed=0;seed<128;seed++)
        {
            var playlist=new ScoreBag(seed);
            int prev=0,views=0,order=0;
            for(int i=0;i<600;i++)
            {
                int song=playlist.Draw();
                Check(song>=1&&song<=6&&prev!=song);
                prev=song;
                views|=1<<song;
                order=order*10+song;
                if(i%6==0)starts[song]++;
                if(i%6==5){
                    Check(views==126);
                    permutations.Add(order);
                    views=order=0;
                }
            }
        }
        Check(permutations.Count==720);
        for(int i=1;i<=6;i++)Check(starts[i]>0);
        Console.WriteLine("shuffle bags 12800, 76800 draws, 720 orders, starts "+
                          string.Join(",",Array.ConvertAll(starts,x=>x.ToString()),1,6));
        const string paragraph="水が落ちると位置エネルギーが減る。残りは熱などに回る。";
        const string quote="『水が落ちると位置エネルギーが減る』";
        const string focus=quote+"の「位置エネルギー」に注目しよう。";
        Check(InquiryCitation.Matches(paragraph,quote)&&!InquiryCitation.Generated(quote));
        Check(InquiryCitation.Matches(paragraph,focus)&&InquiryCitation.Generated(focus));
        Check(!InquiryCitation.Matches(null,focus));
        Check(!InquiryCitation.Matches("別の章を開こう。",focus));
        foreach(var bad in new[]{"",null,quote+"の","水が落ちると位置エネルギーが減る。",
            "『水が落ちると位置エネルギー』","『落ちると位置エネルギーが減る』",
            "『水が落ちると位置エネルギーが増える』",quote+"の「熱量」に注目しよう。",
            quote+"の「99」に注目しよう。",quote+"の「ネルギー」に注目しよう。",focus+"答えは2。",quote+"の『位置』"})
            Check(!InquiryCitation.Matches(paragraph,bad));
        Console.WriteLine("selected and generated citations checked against original paragraph");
        ToolChecks.Run();
        CheckPack1.Run();
        CheckPack2.Run();
        CheckPack3.Run();
        CheckPack4.Run();
        CheckPack5.Run();
        CheckPack6.Run();
        CheckPack7.Run();
        int n=0;
        foreach(double x in new[]{2,4,6})foreach(double h in new[]{1.5,3,4.5})foreach(double e in new[]{0,50,75,100}){
            Check(WheelModel.Try(x,h,e,out double p,out double q,out double r));
            decimal input=10m*(decimal)h*(decimal)x;
            Check(p==(double)input && q==(double)(input*(decimal)e/100m)&&r==p-q && q>=0&&r>=0);n++;
        }
        foreach(double x in new[]{double.NaN,double.PositiveInfinity,-1,11,4.1})
            Check(!WheelModel.Try(x,3,75,out _,out _,out _));
        foreach(var a in new[]{0,1})foreach(var b in new[]{0,1})foreach(var c in new[]{0,1,2}){
            var d=new InquiryDuel("inq.1.3.v1","a",a,b,new[]{c});
            Check(!d.Suggest("both","wrong")&&d.Suggest("both","confirm")&&!d.Suggest("both","confirm"));
            Check(!d.Complete&&!d.SealA&&!d.SealB&&!d.Transfer(c));
            Check(!d.Choose(1,1-b)&&d.Choose(1,b)&&!d.Choose(1,b)&&d.Choose(0,a));
            Check(!d.Transfer((c+1)%3)&&d.Transfer(c)&&!d.Transfer(c)&&d.Complete);
            var t=new InquiryDuel("p","b",a,b,new[]{c});
            t.Cancel();Check(!t.Choose(0,a)&&!t.Transfer(c)&&!t.Complete);
        }
        var s=new InquirySession();var profile=new InquiryProfile{profileId="inq.2.10.v1",revision=1};
        var q1=new InquiryRequest{feature="04",step="clip",frameId="f1"};
        s.Start(q1,profile,4);
        var z=new InquiryReply{v=1,sessionId=s.Id,requestId=q1.requestId,requestRevision=q1.requestRevision,
            feature="04",step="clip",frameId="f1",profileId=profile.profileId,profileRevision=1};
        Check(!s.Consume(z,5));s.ClearRequest();Check(!s.Consume(z,1));
        s.Start(q1,profile,10);Check(!s.Consume(z,1));
        z.requestRevision=q1.requestRevision;z.requestId=q1.requestId;
        z.frameId="f2";Check(!s.Consume(z,1));z.frameId="f1";
        z.profileId="inq.2.1.v1";Check(!s.Consume(z,1));z.profileId=profile.profileId;
        Check(s.Consume(z,1)&&!s.Consume(z,1));
        Console.WriteLine("wheel "+n+"/36, invalid domains 5, card permutations 12, replay/timeout/frame/profile checks OK");
    }
}
