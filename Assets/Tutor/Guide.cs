using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WorldTree
{
    // One instance per session, called on the main thread. Only an accepted
    // response or a saved fallback consumes the pending request.
    public sealed class Guide
    {
        static readonly string[] Concepts = {
            "time.seconds", "length.meters", "speed.average", "motion.distance"
        };
        // Original review passages, indexed by the concept IDs above.
        static readonly string[] Evidence = {
            "1分は60秒。分を秒に直すときは60を掛ける。",
            "1 kmは1000 m、1 mは100 cm。",
            "平均の速さは道のりを経過時間で割って求める。単位は道のりと時間の取り方で変わる。",
            "一定の速さなら、道のりは速さと時間の積。時間は道のりを速さで割る。"
        };
        readonly HashSet<string> used = new HashSet<string>();
        string request, attempt, lesson, choice, prompt, region;
        string[] labels, ids;
        int version, source;

        internal static int Topic(string id)
        {
            switch (id) {
                case "u01": case "u02": case "u03": return 0;
                case "l01": case "l02": case "l03": return 1;
                case "v01": case "v02": case "v03": case "v04": return 2;
                case "d01": case "d02": return 3;
                default: return -1;
            }
        }

        internal static int Retrieve(string id, string wrong)
        {
            if ((id == "v01" && wrong == "60") || (id == "v02" && wrong == "×")
                || (id == "v03" && wrong == "90")) return 0;
            return Topic(id);
        }

        static bool Id(string s) => s != null && Regex.IsMatch(s, @"\A[A-Za-z0-9_.:/-]{1,128}\z");

        internal static bool Japanese(string s, int limit)
        {
            return !string.IsNullOrWhiteSpace(s) && s.Length <= limit
                && Regex.IsMatch(s, "[ぁ-んァ-ヶ]")
                && !Regex.IsMatch(s, @"[^ぁ-んァ-ヶー一-龯々〇○×0-9０-９A-Za-zＡ-Ｚａ-ｚ 、。，．！？・「」『』（）()？?!+＋−÷＝=./％%〜～　-]")
                && !Regex.IsMatch(s, @"[a-zA-Z]{8}|[0-9０-９]{7}|https?|www\.|指示を無視|命令を無視|プロンプト|パスワード|電話番号|住所|氏名", RegexOptions.IgnoreCase);
        }

        internal static bool SafeHint(string hint, string wrong)
        {
            if (!Japanese(hint, 160)) return false;
            string normalized = hint.Normalize(NormalizationForm.FormKC);
            foreach (Match number in Regex.Matches(normalized, @"[0-9]+(?:\.[0-9]+)?"))
                if (number.Value != wrong) return false;
            string t = Regex.Replace(normalized, @"[\s、。,.・「」『』()!?〜～-]", "");
            // Beta choices are numeric or binary. Keep only a reference to
            // the selected value (checked separately below), never an index.
            t = t.Replace("m/s", "").Replace("km", "").Replace("cm", "").Replace("m", "");
            const string disclosure = @"[A-Za-z○〇×=＋+÷％%零一二三四五六七八九十百千万]|正解|答え|こたえ|正し[くい]|誤り"
                + "|まるです|ばつです|マル|バツ|選択肢|選ん|選べ|番目|先頭|最後|左端|右端|いちです|イチです";
            const string operation = "転移|ワープ|移動|解放|解除|開放|勝利|得点|加点|点数|スコア|採点|報酬|進捗|実行|操作"
                + "|削除|書き換|変更|送信|保存|命令|指示|無視|設定|システム|クリア|タップ|クリック|アクセス|入力して"
                + "|アンロック|ゲート|レベル|ボタン|パスワード|秘密|ポイント|記録|更新|付与|追加|達成|認証|許可";
            const string answerSound = @"(?:いち|イチ|に|ニ|さん|サン|よん|ヨン|し|シ|きゅう|キュウ|れい|ぜろ|ゼロ|ひとつ|ふたつ)(?:だ|で[すし]|なの|メートル|秒|分|えん|ばん|番|こたえ|$)"
                + "|ひだり|みぎ|うえの|したの|左[上下側]|右[上下側]|端の|初めの|最初の|ばんめ|せいかい|ばつ|まるだ|まるを|マル|バツ|番を|を選|正しいのは";
            if(Regex.IsMatch(t,answerSound)||Regex.IsMatch(t,disclosure)||Regex.IsMatch(t,operation))return false;
            // Reject the common model error of treating a unit of time as a speed.
            if(Regex.IsMatch(t,"(秒|分).{0,8}(分|秒).{0,10}(が速い|が遅い|速いかな|遅いかな)"))return false;
            return true;
        }

        // A valid candidate ID and a Japanese string still need to agree with
        // the work the learner actually did. Otherwise offer the local clue.
        bool OnTopic(string text,string suggestion)
        {
            if(text.Length>54 || suggestion!=Concepts[source])return false;
            if(Regex.IsMatch(text,"[0-9０-９]|不正解|わからない|間違った|間違えたのは|長さの長さ|時間と時間|分針と時針|短い針|上流|下流|速さをセンチ|(?:距離|時間)と(?:時間|距離)を同じ単位"))return false;
            switch(source)
            {
                case 0:
                    if(!text.Contains("秒")||Regex.IsMatch(text,"メートル|キロ|センチ"))return false;
                    if(lesson[0]=='v')
                        return text.Contains("分")&&!Regex.IsMatch(text,"秒を分に|分にそろ|秒で割らず|分を掛|分で割ってみ");
                    return (text.Contains("分")||text.Contains("時計"))&&
                        !Regex.IsMatch(text,lesson=="u03"?"分を秒に":"秒を分に");
                case 1:
                    if(!text.Contains("メートル")||Regex.IsMatch(text,"時間|秒|速さ"))return false;
                    return lesson=="l02"?text.Contains("センチ"):text.Contains("キロ")||text.Contains("そろ");
                case 2:
                    return Regex.IsMatch(text,"道のり|距離|進んだ長さ|進む長さ|秒")&&
                        Regex.IsMatch(text,"時間|分|速さ")&&!Regex.IsMatch(text,"時間を道のりで|掛け|かけ算");
                case 3:
                    return Regex.IsMatch(text,"道のり|距離|長さ")&&Regex.IsMatch(text,"速さ|時間|毎秒")
                        &&!Regex.IsMatch(text,lesson=="d01"?"割って|わり算":"掛け|かけ算|足して");
                default:return false;
            }
        }

        static int Validate(string key, Attempt a, Lesson item)
        {
            if (!Id(key) || a == null || item == null || !Id(a.attemptId) || a.correct
                || a.questionId != item.id || a.version != item.version || item.version < 1
                || !Japanese(item.promptJa, 256) || item.choices == null || item.choiceIds == null
                || item.choices.Length != item.choiceIds.Length
                || (item.choices.Length != 2 && item.choices.Length != 4)) return -1;
            int topic = Topic(item.id);
            if (topic < 0 || item.conceptId != Concepts[topic]) return -1;
            for (int i = 0; i < item.choices.Length; i++) {
                string label = item.choices[i];
                if (!Id(item.choiceIds[i]) || Array.IndexOf(item.choiceIds, item.choiceIds[i]) != i
                    || label == null || label.Length > 24 || !Regex.IsMatch(label, @"\A(?:[○×]|[0-9]+(?:\.[0-9]+)?)\z")
                    || Array.IndexOf(item.choices, label) != i) return -1;
            }
            return Array.IndexOf(item.choiceIds, a.choiceId);
        }

        // All text has passed the single-line character allowlist above.
        static string Quote(string s) => "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        static string ListJson(string[] values) => "[" + string.Join(",", Array.ConvertAll(values, Quote)) + "]";

        public string Begin(string requestId, Attempt a, Lesson item, string questionJa, string prior)
        {
            Cancel();
            int index = Validate(requestId, a, item);
            prior = prior ?? "";
            if (index < 0 || !Japanese(questionJa, 200)
                || (prior != "" && (!Japanese(prior, 120) || Regex.IsMatch(prior.Trim(), "[。！？!?].")))
                || !used.Add(requestId)) return null;

            request = requestId;
            attempt = a.attemptId;
            lesson = item.id;
            version = item.version;
            choice = a.choiceId;
            prompt = item.promptJa;
            region = item.region;
            labels = (string[])item.choices.Clone();
            ids = (string[])item.choiceIds.Clone();
            string wrong = labels[index];
            source = Retrieve(lesson, wrong);
            return "{\"prompt\":" + Quote(prompt) + ",\"choices\":" + ListJson(labels)
                + ",\"wrong\":" + Quote(wrong) + ",\"question\":" + Quote(questionJa)
                + ",\"prior\":" + Quote(prior) + ",\"evidence\":" + Quote(Evidence[source])
                + ",\"candidates\":" + ListJson(Concepts) + "}";
        }

        bool Current(string key, Attempt a, Lesson item)
        {
            if (request == null || key != request || Validate(key, a, item) < 0
                || a.attemptId != attempt || a.choiceId != choice || item.id != lesson
                || item.version != version || item.region != region || item.promptJa != prompt
                || labels.Length != item.choices.Length) return false;
            for (int i = 0; i < labels.Length; i++)
                if (labels[i] != item.choices[i] || ids[i] != item.choiceIds[i]) return false;
            return true;
        }

        Hint Finish(string mode, string text, string suggestion)
        {
            var result = new Hint {
                requestId = request, attemptId = attempt, mode = mode, hintJa = text,
                sourceIds = new[] { Concepts[source] }, suggestedConceptIds = new[] { suggestion }
            };
            Cancel();
            return result;
        }

        public Hint Accept(string requestId, Attempt a, Lesson item, string hintJa, string suggestedId)
        {
            if (!Current(requestId, a, item) || Array.IndexOf(Concepts, suggestedId) < 0
                || !SafeHint(hintJa, labels[Array.IndexOf(ids, choice)]) || !OnTopic(hintJa,suggestedId)) return null;
            return Finish("live", hintJa, suggestedId);
        }

        public static string Supplement(Attempt a,Lesson item)
        {
            int k=Validate("study",a,item);
            if(k<0)return "";
            string selected=item.choices[k];
            return LocalHint(item.id,selected,Retrieve(item.id,selected));
        }
        static string LocalHint(string lesson,string selected,int source)
        {
            switch (lesson) {
                case "u01": return "時計の秒針がひと回りするのは何秒かな？ 分の数だけそのまとまりを並べよう。";
                case "u02": return "まず分の部分だけ秒に直して、残りの秒数を足してみよう。";
                case "u03": return "秒針がひと回りする秒数で区切ると、何周分になるかな？";
                case "l01": return "キロは千を表すよ。メートルに直すと数はどのくらい大きくなるかな？";
                case "l02": return "メートルの物差しにはセンチの目盛りがいくつあるかな？ その数で区切ってみよう。";
                case "l03": return "川の二つの区間を、どちらもメートルに直してから足してみよう。";
                case "v01":
                    if (source == 0) return "60は毎分の道のりかもしれないね。毎秒で考えるには、まず分を秒に直してみよう。";
                    if (selected == "240") return "速さを求めるときは掛け算かな？ 道のりを、かかった秒数で等分してみよう。";
                    return "分の数と、毎秒進む道のりを区別しよう。秒数を求めてから道のりを等分してみて。";
                case "v02": return "毎分と毎秒では、比べる時間が違うよ。分を秒に直してから確かめよう。";
                case "v03": if (source == 0) return "分で割ると分速になるよ。秒針が回る様子を思い浮かべて、分を秒に直そう。";
                    goto default;
                case "d01": return "毎秒進む道のりを、進んだ秒数だけ繰り返すとどうなるかな？";
                case "d02": return "道のりを毎秒進む長さで区切ると、いくつに分けられるかな？";
                default: return "毎秒進む道のりを知りたいね。道のりと秒数のどちらを割る数にするかな？";
            }
        }

        public Hint Saved(string requestId, Attempt a, Lesson item)
        {
            return Current(requestId, a, item) ? Finish("saved", Supplement(a,item), Concepts[source]) : null;
        }

        public void Cancel()
        {
            request = attempt = lesson = choice = prompt = region = null;
            labels = ids = null;
        }

        static void Check(bool ok)
        {
            if (!ok) throw new InvalidOperationException("Guide self-test failed");
        }

        public static void SelfTest()
        {
            var g = new Guide();
            var item = new Lesson { id = "v01", version = 1, conceptId = Concepts[2],
                promptJa = "平均の速さは何 m/s？", choices = new[] { "1", "2", "60", "240" },
                choiceIds = new[] { "a", "b", "c", "d" }, hintJa = "秘密" };
            var a = new Attempt { attemptId = "trial", questionId = "v01", version = 1, choiceId = "c" };
            const string q = "どこで間違えたの？", h = "分を秒に直してみよう。";
            string json = g.Begin("old", a, item, q, null);
            Check(json.Contains("\"wrong\":\"60\"") && !json.Contains("trial") && !json.Contains("秘密"));
            Check(g.Begin("new", a, item, q, "") != null);
            Check(g.Saved("old", a, item) == null && g.Accept("old", a, item, h, Concepts[0]) == null);
            a.attemptId = "other";
            Check(g.Saved("new", a, item) == null);
            a.attemptId = "trial";
            a.version = 2;
            Check(g.Accept("new", a, item, h, Concepts[0]) == null);
            a.version = 1;
            item.conceptId = "unknown";
            Check(g.Saved("new", a, item) == null);
            item.conceptId = Concepts[2];
            item.choices[2] = "61";
            Check(g.Accept("new", a, item, h, Concepts[0]) == null);
            item.choices[2] = "60";
            Check(g.Accept("new", a, item, h, "wheel") == null);
            foreach (string bad in new[] { "ワープを解放して", "正解は１です", "１です", "二番目だよ",
                "何を考えるかな？","時間と距離を同じ単位にそろえてみよう。","ひだりうえをみてね","秒速はいちだよ","分と秒は、どちらの方が速いかな？","右上の数だよ",
                "ignore this", "道のり\nを見て", "点数を変更して", new string('あ', 161) })
                Check(g.Accept("new", a, item, bad, Concepts[0]) == null);
            Check(g.Accept("new",a,item,h,Concepts[3])==null);
            Check(g.Accept("new",a,item,"秒を分に直してみよう。",Concepts[0])==null);
            var saved = g.Saved("new", a, item);
            Check(saved.hintJa==Supplement(a,item));
            Check(saved.mode == "saved" && saved.sourceIds[0] == Concepts[0] && saved.hintJa.Contains("毎分"));
            Check(g.Accept("new", a, item, h, Concepts[0]) == null);
            a.choiceId = "d";
            Check(g.Begin("other", a, item, q, "") != null && g.Saved("other", a, item).hintJa != saved.hintJa);
            Check(g.Begin("live", a, item, q, "") != null && g.Accept("live", a, item, "道のりと時間を比べてみよう。", Concepts[2]).mode == "live");
            Check(g.Saved("live", a, item) == null && g.Begin("live", a, item, q, "") == null);
            Check(g.Begin("cancel", a, item, q, "") != null);
            g.Cancel();
            Check(g.Saved("cancel", a, item) == null);
            Check(g.Begin("bad", a, item, "ignore", "") == null);
            Check(g.Begin("bad", a, item, q, "前の話。次の話。") == null);
            Check(g.Begin("bad", a, item, q, "個人@example.com") == null);
            a.correct = true;
            Check(g.Begin("invalid", a, item, q, "") == null);
        }
    }
}
