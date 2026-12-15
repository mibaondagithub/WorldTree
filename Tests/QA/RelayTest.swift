// Tests transport cancellation only. The child copies bytes, never simulates a model response.
import Foundation
import Darwin

// check-pipes inserts this hook immediately before Process.run in a test-only copy.
// Count attempts even if the helper was cancelled before reaching its entry point.
func recordStart() throws {
    let target=Bundle.main.bundleURL.appendingPathComponent("invoked.bin")
    let file=try FileHandle(forWritingTo:target)
    try file.seekToEnd()
    try file.write(contentsOf:Data([1]))
    try file.close()
}

func main() throws {
    let root=Bundle.main.bundleURL
    let seen=root.appendingPathComponent("seen.bin")
    let invoked=root.appendingPathComponent("invoked.bin")
    let helper=root.appendingPathComponent("Contents/Helpers/TreeTutor")
    precondition(root.pathExtension=="app" && FileManager.default.isExecutableFile(atPath:helper.path))
    func start(_ t:Int32) {
        let data=Array("bytes for transport \(t)".utf8)
        let status=data.withUnsafeBufferPointer { WTStart(t,$0.baseAddress!,Int32($0.count)) }
        precondition(status==1)
    }
    func poll(_ t:Int32) -> (Int32,String) {
        var dest=[UInt8](repeating:0,count:128)
        let result=dest.withUnsafeMutableBufferPointer{ WTPoll(t,$0.baseAddress!,Int32($0.count)) }
        return (result,result>0 ? String(decoding:dest.prefix(Int(result)),as:UTF8.self):"")
    }
    func receive(_ t:Int32) -> String {
        let limit=Date().addingTimeInterval(12)
        while Date()<limit {
            let r=poll(t)
            if r.0>0 {return r.1}
            precondition(r.0==0)
            usleep(25000)
        }
        fatalError("no child response")
    }
    // Several immediate requests were observed when leaving or choosing a saved hint.
    for n:Int32 in [1,2,3] {
        start(n)
        usleep(n==2 ? 30000 : 210000)
        WTCancel()
        precondition(poll(n).0 == -1)
    }
    start(4)
    precondition(receive(4)=="bytes for transport 4")
    precondition(poll(4).0 == -1)
    let first=try Data(contentsOf:seen).count
    let attempts=try Data(contentsOf:invoked).count
    print("Four tickets, spawn calls",attempts,"children reaching entry",first)
    // Cancel only after the child explicitly signals it has started.
    start(5)
    let limit=Date().addingTimeInterval(12)
    while try Data(contentsOf:seen).count==first && Date()<limit {usleep(10000)}
    let next=try Data(contentsOf:seen).count
    precondition(next==first+1)
    WTCancel()
    precondition(poll(5).0 == -1)
    start(6)
    precondition(receive(6)=="bytes for transport 6")
    precondition(poll(5).0 == -1 && poll(6).0 == -1)
    let total=try Data(contentsOf:seen).count
    let all=try Data(contentsOf:invoked).count
    print("After in-flight cancellation and new request, spawn calls",all,"entered",total)
    precondition(all==attempts+2)
    precondition(total==first+2)
    if CommandLine.arguments.contains("--debounced") {precondition(attempts==1 && first==1)}
    print("Cancellation & distinct transport identities PASS")
}
try main()
