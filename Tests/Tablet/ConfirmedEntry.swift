import AppKit
import Vision

// The app does not export the typed words. Read only the question field of
// our dedicated 11-inch Simulator recording, never a production learner log.
func confirmed(_ file: String) throws -> Bool {
    guard let image=NSBitmapImageRep(data:try Data(contentsOf:URL(fileURLWithPath:file)))?.cgImage,
          image.width==2388, image.height==1668,
          let field=image.cropping(to:CGRect(x:840,y:573,width:1067,height:126)) else {return false}
    let request=VNRecognizeTextRequest()
    request.recognitionLevel = .accurate
    request.recognitionLanguages=["ja-JP"]
    request.usesLanguageCorrection=false
    let handler=VNImageRequestHandler(cgImage:field,options:[:])
    try handler.perform([request])
    let match=(request.results ?? []).contains {
        guard let text=$0.topCandidates(1).first?.string else {return false}
        return text.filter{!$0.isWhitespace}.contains("なにをみなおす")
    }
    print(URL(fileURLWithPath:file).lastPathComponent, match ? "Confirmed Japanese test phrase" : "Check text manually")
    return match
}
let inputs=CommandLine.arguments.dropFirst()
guard !inputs.isEmpty else {exit(2)}
let outcomes=try inputs.map(confirmed)
exit(outcomes.allSatisfy({$0}) ? 0 : 1)
