using System;

namespace WorldTree
{
    internal static class InquiryCitation
    {
        // Verify the signed book at the point of display, independently of
        // the response producer. A selected quote and a generated focus have
        // different labels. Neither is a free-form answer to the problem.
        static bool Compound(char a,char b)=>a>='一'&&a<='龥'&&b>='一'&&b<='龥'||
            a>='ァ'&&a<='ヶ'&&b>='ァ'&&b<='ヶ';
        const string suffix="」に注目しよう。";
        public static bool Generated(string s)=>!string.IsNullOrEmpty(s)&&s.EndsWith(suffix,StringComparison.Ordinal);
        public static string Label(string s)=>Generated(s)?"AI応答　":"AI選択　";
        public static bool Matches(string paragraph,string s)
        {
            if(string.IsNullOrEmpty(s)||string.IsNullOrEmpty(paragraph)||s.Length>97||s[0]!='『')return false;
            int end=s.IndexOf('』');
            if(end<8||end>52)return false;
            string quote=s.Substring(1,end-1);
            if(quote.IndexOf('。')>=0||quote.IndexOf('『')>=0||
                ("。"+paragraph).IndexOf("。"+quote+"。",StringComparison.Ordinal)<0)return false;
            if(end==s.Length-1)return true;
            int start=end+3,n=s.Length-start-suffix.Length;
            if(!Generated(s)||n<2||n>12||s[end+1]!='の'||s[end+2]!='「')return false;
            string focus=s.Substring(start,n);
            foreach(char c in focus)
                if(!(c>='一'&&c<='龥'||c>='ぁ'&&c<='ん'||c>='ァ'&&c<='ヶ'||c=='々'||c=='ー'))return false;
            for(int i=0;i<=quote.Length-n;i++)
            {
                if(string.CompareOrdinal(quote,i,focus,0,n)!=0)continue;
                if(i>0&&Compound(quote[i-1],quote[i])||
                    i+n<quote.Length&&Compound(quote[i+n-1],quote[i+n]))continue;
                return true;
            }
            return false;
        }
    }
}
