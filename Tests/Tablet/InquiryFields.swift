
// XCTest target only. All test input is touch on the shipping controls.
extension WorldTreeUITests {
    func recordStep(_ index:Int, _ name:String) {
        waitFor(0.46)
        let full=XCUIScreen.main.screenshot().image
        let rect=CGRect(x:0,y:0,width:w,height:h)
        let style=UIGraphicsImageRendererFormat()
        style.scale=1
        style.opaque=true
        let png=UIGraphicsImageRenderer(bounds:rect,format:style).pngData { _ in
            full.draw(in:rect)
        }
        let evidence=XCTAttachment(data:png,uniformTypeIdentifier:"public.png")
        evidence.name=String(format:"%02d-",index)+name
        evidence.lifetime = .keepAlways
        add(evidence)
    }
    func testInquiryFields() {
        start()
        let branch=/* active branch */0
        let fields:[[Int]]=[/* expedition */]
        tap(2*x*0.264,2*y*0.578)
        tap(x-453+181*CGFloat(branch),y-278)
        let pitch=min(57,467/CGFloat(fields.count))
        for (i,row) in fields.enumerated() {
            let field=row[0], height=row[1], correct=row[2]
            tap(x-383,y-203+pitch*(CGFloat(i)+0.5))
            tap(x+171,y-52+41.5*CGFloat(height))
            tap(x+113,y+337)
            tap(x+407,y-187)
            tap(x+258,y-207)
            // Confirm the saved observation before registration.
            tap(x+418,y+76)
            recordStep(4*i+1,"exhibit")
            tap(x+107,y+346)
            tap(x+115,y+346)
            tap(x-25,y+350)
            // First result, in the one-hit or multi-hit layout. The alternative
            // tap falls in inert text. Neither location opens the topic shortcut.
            tap(x-332,y+146)
            tap(x+393,y-91)
            recordStep(4*i+2,"source")
            tap(x-452,y-356)
            tap(x+317,y+348)
            tap(x-59,y+69)
            tap(x-254,y+349)
            tap(x,y+55)
            recordStep(4*i+3,"experiment")
            tap(x+328,y+349)
            // On the saved route, each visit advances the card layout twice.
            tap(x+173,y+119+92*CGFloat(field%2))
            tap(x+173,y+119+92*CGFloat((field/2)%2))
            tap(x+173,y+4+91*CGFloat((correct+1)%3))
            tap(x+173,y+4+91*CGFloat(correct))
            recordStep(4*i+4,"taught")
            tap(x+452,y-356)
            tap(x-471,y+342)
        }
        game.terminate()
    }
}
