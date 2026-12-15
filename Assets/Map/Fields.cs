using System;

namespace WorldTree
{
    // Original short Japanese labels and illustrative questions keyed to
    // OECD, Frascati Manual 2015, table 2.2, printed p.59. See docs/beta/FIELDS.md.
    // A question is for exploration of the index. It is never a graded lesson.
    internal static class Fields
    {
        internal sealed class Entry
        {
            internal readonly string Code,Name,Example;
            internal readonly int Region;
            internal Entry(string id,string name,string example,int region=-1)
            { Code=id;Name=name;Example=example;Region=region; }
        }
        internal static readonly Entry[][] Index={
          new[]{
            new Entry("1.1","数学","橋の長さと渡る時間から、何が分かるだろう？",6),
            new Entry("1.2","情報・計算機科学","枝から枝への最短経路をどうやって探そう？"),
            new Entry("1.3","物理科学","水車の縁と軸の近くでは、動く速さは同じかな？",7),
            new Entry("1.4","化学","古い銅の水車が青緑色に変わるのはなぜ？"),
            new Entry("1.5","地球・環境科学","山で降った雨はどんな道を通って川に集まるの？"),
            new Entry("1.6","生物科学","花が咲く季節を、植物はどうやって知るのかな？"),
            new Entry("1.7","その他の自然科学","二つの分野にまたがる自然の謎を見つけよう。")},
          new[]{
            new Entry("2.1","土木工学","木の橋に重い荷物が載っても、なぜ支えられるの？"),
            new Entry("2.2","電気・電子・情報工学","水車の回転を電気に変えるには何が必要？"),
            new Entry("2.3","機械工学","歯車を組み合わせると回転はどう変わる？"),
            new Entry("2.4","化学工学","たくさんの水をきれいにする工程をどう組み立てよう？"),
            new Entry("2.5","材料工学","水に強くて軽い橋を作るなら、どんな材料がいいかな？"),
            new Entry("2.6","医工学","歩いているときの心臓の動きを、どう測れるだろう？"),
            new Entry("2.7","環境工学","魚の通り道を残しながら水を引く方法を考えよう。"),
            new Entry("2.8","環境バイオ技術","生き物の力が、川の水質にどう関係するのかな？"),
            new Entry("2.9","産業バイオ技術","身近な製品のどこに生き物の力が生かされている？"),
            new Entry("2.10","ナノテクノロジー","葉の表面の細かな形と、水のはじき方の関係は？"),
            new Entry("2.11","その他の工学・技術","新しい道具を作るとき、いくつの技術がつながる？")},
          new[]{
            new Entry("3.1","基礎医学","坂を上るとき、どんな筋肉を使うのかな？"),
            new Entry("3.2","臨床医学","医師はどんな手がかりを集めて体の状態を考えるの？"),
            new Entry("3.3","健康科学","歩きやすい道が増えると、町の暮らしはどう変わる？"),
            new Entry("3.4","医療バイオ技術","生き物の性質を用いた検査には何があるかな？"),
            new Entry("3.5","その他の医学","体のことを知るために、ほかの学問がどう役立つ？")},
          new[]{
            new Entry("4.1","農学・林学・水産学","川の水は田畑や森、魚を育てる場所をどうつなぐ？"),
            new Entry("4.2","畜産・酪農科学","牧草の育ち方と家畜の暮らしにはどんな関係がある？"),
            new Entry("4.3","獣医学","言葉で伝えられない動物の調子をどう読み取る？"),
            new Entry("4.4","農業バイオ技術","作物が受け継ぐ性質について、何が分かっている？"),
            new Entry("4.5","その他の農学","食卓までの道をたどると、どんな研究に出会う？")},
          new[]{
            new Entry("5.1","心理学・認知科学","同じ道でも帰りの方が短く感じることがあるのはなぜ？"),
            new Entry("5.2","経済学・経営学","橋が架かると、川の両側の市はどう変わるだろう？"),
            new Entry("5.3","教育学","自分で気づけるヒントは、どんな言葉だろう？"),
            new Entry("5.4","社会学","人が集まる広場には、どんなつながりが生まれる？"),
            new Entry("5.5","法学","川の水をみんなで使うとき、どんな決まりがいる？"),
            new Entry("5.6","政治学","新しい橋の場所を決めるとき、誰の声をどう聞こう？"),
            new Entry("5.7","社会・経済地理学","川や坂の位置と集落の形に、どんな関係がある？"),
            new Entry("5.8","メディア・伝達研究","同じ景色でも絵と文章で伝わり方はどう変わる？"),
            new Entry("5.9","その他の社会科学","旅で出会う人々の暮らしを、どんな視点から見よう？")},
          new[]{
            new Entry("6.1","歴史学・考古学","石碑に残る刻み目は、昔の暮らしをどう伝える？"),
            new Entry("6.2","言語学・文学","川の音を、違う言葉ではどう表すだろう？"),
            new Entry("6.3","哲学・倫理学・宗教学","知っていると言えるのは、どんなときだろう？"),
            new Entry("6.4","芸術","同じ旋律でも笛とホルンで景色はどう変わる？"),
            new Entry("6.5","その他の人文学","ある土地の物語を、いくつの方法で読み解ける？")}
        };

        internal static void Validate()
        {
            int n=0,regions=0;
            int[] expected={7,11,5,5,9,5};
            if(Index.Length!=Beta.Fields.Length||Index.Length!=expected.Length)
                throw new InvalidOperationException("FORD broad fields");
            for(int k=0;k<expected.Length;k++)
            {
                var branch=Index[k];
                if(branch.Length!=expected[k])throw new InvalidOperationException("FORD count");
                for(int i=0;i<branch.Length;i++)
                {
                    Entry e=branch[i];
                    if(e.Code!=(k+1)+"."+(i+1)||string.IsNullOrEmpty(e.Name)||string.IsNullOrEmpty(e.Example))
                        throw new InvalidOperationException("FORD index");
                    if(e.Region!=(k==0&&i==0?6:k==0&&i==2?7:-1))
                        throw new InvalidOperationException("Region mapping");
                    n++;if(e.Region>=0)regions++;
                }
            }
            if(n!=42 || regions!=2)throw new InvalidOperationException("Scope");
        }
    }
}
