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
          names.contains(title),
          let size: AXValue = attr(win, kAXSizeAttribute) else {return nil}
    var rect = CGSize.zero
    guard AXValueGetValue(size, .cgSize, &rect),rect.width > 0 else {return nil}
    return rect.height > rect.width
}
guard let tall = portrait() else {exit(4)}
if !tall {exit(0)}
guard sim.isActive, let src = CGEventSource(stateID: .privateState),
      let down = CGEvent(keyboardEventSource: src, virtualKey: 123, keyDown: true),
      let up = CGEvent(keyboardEventSource: src, virtualKey: 123, keyDown: false) else {exit(5)}
down.flags = .maskCommand
up.flags = .maskCommand
down.postToPid(sim.processIdentifier)
usleep(88000)
up.postToPid(sim.processIdentifier)
for _ in 1...15 {
    usleep(140000)
    if portrait() == false {exit(0)}
}
exit(6)
