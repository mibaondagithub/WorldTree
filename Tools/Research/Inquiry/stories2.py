from stories import *
import solver
def narrative_query(question):
    # A tale may be described through scenes, village oral histories or
    # a storyteller. More specialized questions about manuscripts, editions
    # and alignment retain their own vocabulary and their own place in search.
    if re.search('翻訳|写本|費用|音量|手話|連絡先|電話|映画|漫画|アニメ|ドラマ|映画館|ゲーム|テレビ|問題文|台詞|せりふ|字幕|確率|割合|欠測|目録|校訂',question):
        return False
    narrative=bool(re.search('昔話|民話|物語|おはなし|異伝|伝説|伝承|説話|話|語り|言い伝え|伝え聞|モチーフ|シーン|エピソード|筋書',question))
    spread=bool(re.search('伝わ|広[まが]|受け継|語り継|起源|由来|元の|もと[はの]|本家|どち?ら|どっち|先に|先か|発祥|真似|まね|元祖|最初|出どころ',question))
    relation=bool(re.search('似|共通|重な|一致|同じ|おなじ|比[べ較]|両方|異な|ちがう|違[うい]|照[合ら]',question))
    place=bool(re.search('地域|土地|村|むら|里|集落|東|西|伝播|口承|語り手|聞き手',question))
    scene=bool(re.search('場面|できごと|出来事|筋書|逸話|登場人物|言い回し|ことば|言葉|流れ|話し手|話者|聞き手',question))
    return (narrative and ((relation and (spread or place or scene)) or (spread and (place or scene)) or
        re.search('語り手|民話|昔話|伝説|説話|異伝|伝承|モチーフ|言い伝え|筋書|物語|聞き手',question) and (relation or scene or place or spread))) or (scene and spread and (place or relation))
q0=solver.query_text
def test(prefix,show=False):
    def current(text):
        return (prefix+'　'+text) if narrative_query(text) else q0(text)
    solver.query_text=current
    simulate(lambda x:x,{},show=show)
for j,p in enumerate(['昔話では、同じ筋の物語にあるモチーフと各地の語りの違いを比べる。','民話と昔話　異伝　語り手と聞き手　モチーフ','説話に共通する場面とモチーフ　村で伝わる昔話の異伝','同じ筋の昔話に出てくる共通の場面が各地に伝わる　異伝　モチーフ']):
    test(p,j==2)
