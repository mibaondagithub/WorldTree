// A child used only by the isolated pipe test. No model, game data or network.
import Foundation
import Darwin
let url=URL(fileURLWithPath:CommandLine.arguments[0]).deletingLastPathComponent()
    .deletingLastPathComponent().deletingLastPathComponent().appendingPathComponent("seen.bin")
let index=try FileHandle(forWritingTo:url)
try index.seekToEnd()
try index.write(contentsOf:Data([1]))
try index.close()
let bytes=try FileHandle.standardInput.readToEnd() ?? Data()
if String(decoding:bytes,as:UTF8.self).hasSuffix(" 5") {usleep(3000000)}
try FileHandle.standardOutput.write(contentsOf:bytes)
