// Typeset a Japanese caption outside the recorded viewport. No camera, screen, or microphone.
import Foundation
import AppKit

let args = CommandLine.arguments
guard args.count==5, let w=Int(args[1]), (640...16384).contains(w), let image=NSBitmapImageRep(
    bitmapDataPlanes:nil, pixelsWide:w, pixelsHigh:52, bitsPerSample:8, samplesPerPixel:4,
    hasAlpha:true, isPlanar:false, colorSpaceName:.deviceRGB, bytesPerRow:0, bitsPerPixel:0),
    let context=NSGraphicsContext(bitmapImageRep:image) else { exit(2) }
let width=CGFloat(w)
func rgb(_ col: Int) -> NSColor {
    NSColor(srgbRed:CGFloat((col>>16)&255)/255,green:CGFloat((col>>8)&255)/255,blue:CGFloat(col&255)/255,alpha:1)
}
// Measure the actual font extents. The recording dot ends at x=34.
var previousRight: CGFloat=34
func label(_ text: String,_ size: CGFloat,_ col: Int,_ x: CGFloat,_ end: CGFloat?=nil) {
    let font=NSFont(name:"HiraginoSans-W5",size:size) ?? .systemFont(ofSize:size)
    let attrs:[NSAttributedString.Key:Any]=[.foregroundColor:rgb(col),.font:font]
    let span=text.size(withAttributes:attrs)
    let left=end.map{$0-span.width} ?? x
    let right=left+span.width
    guard text.rangeOfCharacter(from:.newlines)==nil, left>=previousRight+9,
          right<=width-14, span.height<=44 else {
        FileHandle.standardError.write(Data("Recording caption does not fit the available width.\n".utf8))
        exit(4)
    }
    previousRight=right
    text.draw(at:NSPoint(x:left,y:round((52-span.height)*0.5)),withAttributes:attrs)
}
NSGraphicsContext.saveGraphicsState()
NSGraphicsContext.current=context
rgb(0x112536).setFill()
NSRect(x:0,y:0,width:width,height:52).fill()
rgb(0xc8984f).setFill()
NSRect(x:0,y:51,width:width,height:1).fill()
rgb(0xff876c).setFill()
NSBezierPath(ovalIn:NSRect(x:22,y:20,width:12,height:12)).fill()
label("録画",20,0xffe8bf,44)
label("Mac 版　／　タッチ入力の自動試験",17,0xf3eee0,116)
label(args[2],17,0x94e4d8,0,width-208)
label("β "+args[3],16,0xeacb8e,0,width-22)
context.flushGraphics()
NSGraphicsContext.restoreGraphicsState()
guard let png=image.representation(using:.png,properties:[:]) else { exit(3) }
try png.write(to:URL(fileURLWithPath:args[4]), options:.withoutOverwriting)
