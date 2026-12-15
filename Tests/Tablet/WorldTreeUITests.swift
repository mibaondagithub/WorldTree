import XCTest

// External UI driver. Uses only taps and drags on the rendered application.
// Export XCTest attachments and the simulator-only anonymous trace to verify the screen assertions.
final class WorldTreeUITests: XCTestCase {
    let game = XCUIApplication(bundleIdentifier:"org.worldtree.knowledge.beta")
    var w:CGFloat = 1194, h:CGFloat = 834, s:CGFloat = 1, x:CGFloat=597, y:CGFloat=407
    func waitFor(_ seconds:Double){Thread.sleep(forTimeInterval:seconds)}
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
        tap(2*x*0.266,2*y*0.734)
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
        screen("05-keyboard")
        let keyboard=game.keyboards.firstMatch
        if keyboard.exists {
            print("WTUI keyboard true")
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
        } else {
            print("WTUI no software keyboard")
            let done=game.toolbars.buttons.firstMatch
            if done.exists { done.tap() }
        }
        screen("07-entry")
        tap(x-21,y+6)
        waitFor(2.8)
        screen("08-model-unavailable")
        tap(x+308,y+286)
        screen("09-retry")
        game.terminate()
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
        tap(2*x*0.266,2*y*0.734+81)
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
