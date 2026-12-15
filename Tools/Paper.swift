// Original, periodic noise data for the Unity pigment and sky shaders.
// Builds an RGBA data texture. Alpha is a noise channel, not transparency.
import Foundation
import CoreGraphics
import ImageIO
import UniformTypeIdentifiers
var state: UInt64 = 6251923
func noise() -> Double {
    state = state &* 6364136223846793005 &+ 1442695040888963407
    return Double(state >> 32) / 4294967296.0
}
struct Grid {
    let w,h:Int
    let data:[Double]
    init(_ w:Int,_ h:Int) { self.w=w; self.h=h; data=(0..<(w*h)).map {_ in noise()} }
    func read(_ x:Double,_ y:Double) -> Double {
        let u=x*Double(w),v=y*Double(h)
        let i=Int(floor(u)),j=Int(floor(v))
        let a=u-Double(i),b=v-Double(j)
        let p=a*a*(3-2*a),q=b*b*(3-2*b)
        let next=(i+1)%w, down=(j+1)%h
        let top=data[j*w+i]*(1-p)+data[j*w+next]*p
        let bot=data[down*w+i]*(1-p)+data[down*w+next]*p
        return top*(1-q)+bot*q
    }
}
let N=512, small=Grid(5,5), medium=Grid(13,11), wave=Grid(7,41), fine=Grid(64,64), scratch=Grid(29,195), granules=Grid(128,128)
var pix=[UInt8]()
func byte(_ v:Double)->UInt8 { UInt8(max(0,min(255,Int(v*255)))) }
for j in 0..<N {
    for i in 0..<N {
        let x=Double(i)/Double(N), y=Double(j)/Double(N)
        let a=small.read(x,y), b=medium.read(x,y), c=fine.read(x,y)
        let d=scratch.read(x,y),e=granules.read(x,y),f=wave.read(x,y)
        pix += [byte(a*0.52+b*0.29+c*0.14+e*0.05),byte(d*0.44+f*0.34+c*0.22),byte(0.58*b+0.27*f+0.15*e),byte(0.54*noise()+0.3*d+0.16*e)]
    }
}
let provider=CGDataProvider(data:Data(pix) as CFData)!
let image=CGImage(width:N,height:N,bitsPerComponent:8,bitsPerPixel:32,bytesPerRow:N*4,space:CGColorSpaceCreateDeviceRGB(),bitmapInfo:CGBitmapInfo(rawValue:CGImageAlphaInfo.last.rawValue),provider:provider,decode:nil,shouldInterpolate:true,intent:.defaultIntent)!
let out=CGImageDestinationCreateWithURL(URL(fileURLWithPath:CommandLine.arguments[1]) as CFURL,UTType.png.identifier as CFString,1,nil)!
CGImageDestinationAddImage(out,image,nil)
precondition(CGImageDestinationFinalize(out))
