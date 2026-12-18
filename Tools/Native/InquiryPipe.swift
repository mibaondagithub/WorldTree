// Independent, serial and cancelable. A signed Mac build uses a sibling local
// runtime under Builds/Dev. No prompts in argv, inherited credentials or sockets.
import Foundation
import Darwin

private struct InquiryPaths {
    let home: URL
    let python: URL
    let entry: URL
    let data: URL
    init() {
        let app = Bundle.main.bundleURL
        home = (0..<4).reduce(app) { p,_ in p.deletingLastPathComponent() }.appendingPathComponent("Dev/Inquiry")
        python = home.appendingPathComponent("runtime/bin/python")
        data = app.appendingPathComponent("Contents/Resources/Inquiry")
        entry = data.appendingPathComponent("worker.py")
    }
    var capabilities: Int32 {
        let fm = FileManager.default
        guard fm.isExecutableFile(atPath:python.path), fm.isReadableFile(atPath:entry.path),
              fm.isReadableFile(atPath:data.appendingPathComponent("library.json").path),
              fm.isReadableFile(atPath:home.appendingPathComponent("libInquiryModel.dylib").path),
              fm.isReadableFile(atPath:home.appendingPathComponent("models/gguf/Qwen3-VL-2B-Instruct-Q8_0.gguf").path)
        else { return 0 }
        func present(_ base: URL, _ paths: [String]) -> Bool {
            paths.allSatisfy { fm.isReadableFile(atPath:base.appendingPathComponent($0).path) }
        }
        // Losing one encoder must not advertise a live mode for an affected
        // activity or disable the other independent operations.
        var flags: Int32 = 4  // text-only experiment proposals
        if present(data, ["vision.npz"]),
           present(home, ["models/clip/onnx/vision_model_quantized.onnx",
                          "models/gguf/mmproj-Qwen3-VL-2B-Instruct-Q8_0.gguf"]) { flags |= 1 }
        if present(home, ["models/e5/onnx/model_quantized.onnx", "models/e5/tokenizer.json"]) {
            if present(data, ["search.npz"]) { flags |= 2 }
            if present(data, ["concepts.npz","examples.npz","wheel-calibration.json",
                              "concept-calibration.json"]) { flags |= 8 }
        }
        return flags
    }
}
private final class Link {
    let task = Process(), input = Pipe(), output = Pipe()
    init(_ paths: InquiryPaths) throws {
        task.executableURL = paths.python
        task.currentDirectoryURL = paths.home
        task.arguments = ["-I","-B","-u",paths.entry.path]
        task.environment = ["PATH":"/usr/bin:/bin","LANG":"ja_JP.UTF-8","HF_HUB_OFFLINE":"1","TOKENIZERS_PARALLELISM":"false","OMP_NUM_THREADS":"1"]
        task.standardInput = input
        task.standardOutput = output
        task.standardError = FileHandle.nullDevice
        guard fcntl(input.fileHandleForWriting.fileDescriptor, F_SETNOSIGPIPE, 1) != -1
        else { throw CocoaError(.fileWriteUnknown) }
        try task.run()
    }
    func stop() {
        if task.isRunning { task.terminate() }
    }
    func read(_ count:Int) throws -> Data {
        var data = Data()
        while data.count < count {
            guard let part = try output.fileHandleForReading.read(upToCount: count-data.count), !part.isEmpty
            else { throw CocoaError(.fileReadCorruptFile) }
            data.append(part)
        }
        return data
    }
    func transact(_ data:Data) throws -> Data {
        try input.fileHandleForWriting.write(contentsOf:data)
        let n = try read(4).enumerated().reduce(0){ $0 | (Int($1.element) << ($1.offset*8)) }
        guard n > 0, n < 65536 else { throw CocoaError(.fileReadCorruptFile) }
        return try read(n)
    }
}
private final class InquiryPipe: @unchecked Sendable {
    static let shared = InquiryPipe()
    let paths = InquiryPaths()
    private let lock = NSLock()
    private let queue = DispatchQueue(label:"org.worldtree.inquiry",qos:.userInitiated)
    private var generation: UInt64 = 0
    private var ticket: Int32 = 0
    private var reply: Data?
    private var link: Link?
    func cancel() {
        lock.lock()
        generation &+= 1
        ticket = 0
        reply = nil
        let old = link
        link = nil
        lock.unlock()
        old?.stop()
    }
    private func acquire(_ nonce:UInt64) throws -> Link? {
        lock.lock()
        guard nonce == generation else { lock.unlock(); return nil }
        if let open = link, open.task.isRunning { lock.unlock(); return open }
        lock.unlock()
        let fresh = try Link(paths)
        lock.lock()
        guard nonce == generation else { lock.unlock(); fresh.stop(); return nil }
        link = fresh
        lock.unlock()
        return fresh
    }
    func start(_ id:Int32,_ data:Data) -> Int32 {
        lock.lock()
        guard ticket == 0 else { lock.unlock(); return -1 }
        generation &+= 1
        let nonce = generation
        ticket = id
        lock.unlock()
        queue.async {
            var result = Data()
            do {
                guard let worker = try self.acquire(nonce) else { return }
                result = try worker.transact(data)
            } catch {}
            self.lock.lock()
            defer { self.lock.unlock() }
            guard nonce == self.generation else { return }
            if result.isEmpty { self.link?.stop(); self.link = nil }
            self.reply = result
        }
        return 1
    }
    func poll(_ id:Int32, _ out:UnsafeMutablePointer<UInt8>, _ n:Int32) -> Int32 {
        lock.lock()
        defer { lock.unlock() }
        guard ticket == id, id > 0 else { return -1 }
        guard let result = reply else { return 0 }
        ticket = 0
        reply = nil
        guard result.count > 0, result.count < n else { return -1 }
        result.copyBytes(to:out,count:result.count)
        return Int32(result.count)
    }
}
@_cdecl("WTInquiryAvailable") public func IQAvailable() -> Int32 { InquiryPipe.shared.paths.capabilities }
@_cdecl("WTInquiryStart") public func IQStart(_ id:Int32,_ p:UnsafePointer<UInt8>,_ n:Int32) -> Int32 {
    guard id > 0 && n > 4 && n <= (65536+512*512*3+4) else { return -1 }
    return InquiryPipe.shared.start(id,Data(bytes:p,count:Int(n)))
}
@_cdecl("WTInquiryPoll") public func IQPoll(_ id:Int32,_ p:UnsafeMutablePointer<UInt8>,_ n:Int32) -> Int32 {
    InquiryPipe.shared.poll(id,p,n)
}
@_cdecl("WTInquiryCancel") public func IQCancel() { InquiryPipe.shared.cancel() }
