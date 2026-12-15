// A local file-open smoke test in the standard macOS WebKit engine.
// The only file passed to WebKit is the standalone workbook itself.
import Foundation
import AppKit
import WebKit

@MainActor final class Book: NSObject, WKNavigationDelegate {
    let source: URL
    let view: WKWebView
    init(_ file: URL) {
        source = file
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = .nonPersistent()
        view = WKWebView(frame: NSRect(x: 0, y: 0, width: 1194, height: 834), configuration: configuration)
        super.init()
        view.navigationDelegate = self
    }
    func start() {
        view.loadFileURL(source, allowingReadAccessTo: source)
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
        guard webView.url == source else { exit(4) }
        let test = #"""
        const $ = s => document.querySelector(s);
        const all = s => Array.from(document.querySelectorAll(s));
        if (location.protocol !== 'file:') return 'protocol';
        if (all('#results button').length !== 336) return 'chapters';
        const data=JSON.parse($('#records').textContent);
        const fields=data.book.fields;
        const locations=[data.cover,data.hero,...fields.map(f=>f.routeView)];
        if(!data.workbook || locations.length!==44) return 'photos';
        for(const src of locations) {
            if(!src.startsWith('data:image/jpeg;base64,'))return 'embedded';
            let photo=new Image();
            photo.src=src;
            await photo.decode();
            if(photo.width<600)return 'resolution';
        }
        const n=fields.flatMap(f=>f.lessons).concat(data.valley).flatMap(l=>l.quiz).length;
        if(n!==1020 || all('a:not([href^="#"])').length) return 'content';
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
                let value=try await webView.callAsyncJavaScript(test, arguments: [:], in:nil, contentWorld:.page)
                guard value as? String == "OK" else { print("Unexpected", String(describing:value)); exit(5) }
                print("macOS WebKit file open PASS, 44 images, 1020 items, query, retry, transfer, Japanese")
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
guard path.lastPathComponent=="WorldTree-0.2-Workbook.html",path==path.resolvingSymlinksInPath(),
      FileManager.default.isReadableFile(atPath:path.path) else { exit(2) }
MainActor.assumeIsolated {
let app=NSApplication.shared
app.setActivationPolicy(.prohibited)
let book=Book(path)
DispatchQueue.main.async { book.start() }
DispatchQueue.main.asyncAfter(deadline:.now()+60) { print("Timeout");exit(7) }
withExtendedLifetime(book) { app.run() }
}
