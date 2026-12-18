// Test only the local review page. Use a private WebKit process and muted audio.
import Foundation
import AppKit
import WebKit

@MainActor final class Gallery: NSObject, WKNavigationDelegate {
    let file: URL
    let panel: NSPanel
    let view: WKWebView

    init(_ url: URL) {
        file = url
        let c = WKWebViewConfiguration()
        c.websiteDataStore = .nonPersistent()
        c.mediaTypesRequiringUserActionForPlayback = []
        let rect = NSRect(x:0,y:0,width:1194,height:834)
        panel = NSPanel(contentRect:rect,styleMask:[.borderless,.nonactivatingPanel],backing:.buffered,defer:false)
        view = WKWebView(frame:rect,configuration:c)
        super.init()
        panel.contentView = view
        view.navigationDelegate = self
    }
    func start() {
        panel.orderBack(nil)
        view.loadFileURL(file,allowingReadAccessTo:file.deletingLastPathComponent())
    }
    func webView(_ webView: WKWebView, decidePolicyFor action: WKNavigationAction,
                 decisionHandler: @escaping @MainActor (WKNavigationActionPolicy) -> Void) {
        decisionHandler(action.request.url == file ? .allow : .cancel)
    }
    func webView(_ webView: WKWebView, didFailProvisionalNavigation nav: WKNavigation!, withError error: Error) {
        print(error.localizedDescription)
        exit(3)
    }
    func run(_ js: String) async throws {
        let value = try await view.callAsyncJavaScript(js,arguments:[:],in:nil,contentWorld:.page)
        guard (value as? String) == "ok" else {print("Gallery check failed",value ?? "-");exit(5)}
    }
    func capture(_ name:String) async throws {
        let image = try await view.takeSnapshot(configuration:nil)
        guard let data = image.tiffRepresentation,
              let png = NSBitmapImageRep(data:data)?.representation(using:.png,properties:[:]) else {exit(6)}
        let path = file.deletingLastPathComponent().appendingPathComponent("Evidence/review-"+name+".png")
        try png.write(to:path,options:.withoutOverwriting)
    }
    func webView(_ sender: WKWebView, didFinish navigation: WKNavigation!) {
        guard sender.url == file else { exit(4) }
        Task { @MainActor in
            do {
                try await run(#"""
                const get=id=>document.getElementById(id);
                const items=JSON.parse(get('payload').textContent).fields;
                if(location.protocol!=='file:'||items.length!==42||get('field').value!=='1.3')return 'file';
                if(get('field').length!==42||get('group').length!==7)return 'choices';
                for(const g of get('group').options){
                    get('group').value=g.value;get('group').onchange();
                    const target=items.filter(f=>g.value==='*'||String(f.group)===g.value);
                    if(!target.length || target.length!==get('field').length)return 'group '+g.value;
                    const original=get('field').value;
                    get('next').click();get('prev').click();
                    if(get('field').value!==original)return 'cycle';
                }
                get('group').value='*';get('group').onchange();
                const chooseOne=id=>{get('field').value=id;get('field').onchange()};
                get('checks').open=true;
                for(const f of items){
                    chooseOne(f.code);
                    if(get('field').value!==f.code||get('title').textContent!==f.title||
                       get('marks').rows.length!==4||get('detailsList').children.length!==7)return 'table '+f.code;
                    if(document.querySelectorAll('#marks a').length!==4)return 'receipts';
                    for(let i=0;i<9;i++){
                        document.querySelector('[data-step="'+i+'"]').click();
                        if(i<8){
                            const el=get('picture');
                            await el.decode();
                            if(!el.offsetWidth||el.naturalWidth!==1194||el.naturalHeight!==834||
                               el.getAttribute('src')!==f.views[i]||get('original').href!==el.src)return 'image '+f.code+'/'+i;
                        }else if(!get('source').offsetWidth||!f.ranks.length||!f.excerpt||
                            get('source').querySelector('mark').textContent!==f.quote||
                            !get('source').textContent.includes(f.idea)||!get('source').textContent.includes(f.example)||
                            (f.note&&!get('source').textContent.includes(f.note))||
                            !get('source').textContent.includes(f.excerpt))return 'text '+f.code;
                        if(document.documentElement.scrollWidth>innerWidth+1)return 'layout '+f.code;
                    }
                    if(f.tablet){
                        get('usePad').click();
                        if(get('stepsPad').hidden||!get('stepsMac').hidden||
                           !get('marks').textContent.includes('미지원')||get('detailsList').children.length!==0)return 'platform';
                        for(let n=0;n<4;n++){
                            document.querySelector('[data-touch="'+n+'"]').click();
                            const el=get('picture');
                            await el.decode();
                            if(!el.offsetWidth||el.naturalWidth!==1194||el.naturalHeight!==834||
                               el.getAttribute('src')!==f.tablet[n]||get('original').href!==el.src)return 'touch '+f.code+'/'+n;
                        }
                        get('useMac').click();
                        if(get('stepsMac').hidden||!get('stepsPad').hidden)return 'switch back';
                    }
                    get('related').open=true;
                    if(!get('neighbor').textContent.includes(f.other)||!get('reading').textContent.includes(f.otherIdea)||
                       !get('reading').textContent.includes(f.otherExample)||!get('follow').textContent.includes(f.otherField))
                       return 'adjacent lesson '+f.code;
                    get('follow').click();
                    if(get('field').value!==f.link.split('/')[0]||get('related').open)return 'link '+f.code;
                }
                get('checks').open=false;
                chooseOne('1.3');window.scrollTo(0,0);
                await get('picture').decode();return 'ok';
                """#)
                try await capture("desk")
                print("WebKit 42 fields, 336 Mac images, 42 references, links and available simulator images OK")
                try await run(#"""
                const get=id=>document.getElementById(id);
                const tab=id=>document.querySelector('[data-view="'+id+'"]').click();
                const wait=ms=>new Promise(ok=>setTimeout(ok,ms));
                tab('music');
                const rows=get('playlist').children,a=get('sound');
                if(rows.length!==7||get('music').hidden)return 'playlist';
                a.muted=true;
                for(const index of [3,6,0,5,2,4,1]){
                    rows[index].click();
                    let ok=false;
                    for(let k=0;k<100;k++){
                        await wait(45);
                        const pos=a.currentTime-6*index;
                        if(!a.seeking&&!a.paused&&pos>=0&&pos<1&&rows[index].ariaPressed==='true'){ok=true;break}
                    }
                    if(!ok)return 'audio '+index+' '+a.currentTime+' '+a.readyState;
                }
                if(Math.abs(a.duration-42)>.15)return 'audio length';
                tab('movie');
                if(!a.paused||get('movie').hidden)return 'switch';
                const v=get('movieFile'),films=JSON.parse(get('payload').textContent).movies;
                v.muted=true;
                if(!films.length||films.length!==get('editions').children.length)return 'movie count';
                for(let i=0;i<films.length;i++){
                    get('editions').children[i].click();
                    if(!v.paused||!v.src.endsWith('/'+films[i].file))return 'movie switch';
                    const shots=get('chapters').children;
                    if(shots.length<9||shots.length!==films[i].chapters.length)return 'chapters';
                    const poster=new Image();poster.src=v.poster;await poster.decode();
                    for(let j=shots.length-1;j>=0;j--){
                        const at=films[i].chapters[j].sec;
                        shots[j].click();
                        let ok=false;
                        for(let k=0;k<95;k++){
                            await wait(45);
                            if(!v.paused&&!v.seeking&&v.videoWidth&&v.readyState>=2&&
                               Math.abs(v.currentTime-at)<1&&shots[j].ariaPressed==='true'){
                               ok=true;break;
                            }
                        }
                        if(!ok)return 'movie '+i+' chapter '+j+' '+v.currentTime+' '+v.readyState;
                    }
                }
                tab('album');
                if(!v.paused)return 'pause';
                return 'ok';
                """#)
                print("Local file playback, 7 audio excerpts, movie switches, posters and all chapters OK")
                for width in [896,390] {
                    panel.setContentSize(.init(width:CGFloat(width),height:790))
                    try await run("""
                    await new Promise(ok=>setTimeout(ok,200));
                    if(innerWidth!==\(width))return 'resize '+innerWidth;
                    for(const v of ['movie','music','album']){
                        document.querySelector('[data-view="'+v+'"]').click();
                        if(document.documentElement.scrollWidth>innerWidth+1)return 'overflow '+v;
                    }
                    for(const btn of document.querySelectorAll('[data-step]')){
                        btn.click();
                        if(document.documentElement.scrollWidth>innerWidth+1)return 'tab overflow '+btn.dataset.step;
                    }
                    document.querySelector('[data-step="0"]').click();await document.getElementById('picture').decode();
                    window.scrollTo(0,0);return 'ok';
                    """)
                    try await capture(String(width))
                }
                print("Review page desktop and narrow layouts OK")
                exit(0)
            } catch {
                let code = (error as NSError)
                print(code.localizedDescription,code.userInfo["WKJavaScriptExceptionMessage"] ?? "")
                exit(7)
            }
        }
    }
}

guard CommandLine.arguments.count==2 else {exit(2)}
let url=URL(fileURLWithPath:CommandLine.arguments[1]).standardizedFileURL
guard url.lastPathComponent=="WorldTree-Inquiry.html",url==url.resolvingSymlinksInPath(),
      FileManager.default.isReadableFile(atPath:url.path) else {exit(2)}
MainActor.assumeIsolated {
    let app=NSApplication.shared
    app.setActivationPolicy(.accessory)
    let gallery=Gallery(url)
    DispatchQueue.main.async {gallery.start()}
    DispatchQueue.main.asyncAfter(deadline:.now()+175){print("Gallery timeout");exit(8)}
    withExtendedLifetime(gallery){app.run()}
}
