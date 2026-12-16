// A local file-open smoke test in the standard macOS WebKit engine.
// The workbook gets access to one file. For presentation tests the caller
// stages only the verified ZIP entries in a fresh temporary directory.
import Foundation
import AppKit
import WebKit

@MainActor final class Book: NSObject, WKNavigationDelegate {
    let source: URL
    let view: WKWebView
    let guide: Bool
    // Offscreen WKWebViews suspend local media loading. Show only the
    // extracted guide in a nonactivating panel, without taking key focus.
    var panel: NSPanel?
    func showGuide() {
        let w = NSPanel(contentRect: NSRect(x:25, y:25, width:900, height:650),
                        styleMask:[.titled,.nonactivatingPanel], backing:.buffered, defer:false)
        w.title = "WorldTree 0.2 · WebKit"
        w.contentView = view
        panel = w
        w.orderFrontRegardless()
    }
    init(_ file: URL, guide: Bool) {
        source = file
        self.guide = guide
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = .nonPersistent()
        view = WKWebView(frame: NSRect(x: 0, y: 0, width: 1194, height: 834), configuration: configuration)
        super.init()
        view.navigationDelegate = self
    }
    func start() {
        if guide { showGuide() }
        view.loadFileURL(source, allowingReadAccessTo: guide ? source.deletingLastPathComponent() : source)
    }
    func webView(_ webView: WKWebView, decidePolicyFor action: WKNavigationAction,
                 decisionHandler: @escaping @MainActor (WKNavigationActionPolicy) -> Void) {
        decisionHandler(action.request.url == source ? .allow : .cancel)
    }
    func webView(_ webView: WKWebView, didFailProvisionalNavigation navigation: WKNavigation!, withError error: Error) {
        print("Navigation failed", (error as NSError).code)
        exit(3)
    }
    func webView(_ webView: WKWebView, didFinish navigation: WKNavigation!) {
        let touch = source.lastPathComponent == "WorldTree-0.2-Touch.html"
        guard let current = webView.url,
              current == source || (touch && current.isFileURL && current.path == source.path && current.query == nil)
        else { exit(4) }
        let test = #"""
        const $ = s => document.querySelector(s);
        const all = s => Array.from(document.querySelectorAll(s));
        if (location.protocol !== 'file:') return 'protocol';
        if (expectTouch) {
            const data=JSON.parse($('#records').textContent);
            if(data.routes.length!==5||Object.keys(data.images).length!==71)return 'routes';
            let count=0,marks=0;
            for(const trail of data.routes){
                for(const step of trail.steps){
                    const img=$('#picture');
                    await img.decode();
                    if(img.dataset.photo!==step.photo || img.naturalWidth<img.naturalHeight*1.3 ||
                       img.naturalWidth<880)return 'landscape '+step.photo;
                    if($('#heading').textContent!==step.label[0])return 'Korean caption';
                    $('#language').click();
                    if($('#heading').textContent!==step.label[1])return 'Japanese caption';
                    $('#language').click();
                    if(step.point){
                        const mark=$('#hot');
                        if(mark.hidden)return 'missing marker';
                        mark.click();marks++;
                    }else $('#next').click();
                    count++;
                }
            }
            if(count!==71||marks!==64||$('#picture').dataset.photo!=='journey/01-title')return 'walkthrough';
            $('#toggle').click();
            if(!$('#hot').hidden)return 'button';
            return 'OK';
        }
        if (all('#results button').length !== 336) return 'chapters';
        const data=JSON.parse($('#records').textContent);
        const fields=data.book.fields;
        const locations=[data.cover,data.hero,...fields.map(f=>f.routeView)];
        const guidance=!data.workbook;
        const travel=Boolean(data.journeys);
        if(guidance!==expectGuide||travel!==expectTravel||locations.length!==44)return 'edition';
        if(travel||guidance){
            if(data.letters.length!==7)return 'letters';
            const area=$('#letterMap');
            area.open=true;
            const select=$('#letterName');
            select.dispatchEvent(new Event('change'));
            if(all('.letterCard').length!==6||!$('#letterPlot').textContent.includes('시장'))return 'letter';
            all('.letterCard')[4].click();
            if(!$('#read h3').textContent||$('#letterBack').hidden)return 'letter route';
            $('#letterBack').click();
            if(!area.open)return 'letter return';
            area.open=false;
            const poll=$('#council');
            poll.open=true;
            poll.dispatchEvent(new Event('toggle'));
            const verdict=()=>all('.bellResult [data-yes]').map(x=>x.dataset.yes).join(',');
            if(verdict()!=='yes,no')return 'split decision';
            $('#bellLoss1').value='4';
            $('#bellLoss1').dispatchEvent(new Event('change'));
            if(verdict()!=='yes,yes')return 'consensus';
            $('#bellReset').click();
            if(verdict()!=='yes,no')return 'reset';
            $('#bellLinks button').click();
            if(poll.open||$('#results [aria-current="true"]')?.dataset.key!=='239')return 'economics';
            if($('#bellBack').hidden||$('#letterBack')?.hidden===false)return 'no return';
            $('#bellBack').click();
            if(!poll.open||verdict()!=='yes,no')return 'lost vote';
            poll.open=false;
        }
        if(guidance){
            if(data.films.length!==4||data.tracks.length!==10)return 'menu';
            if($('#walk')?.getAttribute('href')!=='WorldTree-0.2-Touch.html#field-1'||
               $('#walkJa')?.getAttribute('href')!=='WorldTree-0.2-Touch.html#field-1-ja')return 'missing walkthrough';
            if(all('a[href]').some(a=>new URL(a.href).protocol!=='file:'))return 'external';
            const assets=[...data.films.map(f=>[f.file,f.seconds]),['Introduction.mp4',90],
                          ...data.tracks.map(row=>['Music/'+row[0]+'.wav',0])];
            if(data.repeat){
                if($('#repeat')?.getAttribute('href')!=='TutorAfterRestart.mp4')return 'supplement';
                assets.push(['TutorAfterRestart.mp4',data.repeat.seconds]);
            }
            for(const [file,expected] of assets){
                if(!/^(?:[A-Za-z]+\.mp4|Music\/[A-Za-z]+\.wav)$/.test(file))return 'path';
                const item=document.createElement(expected?'video':'audio');
                item.muted=true;
                item.preload='metadata';
                item.playsInline=true;
                const check=await new Promise(resolve=>{
                    const timer=setTimeout(()=>resolve('metadata timeout'),20000);
                    item.onloadedmetadata=()=>{
                        clearTimeout(timer);
                        const ok=Number.isFinite(item.duration)&&item.duration>10&&
                          (!expected||(Math.abs(item.duration-expected)<.4&&item.videoWidth>600&&item.videoHeight>400));
                        resolve(ok?'OK':'length or resolution')
                    };
                    item.onerror=()=>{clearTimeout(timer);resolve('media error '+item.error?.code)};
                    item.src=file;item.load()
                });
                item.onloadedmetadata=null;item.onerror=null;item.removeAttribute('src');item.load();
                if(check!=='OK')return file+' '+check;
            }
            if(document.visibilityState!=="visible")return "no visible WebKit guide window";
            // Exercise the controls actually created by the guide in addition
            // to inspecting the durations of all the packaged recordings.
            const video=$('#movie'), audio=$('#track');
            const waitFor=async test=>{
                const until=performance.now()+9000;
                while(!test()){
                    if(performance.now()>=until)return false;
                    await new Promise(resolve=>setTimeout(resolve,40));
                }
                return true;
            };
            if(!await waitFor(()=>video.readyState>=1&&audio.readyState>=1))return "menu metadata";
            if(!video.paused||!audio.paused||!Number.isFinite(audio.duration)||audio.duration<=10)return "initial playback";
            await $('#musicView img').decode();
            if($('#musicView img').naturalWidth<600)return "initial cover";
            audio.muted=video.muted=true;
            for(const [menu,entries,player,other] of [
                ['#films button',data.films.map(row=>row.file),video,audio],
                ['#songs button',data.tracks.map(row=>'Music/'+row[0]+'.wav'),audio,video]
            ]){
                if(all(menu).length!==entries.length)return 'playlist';
                player.scrollIntoView({block:'center',behavior:'instant'});
                for(const [i,file] of entries.entries()){
                    all(menu)[i].click();
                    if(player.getAttribute('src')!==file)return 'selection '+file;
                    if(!await waitFor(()=>player.error||(!player.paused&&player.currentTime>.04&&player.readyState>=2)))
                        return 'playback timeout '+file+' '+player.networkState+' '+player.readyState+' '+player.paused;
                    if(player.error||!other.paused||!player.muted)return 'playback '+file;
                    if(player===video){
                        const points=data.films[i].points;
                        const index=Math.floor(points.length/2),at=points[index][0];
                        all('#timeline button')[index].click();
                        if(!await waitFor(()=>!video.seeking&&video.readyState>=2&&Math.abs(video.currentTime-at)<3))
                            return 'chapter '+file;
                    }else await $('#musicView img').decode();
                }
            }
            audio.pause();
            video.pause();
            // Standalone films have no in-page control. Play the referenced
            // files muted for a moment, then seek within each of them.
            const clips=[['#tourFilm','Introduction.mp4']];
            if(data.repeat)clips.push(['#repeat','TutorAfterRestart.mp4']);
            for(const [selector,name] of clips){
                if($(selector)?.getAttribute('href')!==name)return 'missing link '+name;
                const clip=document.createElement('video');
                clip.muted=clip.playsInline=true;
                clip.style.cssText="position:fixed;left:10%;top:10%;width:80%;z-index:1024";
                document.body.appendChild(clip);
                clip.src=$(selector).href;
                clip.play().catch(()=>{});
                if(!await waitFor(()=>clip.error||(!clip.paused&&clip.currentTime>.04&&clip.readyState>=2))||clip.error)
                    return 'external playback '+name;
                const half=clip.duration/2;
                clip.currentTime=half;
                if(!await waitFor(()=>!clip.seeking&&clip.readyState>=2&&Math.abs(clip.currentTime-half)<3))
                    return 'external seek '+name;
                clip.pause();
                clip.removeAttribute('src');
                clip.load();
                clip.remove();
            }
        }
        for(const src of locations) {
            if(guidance?!/^[a-z0-9-]+\/[a-z0-9-]+\.png$/.test(src):!src.startsWith('data:image/jpeg;base64,'))return 'photo path';
            let photo=new Image();
            photo.src=src;
            await photo.decode();
            if(photo.width<600)return 'resolution';
        }
        const n=fields.flatMap(f=>f.lessons).concat(data.valley).flatMap(l=>l.quiz).length;
        if(n!==1020 || (!guidance&&all('a:not([href^="#"])').length))return 'content';
        function lookup(s){
          $('#term').value=s;
          $('#term').dispatchEvent(new Event('input',{bubbles:true}));
          return $('#results [aria-current="true"]')?.dataset.key;
        }
        if(lookup('５．２　機会費用')!=='233')return 'Japanese';
        if(lookup('경제학 기회비용')!=='233')return 'Korean';
        const group=$('#read .questions');
        group.open=true;
        const correct=fields[29].lessons[1].quiz[0].key;
        const choose = i => all('#read .exercise:first-of-type .options button')[i].click();
        choose((correct+1)%4);
        if(!$('#read .wrong'))return 'miss';
        $('#read .retry').click();
        choose(correct);
        if(!$('#read .right') || !$('#journalText').textContent.includes('정답 1'))return 'answer';
        $('#read .destination').click();
        if($('#results [aria-current="true"]').dataset.key!=='225')return 'psychology';
        $('#language').click();
        if(document.documentElement.lang!=='ja')return 'language';
        return 'OK';
        """#
        Task { @MainActor in
            do {
                let value=try await webView.callAsyncJavaScript(test, arguments:["expectTouch":touch,"expectGuide":guide,"expectTravel":source.lastPathComponent=="WorldTree-0.2-Journeys.html"], in:nil, contentWorld:.page)
                guard value as? String == "OK" else { print("Unexpected", String(describing:value)); exit(5) }
                if touch {
                    print("macOS WebKit file open PASS, 71 game photos, 142 captions, 64 touch markers")
                    exit(0)
                }
                print("macOS WebKit file open PASS, 44 images, 1020 items, query, retry, transfer, Japanese")
                if guide || source.lastPathComponent=="WorldTree-0.2-Journeys.html" { print("Letter, council and research, PASS") }
                if guide { print("Extracted guide, movie playback and seek, ten tracks, local metadata PASS") }
                exit(0)
            } catch {
                print("WebKit check",error.localizedDescription)
                exit(6)
            }
        }
    }
}

guard CommandLine.arguments.count==2 else {exit(2)}
let path=URL(fileURLWithPath:CommandLine.arguments[1]).standardizedFileURL
let parent=path.deletingLastPathComponent()
let folder=parent.deletingLastPathComponent()
let guide=path.lastPathComponent=="index.html" && parent.lastPathComponent=="WorldTree" &&
    folder.lastPathComponent.hasPrefix("worldtree-album-") &&
    folder.deletingLastPathComponent().path==FileManager.default.temporaryDirectory.resolvingSymlinksInPath().path
guard guide || ["WorldTree-0.2-Touch.html","WorldTree-0.2-Workbook.html","WorldTree-0.2-Journeys.html"].contains(path.lastPathComponent),path==path.resolvingSymlinksInPath(),
      FileManager.default.isReadableFile(atPath:path.path) else { exit(2) }
MainActor.assumeIsolated {
let app=NSApplication.shared
app.setActivationPolicy(guide ? .accessory : .prohibited)
let book=Book(path,guide:guide)
DispatchQueue.main.async { book.start() }
DispatchQueue.main.asyncAfter(deadline:.now()+(guide ? 220 : 60)) { print("Timeout");exit(7) }
withExtendedLifetime(book) { app.run() }
}
