"""Only published headings, readings, textbook content and editable exhibition prompts."""
import json
from pathlib import Path
def asset(name):
    return json.loads(Path("Assets/Resources/"+name+".json").read_text())
a=asset("Inquiry")
w=asset("InquiryWords")
prompts={row["anchorLeaf"]:row["promptJa"] for row in a["profiles"]}
assert w["bookHash"]==a["bookHash"]
for f,field in enumerate(asset("Canopy")["fields"]):
    for i,leaf in enumerate(field["lessons"]):
        n=f*8+i
        print(leaf["title"],leaf["idea"],leaf["example"],w["headwords"][n],w["readings"][n],
              prompts.get(field["code"]+"/"+str(i),""),sep="\t")
