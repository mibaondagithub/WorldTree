import AppKit
import Foundation

// Read original pixels in the left character opening. This checks for the
// previously observed complete occlusion and does not replace an art review.
func check(_ file: String) throws -> Bool {
    let data = try Data(contentsOf: URL(fileURLWithPath: file))
    guard let image = NSBitmapImageRep(data: data), image.pixelsWide > image.pixelsHigh else {
        throw NSError(domain: "Missing landscape PNG", code: 1)
    }
    var fox = 0, sky = 0, n = 0
    let w = image.pixelsWide, h = image.pixelsHigh
    for y in stride(from: h / 6, to: h * 5 / 6, by: max(1, h / 260)) {
        for x in stride(from: w / 50, to: w * 34 / 100, by: max(1, w / 340)) {
            guard let pixel = image.colorAt(x: x, y: y)?.usingColorSpace(.sRGB) else {continue}
            let r = pixel.redComponent, g = pixel.greenComponent, b = pixel.blueComponent
            if r > 0.66 && g > 0.28 && g < 0.75 && b < 0.44 && r-g > 0.19 && g-b > 0.13 {fox+=1}
            if r < 0.27 && g < 0.39 && b < 0.62 && b-r > 0.06 {sky+=1}
            n+=1
        }
    }
    let saffron = 100 * Double(fox) / Double(max(n,1))
    let blue = 100 * Double(sky) / Double(max(n,1))
    let valid = n > 6000 && saffron > 1 && blue > 30
    print(URL(fileURLWithPath:file).lastPathComponent,
          String(format:"saffron %.2f%%, dark sky %.2f%%",saffron,blue),valid ? "OK" : "REVIEW")
    return valid
}
let inputs = CommandLine.arguments.dropFirst()
guard !inputs.isEmpty else {exit(2)}
let checks = try inputs.map(check)
exit(checks.allSatisfy({$0}) ? 0 : 1)
