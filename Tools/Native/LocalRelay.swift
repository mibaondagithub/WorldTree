// Mac-only one-shot service. No listener, filesystem queue, conversation store or key.
import Foundation
import Darwin

@main struct TreeTutor {
    static let fields: Set<String> = ["prompt","choices","wrong","question","prior","evidence","candidates"]
    static func readQuery() throws -> Data {
        let pipe = FileHandle.standardInput
        var request = Data()
        repeat {
            let chunk = try pipe.read(upToCount: 8192 - request.count) ?? Data()
            if chunk.isEmpty { break }
            request.append(chunk)
        } while request.count < 8192
        guard !request.isEmpty, request.count < 8192,
              let object = try JSONSerialization.jsonObject(with: request) as? [String: Any],
              Set(object.keys) == fields else { throw WisdomError.invalid }
        let q = try JSONDecoder().decode(Query.self, from: request)
        let plain = [q.question,q.prior,q.prompt,q.evidence] + q.choices
        guard [2,4].contains(q.choices.count), Set(q.choices).count == q.choices.count,
              q.choices.allSatisfy({ !$0.isEmpty && $0.utf16.count <= 16 }),
              q.question.utf16.count <= 74, !q.question.isEmpty, !q.evidence.isEmpty,
              q.question.range(of: "[ぁ-んァ-ヶ]", options:.regularExpression) != nil,
              plain.allSatisfy({ $0.rangeOfCharacter(from:.controlCharacters) == nil })
            else { throw WisdomError.invalid }
        // Reserialize exactly the allow-listed value types. Never forward raw JSON.
        return try JSONEncoder().encode(q)
    }
    static func main() async {
        do {
            let data = try readQuery()
            let model = try await Wisdom.generate(data)
            let q = try JSONDecoder().decode(Query.self, from:data)
            guard q.candidates.contains(model.suggestedId), !model.hintJa.isEmpty,
                  model.hintJa.utf16.count <= 54,
                  model.hintJa.rangeOfCharacter(from:.controlCharacters) == nil else { throw WisdomError.invalid }
            try FileHandle.standardOutput.write(contentsOf:JSONEncoder().encode(model))
        } catch WisdomError.unavailable { exit(69) }
        catch { exit(65) }
    }
}
