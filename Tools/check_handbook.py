#!/usr/bin/env python3
"""Read back every local handbook page, including link targets and answer positions."""
import argparse
from pathlib import Path
import re
import unicodedata
import fitz
from publish_trails import (SHORT,CATALOG,BOOKLET,field_page,fields,heights,KOREAN,PAGES,
                            keys,valley,workshops,tales,digest,TITLE)

def tight(s):
    return re.sub(r'\s','',unicodedata.normalize('NFKC',s))

def need(ok,*labels):
    if not ok:raise ValueError(labels)

class Check:
    def __init__(self,path,count):
        self.doc=fitz.open(path)
        need(len(self.doc)==count and TITLE in self.doc.metadata['title'],path,len(self.doc))
        self.strings=[];self.internal=[];self.external=[]
        for page in self.doc:
            t=page.get_text()
            self.strings.append(tight(t))
            require=(page.number+1,TITLE)
            need(t.strip() and '\ufffd' not in t and tight(TITLE) in tight(t),require)
            boxes=page.get_text('blocks',flags=fitz.TEXT_PRESERVE_WHITESPACE)
            for x,y,r,b,part,*_ in boxes:
                need(-1<=x and -1<=y and r<=page.rect.width+.3 and b<=page.rect.height+.3,page.number+1,part[:61],(x,y,r,b))
            local=[];urls=[]
            for link in page.get_links():
                need(page.rect.contains(link['from']),page.number+1,'off-page link')
                if link['kind']==fitz.LINK_NAMED and link.get('view')=='Fit' and str(link.get('page')).isdigit():
                    number=int(link['page'])
                    need(1<=number<=count,page.number+1,'invalid Fit')
                    obj=self.doc.xref_object(link['xref'])
                    ref=int(re.search(r'/Dest\s*\[\s*(\d+)\s+0\s+R',obj)[1])
                    need(ref==self.doc.page_xref(number-1),page.number+1,number,ref)
                    local.append(number)
                elif link['kind']==fitz.LINK_GOTO:
                    need(0<=link['page']<count,page.number+1,'invalid page')
                    local.append(link['page']+1)
                else:
                    need(link['kind']==fitz.LINK_URI and link['uri'].startswith("https://"),link.get('kind'))
                    urls.append(link['uri'])
            self.internal.append(local);self.external.append(urls)
        print(path.name,len(self.doc),'pages',sum(map(len,self.internal)),'internal',
              sum(map(len,self.external)),'external',len(self.doc.get_toc()),'bookmarks')
    def has(self,page,*texts):
        for x in texts:
            need(tight(x) in self.strings[page-1],page,x[:90])
    def goes(self,page,*dests):
        missing=set(dests)-set(self.internal[page-1])
        need(not missing,page,missing)

def main():
    ap=argparse.ArgumentParser()
    ap.add_argument('directory',type=Path)
    a=ap.parse_args().directory
    summary=Check(a/SHORT,1)
    catalog=Check(a/CATALOG,12)
    book=Check(a/BOOKLET,391)
    need(len(catalog.internal[0])==42,'index links')
    for q in range(12):
        k,region,_,prompt,hint,*opts=valley[q]
        catalog.has(12,prompt)
        book.has(4+q//6,prompt,hint,*opts,keys[k][1],'答 '+str(opts.index(keys[k][0])+1))
    quiz=0
    for i,f in enumerate(fields):
        head=field_page(i)
        summary.has(1,KOREAN[i],str(head)+'쪽')
        catalog.has(PAGES[i],KOREAN[i],f['name'],f['place'],workshops[i][0])
        need(catalog.internal[0][i]==PAGES[i],'index',i)
        book.has(head,f['name'],f['place'],f['mystery'],*workshops[i][:3],f['reading']['credit'],f['reading']['why'])
        need(book.external[head-1]==[f['reading']['url']],head,'reading')
        for j,unit in enumerate(f['lessons']):
            n=head+1+j
            catalog.has(PAGES[i],unit['title'])
            book.has(head,unit['title'])
            book.goes(head,n)
            book.goes(2+i//21,head,n)
            book.has(n,heights[j],unit['title'],unit['idea'],unit['example'],unit['link'])
            book.goes(n,head,field_page(unit['destination'])+1+j)
            for k,item in enumerate(unit['quiz']):
                book.has(n,item['prompt'],item['hint'],item['answer'],*item['choices'],str(k+1)+' / '+str(item['key']+1))
                quiz+=1
    for k,(t,ids) in enumerate(tales):
        book.has(384+k,*t)
        book.goes(384+k,*(field_page(i) for i in ids))
    book.has(391,digest)
    need(quiz==1008 and sum(map(len,book.external))==42,'total')
    print('PDF checked 42 fields, 336 lessons and links, 1008+12 questions, all answer positions, 42 workshop intros, 42 reading links, 7 tales.')
if __name__=='__main__':main()
