import AppKit
import ApplicationServices
import CoreGraphics

// Only rotate the dedicated simulator, never send global input or request a permission.
let names = ["WorldTree Beta 0.1 QA", "WorldTree Beta 0.1 QA 072023"]
let running = NSRunningApplication.runningApplications(withBundleIdentifier: "com.apple.iphonesimulator")
guard running.count == 1, let sim = running.first, sim.isActive, AXIsProcessTrusted() else {exit(3)}
let tree = AXUIElementCreateApplication(sim.processIdentifier)
func attr<T>(_ node: AXUIElement, _ name: String) -> T? {
    var value: CFTypeRef?
    guard AXUIElementCopyAttributeValue(node, name as CFString, &value) == .success else {return nil}
    return value as? T
}
func portrait() -> Bool? {
    guard let win: AXUIElement = attr(tree, kAXFocusedWindowAttribute),
          let title: String = attr(win, kAXTitleAttribute),
          names.contains(where:{ title == $0 || title.hasPrefix($0 + " – iOS ") }),
          let size: AXValue = attr(win, kAXSizeAttribute) else {return nil}
    var rect = CGSize.zero
    guard AXValueGetValue(size, .cgSize, &rect),rect.width > 0 else {return nil}
    return rect.height > rect.width
}

// A headless XCTest can leave the onscreen bezel on the opposite edge.
// If necessary, pass briefly through portrait to synchronize it to the OS.
func rotate(_ key: CGKeyCode, intoPortrait:Bool) -> Bool {
    guard sim.isActive,portrait() == !intoPortrait,
          let src=CGEventSource(stateID:.privateState),
          let down=CGEvent(keyboardEventSource:src,virtualKey:key,keyDown:true),
          let up=CGEvent(keyboardEventSource:src,virtualKey:key,keyDown:false) else {return false}
    down.flags = .maskCommand
    up.flags = .maskCommand
    down.postToPid(sim.processIdentifier)
    usleep(86000)
    up.postToPid(sim.processIdentifier)
    for _ in 1...20 {
        usleep(130000)
        if portrait()==intoPortrait {
            usleep(720000)
            return sim.isActive && portrait()==intoPortrait
        }
    }
    return false
}
for _ in 1...15 {
    if portrait() != nil {break}
    usleep(130000)
}
guard let tall=portrait() else {exit(4)}
if tall {
    if !rotate(124,intoPortrait:false) {exit(5)}
} else if CommandLine.arguments.contains("--flip") {
    if !rotate(123,intoPortrait:true) || !rotate(123,intoPortrait:false) {exit(6)}
}
