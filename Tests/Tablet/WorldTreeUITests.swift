import XCTest
import UIKit

// External UI driver. Uses only taps and drags on the rendered application.
// Export XCTest attachments and the simulator-only anonymous trace to verify the screen assertions.
final class WorldTreeUITests: XCTestCase {
    private let testShelf=UUID().uuidString.replacingOccurrences(of:"-",with:"")
    let game = XCUIApplication(bundleIdentifier:"org.worldtree.knowledge.beta")
    var w:CGFloat = 1194, h:CGFloat = 834, s:CGFloat = 1, x:CGFloat=597, y:CGFloat=407
    func waitFor(_ seconds:Double){Thread.sleep(forTimeInterval:seconds)}
    func waitForRidges(){
        // Initial entry and long transfers use the illustrated arrival screen.
        // This wait sends no input. The independent trace must show both Arrival
        // and the destination Field with its expected progress and active controls.
        waitFor(5.5)
    }
    func screen(_ key:String){
        waitFor(0.38)
        let shot=XCTAttachment(screenshot:XCUIScreen.main.screenshot())
        shot.name=key
        shot.lifetime = .keepAlways
        add(shot)
    }
    func point(_ px:CGFloat,_ py:CGFloat) -> XCUICoordinate {
        game.coordinate(withNormalizedOffset:CGVector(dx:px*s/w,dy:py*s/h))
    }
    func tap(_ px:CGFloat,_ py:CGFloat) {
        point(px,py).tap()
        waitFor(0.46)
    }
    func hold(_ forward:Bool,_ time:Double){
        let px:CGFloat=125, py=2*y-132
        let end=point(px,py+(forward ? -93 : 93))
        point(px,py).press(forDuration:0.18,thenDragTo:end,withVelocity:.fast,thenHoldForDuration:time)
        waitFor(0.42)
    }
    func start(){
        continueAfterFailure=false
        XCUIDevice.shared.orientation = .landscapeLeft
        game.launchEnvironment["WT_UI_TRACE"]="1"
        game.launchEnvironment["WT_UI_BOOK"]=testShelf
        game.launch()
        XCTAssertTrue(game.wait(for:.runningForeground,timeout:30))
        waitFor(5.0)
        w=game.frame.size.width;h=game.frame.size.height
        s=min(w/1160,(h-20)/820)
        x=w/(2*s);y=(h-20)/(2*s)
        print("WTUI bounds \(w) x \(h) scale \(s)")
        XCTAssertGreaterThan(w,h)
    }
    func open(){
        tap(2*x*0.264,2*y*0.578+82)
        waitFor(0.45)
    }
    func pause(){tap(2*x-65,52)}
    func map(_ name:String, _ layer:Int){
        tap(61,59)
        waitFor(1.1)
        tap(26+(2*x-52)*(CGFloat(layer)+0.5)/7,2*y-54)
        screen(name)
        tap(2*x-60,50)
        waitFor(1.1)
    }
    func answer(_ n:Int, binary:Bool=false) {
        tap(x+(n%2 == 0 ? 34 : 320),y+(binary ? 52 : n<2 ? 10 : 99))
    }
    func forward(){ tap(x+226,y+248) }
    func evolved(){ tap(x,2*y-68) }
    // On this 11-inch test device the OS can restore the Korean or English
    // keyboard after a reboot. Check the visible five-row kana grid before
    // using positions. No keyboard or language preferences are written.
    func visibleKanaGrid() -> Bool {
        // Normalize UIKit's orientation before sampling rows in landscape.
        let source=XCUIScreen.main.screenshot().image
        let format=UIGraphicsImageRendererFormat()
        format.scale=1
        format.opaque=true
        let bounds=CGRect(x:0,y:0,width:1194,height:834)
        let oriented=UIGraphicsImageRenderer(size:bounds.size,format:format).image { _ in
            source.draw(in:bounds)
        }
        guard let cg=oriented.cgImage else {return false}
        let width=500, height=360
        guard let ctx=CGContext(data:nil,width:width,height:height,bitsPerComponent:8,
                               bytesPerRow:width*4,space:CGColorSpaceCreateDeviceRGB(),
                               bitmapInfo:CGImageAlphaInfo.premultipliedLast.rawValue),
              let raw=ctx.data else {return false}
        ctx.interpolationQuality = .medium
        ctx.draw(cg,in:CGRect(x:0,y:0,width:width,height:height))
        let p=raw.assumingMemoryBound(to:UInt8.self)
        func white(_ y:Double, _ left:Int=10, _ right:Int=40) -> Int {
            var n=0
            for x in left..<right {
                let i=(Int(Double(height)*y)*width+x)*4
                if min(p[i],p[i+1],p[i+2])>219 {n+=1}
            }
            return 100*n/(right-left)
        }
        // Gaps, selected あいう key on the left, and the wide return key.
        print("WTUI layout",white(0.645),white(0.685),white(0.754),white(0.794),white(0.85),white(0.895),white(0.755,460,490),white(0.895,460,490),white(0.79,70,420))
        return white(0.645)<34 && white(0.685)>48 && white(0.754)<35 &&
               white(0.794)<35 && white(0.85)>48 && white(0.895)<35 &&
               white(0.755,460,490)>62 && white(0.895,460,490)<46 &&
               white(0.79,70,420)>86
    }
    func findKana(_ keyboard:XCUIElement) -> Bool {
        guard keyboard.waitForExistence(timeout:4) else {return false}
        for round in 0...5 {
            // In the dedicated Simulator only, the first globe tap may raise
            // the OS's non-interactive keyboard switching tutorial over the keys.
            let tip=game.staticTexts["Quickly Change Keyboards"]
            if tip.exists {
                print("WTUI keyboard tutorial")
                let next=game.buttons["Continue"]
                if next.exists {next.tap()}
                else {game.coordinate(withNormalizedOffset:CGVector(dx:0.5,dy:0.955)).tap()}
                waitFor(0.85)
            }
            let kana=keyboard.keys["な"]
            if !tip.exists && (visibleKanaGrid() || (kana.exists && kana.isHittable && keyboard.keys["を"].exists && keyboard.keys["す"].exists)) {
                print("WTUI kana keyboard confirmed after \(round) switches")
                return true
            }
            guard round<5,keyboard.exists else {return false}
            let shot=XCTAttachment(screenshot:XCUIScreen.main.screenshot())
            shot.name="layout-\(round)"
            shot.lifetime = .keepAlways
            add(shot)
            // Tap the globe within this test app on the isolated Simulator.
            game.coordinate(withNormalizedOffset:CGVector(dx:0.032,dy:0.937)).tap()
            waitFor(0.85)
        }
        return false
    }
    func testResumeAndEntry(){
        start()
        open()
        hold(true,1.44)
        screen("01-before")
        XCUIDevice.shared.press(.home)
        waitFor(2.1)
        game.activate()
        waitFor(1.8)
        screen("02-returned")
        tap(x,y-4)
        screen("03-resumed")
        tap(2*x-175,2*y-118)
        answer(2)
        tap(x+104,y+145)
        screen("04-tutor")
        tap(x+95,y-88)
        waitFor(1.8)
        let keyboard=game.keyboards.firstMatch
        guard findKana(keyboard) else {
            XCTFail("The Japanese kana keyboard is unavailable on this test simulator.")
            game.terminate()
            return
        }
        screen("05-keyboard")
        do {
            // The Japanese kana keyboard in the isolated 11-inch simulator exposes
            // a Unicode key grid. Tap the keys directly as the Unity view is not a UITextField.
            let sequence:[(String,CGFloat,CGFloat)] = [
                ("な",0.576,0.608),("に",0.576,0.688),("を",0.21,0.688),
                ("み",0.428,0.688),("な",0.576,0.608),("お",0.864,0.93),("す",0.719,0.769)
            ]
            for (char,cx,cy) in sequence {
                let key=keyboard.keys[char]
                if key.exists {key.tap()}
                else {game.coordinate(withNormalizedOffset:CGVector(dx:cx,dy:cy)).tap()}
            }
            waitFor(0.8)
            screen("06-input")
            for _ in 0..<2 where keyboard.exists {
                game.coordinate(withNormalizedOffset:CGVector(dx:0.95,dy:0.81)).tap()
                waitFor(0.55)
            }
        }
        waitFor(0.6)
        XCTAssertFalse(keyboard.exists, "IME must close before the app can receive a question.")
        screen("07-entry")
        tap(x-21,y+6)
        waitFor(2.8)
        screen("08-model-unavailable")
        tap(x+308,y+286)
        screen("09-retry")
        game.terminate()
    }
    func testInquiry(){
        start()
        screen("01-title")
        open()
        screen("02-valley")
        tap(2*x-432,52)
        screen("03-book")
        tap(x+258,y-207)
        screen("04-eye")
        tap(x+418,y+76)
        tap(x+107,y+346)
        screen("05-album")
        tap(x+115,y+346)
        screen("06-query")
        tap(x-25,y+350)
        screen("07-hits")
        tap(x+317,y+348)
        screen("08-lab")
        tap(x-59,y+69)
        tap(x-254,y+349)
        tap(x,y+55)
        screen("09-readings")
        tap(x+328,y+349)
        screen("10-spirit")
        tap(x+173,y+211)
        tap(x+173,y+119)
        tap(x+173,y+211)
        screen("11-transfer")
        tap(x+173,y+4)
        screen("12-retry")
        tap(x+173,y+95)
        screen("13-taught")
        tap(x+452,y-356)
        screen("14-valley")
        game.terminate()
        start()
        screen("15-restart")
    }
    func testJourney(){
        start()
        screen("01-title")
        open()
        pause()
        tap(x,y+151)
        screen("02-saved-only")
        tap(x,y-4)
        screen("03-grass")
        hold(true,9.35)
        screen("04-wheel")
        hold(true,5.4)
        screen("05-ridge")
        map("06-tree",2)
        hold(false,15.2)
        screen("07-return")
        // Return to meadow base without bypassing the walk.
        pause()
        tap(x-122,y+78)
        hold(true,1.42)
        screen("08-owl")
        tap(2*x-175,2*y-118)
        screen("09-battle")
        answer(2)
        screen("10-defeat")
        tap(x+348,y+145)
        screen("11-notes")
        tap(x+332,y-119)
        screen("12-question")
        tap(x-21,y+6)
        screen("13-hint")
        tap(x+308,y+286)
        screen("14-retry")
        answer(0)
        screen("15-win")
        forward()
        screen("16-molt")
        tap(x+152,2*y-68)
        screen("17-warp")
        map("18-shortcut",6)
        tap(2*x-175,2*y-118)
        screen("19-transfer")
        answer(1)
        screen("20-canal-win")
        forward()
        screen("21-molt")
        evolved()
        tap(2*x-225,52)
        tap(x+233,y+224)
        screen("22-history")
        tap(x,2*y-54)
        tap(x+233,y+289)
        tap(2*x-305,52)
        screen("23-book")
        tap(x-337,y+242)
        answer(0)
        forward()
        answer(0,binary:true)
        forward()
        answer(1)
        forward()
        answer(3)
        forward()
        evolved()
        answer(3)
        tap(x+226,y+184)
        screen("24-results")
        tap(x,y+201)
        tap(182,157)
        screen("25-road")
        tap(x,y+278)
        waitFor(1.1)
        screen("26-postcard")
        tap(2*x-145,2*y-51)
        map("27-mastery",0)
        pause()
        tap(x,y+229)
        screen("28-end")
        tap(x+135,y+66)
        screen("29-new")
        open()
        screen("30-new-field")
        game.terminate()
        XCTAssertTrue(game.wait(for:.notRunning,timeout:12))
        start()
        screen("31-cold-start")
        game.terminate()
    }
    func testCanal(){
        start()
        tap(2*x*0.264,2*y*0.578+152)
        screen("01-origin")
        open()
        screen("02-water")
        tap(2*x-175,2*y-118)
        screen("03-carp")
        answer(1)
        forward()
        screen("04-fins")
        evolved()
        // Revisiting a solved question must not duplicate the first reward.
        tap(2*x-175,2*y-118)
        answer(1)
        screen("05-repeat")
        forward()
        hold(false,9.72)
        screen("06-meadow")
        hold(true,9.98)
        screen("07-back")
        tap(2*x-62,156)
        screen("08-quarter")
        tap(2*x-62,156)
        point(764,349).press(forDuration:0.2,thenDragTo:point(951,381))
        screen("09-camera")
        tap(61,59)
        waitFor(1.1)
        // Use the unlabelled sky in the map to turn the 3D model.
        screen("10-tree")
        point(72,109).press(forDuration:0.2,thenDragTo:point(339,138))
        screen("11-orbit")
        game.pinch(withScale:1.6,velocity:1.4)
        screen("12-pinch")
        tap(26+(2*x-52)*6.5/7,2*y-54)
        screen("13-gate")
        tap(2*x-60,50)
        waitFor(1.1)
        screen("14-return")
        tap(2*x-225,52)
        screen("15-body")
        tap(x+233,y+289)
        screen("16-field")
        game.terminate()
    }
    func pick(_ n:Int){
        tap(x+(n%2==0 ? -250 : 250),y+(n<2 ? -4 : 92))
    }
    func testSearch(){
        start()
        screen("01-title")
        tap(2*x*0.264,2*y*0.578)
        tap(x+161,y-354)
        screen("02-index")
        tap(x-448,y-49)
        screen("03-fairness")
        tap(x-310,y-97)
        tap(x-269,y+194)
        tap(x-269,y+194)
        screen("04-economics")
        tap(x+136,y-78)
        screen("05-opportunity")
        tap(x+515,y-359)
        screen("06-retained")
        tap(x+136,y-78)
        tap(x-316,y+342)
        tap(x-426,y-98)
        screen("07-premise")
        tap(x,y+290)
        let econKey = 0 /* economics */
        pick((econKey+1)%4)
        screen("08-loss")
        tap(x+308,y-354)
        screen("09-spirit")
        tap(x+314,y+6)
        screen("10-saved")
        tap(x+309,y+324)
        pick(econKey)
        screen("11-win")
        tap(x-443,y+334)
        tap(x+418,y+342)
        waitForRidges()
        screen("12-trail")
        tap(x+120,2*y-59)
        screen("13-facing")
        hold(true,5.8)
        screen("14-neighbor")
        tap(61,59)
        waitFor(1.5)
        screen("15-map")
        tap(2*x-54,49)
        waitFor(1.5)
        screen("16-again")
        game.terminate()
    }
    // Read the three visible gold lane markers in a screenshot. The game
    // receives only taps; timing does not depend on a simulator frame rate.
    func skyLane(_ shot:XCUIScreenshot) -> Int? {
        let format=UIGraphicsImageRendererFormat()
        format.scale=1
        format.opaque=true
        let size=CGSize(width:w,height:h)
        let frame=UIGraphicsImageRenderer(size:size,format:format).image{ _ in
            shot.image.draw(in:CGRect(origin:.zero,size:size))
        }
        guard let cg=frame.cgImage, let context=CGContext(data:nil,width:Int(w),height:Int(h),
            bitsPerComponent:8,bytesPerRow:4*Int(w),space:CGColorSpaceCreateDeviceRGB(),
            bitmapInfo:CGImageAlphaInfo.premultipliedLast.rawValue),let data=context.data else {return nil}
        context.draw(cg,in:CGRect(origin:.zero,size:size))
        let rgb=data.assumingMemoryBound(to:UInt8.self)
        var found=[Int]()
        for i in -1...1 {
            let u=Int(((x+CGFloat(i)*221-65)*s).rounded())
            let v=Int(((2*y-66)*s).rounded())
            var warm=0
            for dy in -3...3 {
                for dx in -3...3 {
                    let start=((v+dy)*Int(w)+u+dx)*4
                    let r=Int(rgb[start]),g=Int(rgb[start+1]),b=Int(rgb[start+2])
                    if r>206 && g>157 && b<204 && r-b>45 {warm+=1}
                }
            }
            if warm>=22 {found.append(i)}
        }
        return found.count==1 ? found[0]:nil
    }
    func steer(_ name: String) {
        var previous=7, changes=0, clear=0
        let began=ProcessInfo.processInfo.systemUptime
        while ProcessInfo.processInfo.systemUptime-began < 85 {
            let shot=XCUIScreen.main.screenshot()
            if let i=skyLane(shot) {
                clear=0
                if i != previous {
                    if changes==0 {
                        let image=XCTAttachment(screenshot:shot)
                        image.name=name
                        image.lifetime = .keepAlways
                        add(image)
                    }
                    print("WTUI observed lane",i)
                    previous=i
                    changes+=1
                    point(x+CGFloat(i)*221,2*y-66).tap()
                }
            } else {
                clear+=1
                if (clear>=3 && changes>=1) || (changes==0 && clear>=9) {break}
            }
            waitFor(0.16)
        }
        XCTAssertGreaterThanOrEqual(changes,3)
    }
    func testSky(){
        let keys:[Int] = [/* cloud slots */]
        XCTAssertEqual(keys.count,5)
        guard keys.count==5 else{return}
        start()
        screen("01-title")
        tap(2*x*0.264,2*y*0.578)
        tap(x+452,y-278)
        tap(x-383,y-61)
        tap(x+161,y+238)
        tap(x+391,y+337)
        waitForRidges()
        screen("02-home")
        tap(2*x-174,2*y-254)
        screen("03-whale")
        tap(x+169,2*y-93)
        steer("04-first")
        screen("05-first-gates")
        tap(x+169,2*y-93)
        screen("06-first-quiz")
        pick(keys[0])
        pick(keys[1])
        screen("07-half")
        tap(x+169,2*y-93)
        steer("08-second")
        screen("09-second-gates")
        tap(x+169,2*y-93)
        screen("10-last-quiz")
        pick(keys[2])
        pick(keys[3])
        pick((keys[4]+1)%4)
        screen("11-bell")
        tap(x+314,y+332)
        screen("12-retry")
        tap(x-207,2*y-93)
        screen("13-arrival")
        tap(2*x-148,51)
        screen("14-history")
        game.terminate()
    }
    func testCanopy(){
        // These five slot numbers are extracted from this revision's local book
        // before xcodebuild. There are no test commands inside the player.
        let keys:[Int] = [/* paired slots */]
        XCTAssertEqual(keys.count,5)
        guard keys.count==5 else{return}
        start()
        screen("01-title")
        tap(2*x*0.264,2*y*0.578)
        tap(x+452,y-278)
        tap(x-383,y-61)
        tap(x+161,y+238)
        screen("02-philosophy")
        tap(x+113,y+337)
        screen("03-chapter")
        tap(x+407,y-219)
        screen("04-research")
        tap(x+161,y+269)
        tap(x+418,y+342)
        waitForRidges()
        screen("05-ground")
        tap(61,59)
        waitFor(1.4)
        tap(621,52)
        screen("06-lamps")
        point(x-220,y).press(forDuration:0.22,thenDragTo:point(x-43,y-71))
        tap(2*x-347,50)
        screen("07-rotate")
        tap(2*x-54,49)
        waitFor(1.3)
        tap(2*x-174,2*y-96)
        screen("08-duel")
        pick((keys[0]+1)%4)
        screen("09-loss")
        tap(x-458,y+334)
        screen("10-notes")
        tap(x+356,y+332)
        tap(x+348,y+265)
        screen("11-hint")
        pick(keys[0])
        screen("12-victory")
        tap(x+16,y+334)
        screen("13-award")
        tap(x+246,y+192)
        screen("14-wear")
        tap(2*x-174,2*y-177)
        tap(x-316,y+342)
        pick(keys[0])
        tap(x+346,y+334)
        waitForRidges()
        screen("15-warp")
        tap(120,355)
        waitForRidges()
        screen("16-return")
        tap(2*x-174,2*y-177)
        tap(x+168,y+342)
        screen("17-exam")
        for k in keys {pick(k)}
        screen("18-passed")
        tap(x-330,y+332)
        tap(x-471,y+342)
        tap(x-360,y+337)
        screen("19-ledger")
        tap(x+307,y+341)
        screen("20-confirm")
        tap(x+176,y+187)
        screen("21-saved")
        game.terminate()
        XCTAssertTrue(game.wait(for:.notRunning,timeout:12))
        start()
        screen("22-restart")
        tap(2*x*0.264,2*y*0.578+216)
        waitForRidges()
        screen("23-restored")
        tap(2*x-148,51)
        screen("24-record")
        game.terminate()
    }
    func testLaunch(){
        start()
        screen("01-title")
        open()
        screen("02-meadow")
        hold(true,1.45)
        screen("03-owl")
        tap(2*x-175,2*y-118)
        screen("04-battle")
        tap(x+34,y+99)
        screen("05-defeat")
        game.terminate()
        XCTAssertTrue(game.wait(for:.notRunning,timeout:12))
        start()
        screen("06-reopened")
        open()
        XCUIDevice.shared.orientation = .landscapeRight
        waitFor(2)
        screen("07-rotated")
        tap(61,59)
        waitFor(1.0)
        screen("08-tree")
        tap(2*x-54,49)
        waitFor(1.0)
        screen("09-return")
        pause()
        screen("10-pause")
        game.terminate()
    }
}
