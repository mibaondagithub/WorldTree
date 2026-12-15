using System;
using System.Collections.Generic;

namespace WorldTree
{
    // Each story visits six distinct disciplines. Either ending is a reasoned
    // choice with consequences. Only the educational questions award points.
    internal sealed class Tale
    {
        public readonly string title,request,finding;
        public readonly string[] endings,choices;
        public readonly int[] fields;
        public Tale(string title,int[] fields,string request,string finding,string a,string afterA,string b,string afterB)
        {
            this.title=title;this.fields=fields;this.request=request;this.finding=finding;
            choices=new[]{a,b};endings=new[]{afterA,afterB};
        }
        public static readonly Tale[] All={
            new Tale("誰が市の鐘を鳴らす？",new[]{29,31,32,33,39,35},
                "夕市の鐘を一度だけ鳴らせる。職人は早い開市を、川向こうの客は遅い開市を望んだ。宵猫がくわえてきた投票用紙は、どちらも同じ枚数だ。",
                "広場で聞いた声には、時刻が合わず来られなかった人の声が入っていない。決め方も一緒に町へ伝えよう。",
                "週ごとに時刻を交替","白い旗の日は早く、赤い旗の日は遅く。両岸の顔ぶれが変わった。初めて来た人には、旗の読み方を伝える役が要る。",
                "遅い時刻にそろえる","船の客が増えた。日没前に帰る職人は小さな見本を店先に置き、翌朝の注文を受けることにした。"),
            new Tale("雨を渡す七つの橋",new[]{4,7,13,20,23,34},
                "長雨の朝、白鹿が地図を運んできた。丘の家から広場までは近く見えるのに、谷を沿って歩くと半日もかかるという。",
                "橋で距離が縮まると、これまで別の広場を使っていた人も集まってくる。歩く時間と場所の混み方を一緒に見よう。",
                "丘から直通の道","丘の子が朝市に間に合った。人が集まる広場には席が足りず、雨宿りできる第二の場所を探すことになった。",
                "小さな広場を分ける","両岸で雨宿りができるようになった。今度は二つの広場で別々に決めた行事の日をそろえる仕事が生まれた。"),
            new Tale("影絵の踊り子",new[]{1,8,9,17,18,40},
                "からくりの踊り子が、拍手より一足早くおじぎをする。細工師の朱里は幕の裏から、もう一度だけ鐘を聞かせてほしいと言った。",
                "同じ合図でも、数える人、聞き取る人、腕を動かす仕掛けがいる。どこで拍がずれたか分からないまま、最終幕が始まる。",
                "刻みを見せる","舞台の縁に小さな光が並んだ。合図が見える客は、歯車の一歯が進む前に息を合わせた。踊り子の秘密も少しだけ見えた。",
                "客の拍に応える","朱里が客席の手拍子をまねた。速さが変わるたびに踊り子は半拍待った。その間が一番の見せ場になった。"),
            new Tale("最後のりんご箱",new[]{10,14,15,26,27,24},
                "収穫祭の朝、実りの蔵に一箱だけりんごが残った。牧丘からは乳の瓶、谷からは空の容器が次々と届く。稲守の稔が君に行き先を尋ねた。",
                "重さも容器も、どこからどこまで数えるかで帳面が変わる。祭りの後にだれが箱を運ぶかも決めておこう。",
                "谷の食堂に集める","一つの食卓から香りが広がった。箱の数は合わせやすい。遠い牧丘の人が帰る前に、空瓶をまとめる時間をつくった。",
                "集落を巡って分ける","旅の荷車が各家の窓で止まった。出歩けなかった人も食べられた。夕方、箱を戻す順番を子どもたちが地図に描いた。"),
            new Tale("星砂の七色",new[]{0,2,3,6,11,16},
                "夜空に光が一筋。工房の窓を通すと二つに分かれた。星が二つなのか、窓がそう見せるのか。白鹿は砂の上に観測の印を残した。",
                "一つの見え方を再現できる説明は一つとは限らない。二つの説明が違う予測をする条件を決めて、次の夜に備えよう。",
                "同じ星を別の窓から","隣の塔の記録が届いた。星の位置は同じでも、色の帯の間隔は違った。窓の性質を比べるための新しい頁が開いた。",
                "同じ窓で別の星を","明るさの違う三つの星にも同じ間隔の帯が見えた。塔の子は窓に由来する説の横に小さな星を描いた。"),
            new Tale("海辺の白い手紙",new[]{12,19,21,22,28,30},
                "月兎の凪が声を集めた冊子を持ってきた。読める人を増やしたい。でも、語り手が読んでほしいと思ったのは、だれだったのだろう。",
                "分かりやすく書き直すと大切な細部が消えることもある。本人が許した範囲を確かめ、選べる伝え方を考えよう。",
                "声の順序を残す","語り手が選んだ言葉を残し、欄外に短い説明を添えた。読み終えるまで少し長くなったが、迷ったところを一緒に話せた。",
                "図と要約を添える","語り手が確かめた要約を先に置いた。入口が広くなった。省いた場面が気になる人には、許された範囲の原文を案内した。"),
            new Tale("鹿の名をなくした森",new[]{5,25,36,37,38,41},
                "森の石碑には鹿の足跡だけがある。古い歌と村の物語はそれぞれ違う名で鹿を呼ぶ。紫燕の詩は、空いた一行に何を書くか考えている。",
                "足跡から語れること、歌が伝えること、今の村が大切にすることは少しずつ違う。由来を残しながら一行を贈ろう。",
                "二つの名を刻む","歌の名と村の名が並んだ。次の旅人はどちらが先かを尋ね、詩はそれぞれの語り手の記録を開いた。",
                "名の欄を空けておく","余白には月明かりが落ちた。隣の小箱に由来の異なる歌と語りを収めた。新しい名が届くたび、小箱は厚くなる。")
        };
        public static int Index(int field)
        {
            for(int i=0;i<All.Length;i++)if(Array.IndexOf(All[i].fields,field)>=0)return i;
            throw new InvalidOperationException("Missing story "+field);
        }
        public int Lights(BranchBook book)
        {
            int lit=0;
            foreach(int f in fields)if(book.Total(f)>0)lit++;
            return lit;
        }
        public static void Validate()
        {
            var seen=new HashSet<int>();
            foreach(var t in All)
            {
                if(t.fields.Length!=6)throw new InvalidOperationException(t.title);
                foreach(int f in t.fields)if((uint)f>=42||!seen.Add(f))throw new InvalidOperationException("Bad story "+f);
            }
            if(seen.Count!=42)throw new InvalidOperationException("Story coverage");
        }
    }
}
