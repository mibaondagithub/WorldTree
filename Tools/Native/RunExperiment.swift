import Foundation

@main struct RunExperiment {
    static func main() async throws {
        guard CommandLine.arguments.count > 1 && Wisdom.available else { throw WisdomError.unavailable }
        let dir = URL(fileURLWithPath:CommandLine.arguments[1])
        let info = try JSONSerialization.jsonObject(with: Data(contentsOf:dir.appendingPathComponent("private.json"))) as! [String:Any]
        let ids = info["order"] as! [String]
        let dest = dir.appendingPathComponent("results.json")
        guard !FileManager.default.fileExists(atPath:dest.path) else { throw WisdomError.invalid }
        var results = [[String:Any]]()
        for id in ids {
            guard id.range(of:"^[a-zA-Z0-9_-]+$",options:.regularExpression) != nil else { throw WisdomError.invalid }
            let data = try Data(contentsOf:dir.appendingPathComponent("requests/\(id).json"))
            let start = ProcessInfo.processInfo.systemUptime
            var row:[String:Any]=["id":id]
            do {
                let reply = try await withThrowingTaskGroup(of: Reply.self) { group in
                    group.addTask { try await Wisdom.generate(data) }
                    group.addTask { try await Task.sleep(nanoseconds: 15_000_000_000); throw CancellationError() }
                    defer { group.cancelAll() }
                    return try await group.next()!
                }
                row["status"]="live"; row["hintJa"]=reply.hintJa; row["suggestedId"]=reply.suggestedId
            } catch is CancellationError { row["status"]="timeout" }
            catch { row["status"]="failed"; print("failure",id,type(of:error)) }
            row["ms"]=Int((ProcessInfo.processInfo.systemUptime-start)*1000)
            print(id,row["status"]!,row["ms"]!)
            results.append(row)
            try JSONSerialization.data(withJSONObject:results,options:[.prettyPrinted,.sortedKeys]).write(to:dest,options:.atomic)
        }
    }
}
