// A single request crosses anonymous pipes into our signed, bundled macOS helper.
// There is no shell, socket, text in process arguments, or on-disk request file.
import Foundation

private final class Relay: @unchecked Sendable {
    static let shared = Relay()
    private let lock = NSLock()
    private let worker = DispatchQueue(label:"org.worldtree.local-inference", qos:.userInitiated)
    private var child: Process?
    private var value: Data?
    private var ticket: Int32 = 0
    private var generation: UInt64 = 0

    private func clearLocked() {
        generation &+= 1
        ticket = 0
        value = nil
        if let task = child, task.isRunning { task.terminate() }
        child = nil
    }
    func cancel() {
        lock.lock()
        defer { lock.unlock() }
        clearLocked()
    }
    private func current(_ nonce: UInt64) -> Bool {
        lock.lock()
        defer { lock.unlock() }
        return generation == nonce && ticket > 0
    }
    private func attach(_ task: Process, _ nonce: UInt64) -> Bool {
        lock.lock()
        defer { lock.unlock() }
        guard generation == nonce else { return false }
        child = task
        return true
    }
    private func deliver(_ reply: Data, _ nonce: UInt64) {
        lock.lock()
        defer { lock.unlock() }
        guard generation == nonce else { return }
        value = reply
        child = nil
    }
    func start(_ id: Int32, _ data: Data) -> Int32 {
        let url = Bundle.main.bundleURL.appendingPathComponent("Contents/Helpers/TreeTutor")
        guard FileManager.default.isExecutableFile(atPath:url.path) else { return -1 }
        lock.lock()
        clearLocked()
        ticket = id
        let nonce = generation
        lock.unlock()
        // A rapid opt-out or return to the lesson should not start a helper.
        // Pending work on the serial queue may already belong to another request.
        worker.asyncAfter(deadline:.now()+0.5) { [weak self] in
            guard let self = self, self.current(nonce) else { return }
            let task = Process()
            let input = Pipe(), output = Pipe()
            task.executableURL = url
            task.arguments = []
            task.environment = ["PATH":"/usr/bin:/bin", "LANG":"ja_JP.UTF-8"]
            task.standardInput = input
            task.standardOutput = output
            task.standardError = FileHandle.nullDevice
            var reply = Data()
            defer { self.deliver(reply, nonce) }
            do {
                // Input is capped below a single macOS pipe buffer. Write before
                // spawning so cancellation never results in a broken writer.
                try input.fileHandleForWriting.write(contentsOf:data)
                try input.fileHandleForWriting.close()
                guard self.current(nonce) else { return }
                try task.run()
                if !self.attach(task, nonce) {
                    if task.isRunning { task.terminate() }
                    task.waitUntilExit()
                    return
                }
                let result = try output.fileHandleForReading.readToEnd() ?? Data()
                task.waitUntilExit()
                if task.terminationReason == .exit && task.terminationStatus == 0 && result.count < 4096 {
                    reply = result
                }
            } catch {
                if task.isRunning { task.terminate() }
            }
        }
        return 1
    }
    func poll(_ id: Int32, _ out: UnsafeMutablePointer<UInt8>, _ size: Int32) -> Int32 {
        lock.lock()
        defer { lock.unlock() }
        guard id == ticket && id > 0 else { return -1 }
        guard let data = value else { return 0 }
        defer { clearLocked() }
        guard !data.isEmpty && data.count < size else { return -1 }
        data.copyBytes(to:out, count:data.count)
        return Int32(data.count)
    }
}

@_cdecl("WTWisdomStart") public func WTStart(_ id: Int32, _ bytes: UnsafePointer<UInt8>, _ n: Int32) -> Int32 {
    guard id > 0 && n > 0 && n < 8192 else { return -1 }
    return Relay.shared.start(id, Data(bytes:bytes, count:Int(n)))
}
@_cdecl("WTWisdomPoll") public func WTPoll(_ id: Int32, _ out: UnsafeMutablePointer<UInt8>, _ n: Int32) -> Int32 {
    Relay.shared.poll(id,out,n)
}
@_cdecl("WTWisdomCancel") public func WTCancel() { Relay.shared.cancel() }
