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
