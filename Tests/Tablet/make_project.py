"""Create a disposable standalone XCUITest runner. Does not edit the game project or any signing settings."""
from pathlib import Path
import shutil, sys
out = Path(sys.argv[1]).resolve()
out.mkdir(parents=True,exist_ok=False)
source = Path(__file__).with_name("WorldTreeUITests.swift")
shutil.copyfile(source,out/source.name)
x = out / "Tablet.xcodeproj"
schemes = x / "xcshareddata/xcschemes"
schemes.mkdir(parents=True)
(x/"project.pbxproj").write_text("""// !$*UTF8*$!
{
 archiveVersion = 1;
 classes = {};
 objectVersion = 56;
 objects = {
    AB0000000000000000000001 = {
       isa = PBXProject;
       attributes = {BuildIndependentTargetsInParallel = 1; LastSwiftUpdateCheck = 1600; LastUpgradeCheck = 1600;};
       buildConfigurationList = AB0000000000000000000002;
       compatibilityVersion = "Xcode 14.0";
       developmentRegion = en;
       knownRegions = (en, Base);
       hasScannedForEncodings = 0;
       mainGroup = AB0000000000000000000003;
       productRefGroup = AB0000000000000000000004;
       projectDirPath = "";
       projectRoot = "";
       targets = (AB0000000000000000000005);
    };
    AB0000000000000000000002 = {isa = XCConfigurationList; buildConfigurations = (AB0000000000000000000006); defaultConfigurationIsVisible = 0; defaultConfigurationName = Debug; };
    AB0000000000000000000003 = {isa = PBXGroup; children = (AB0000000000000000000008,AB0000000000000000000004); sourceTree = "<group>"; };
    AB0000000000000000000004 = {isa = PBXGroup; children = (AB0000000000000000000009); name = Products; sourceTree = "<group>"; };
    AB0000000000000000000005 = {
       isa=PBXNativeTarget;
       buildConfigurationList = AB0000000000000000000007;
       buildPhases = (AB000000000000000000000A,AB000000000000000000000B,AB000000000000000000000C);
       buildRules = ();
       dependencies = ();
       name = Tablet;
       productName = Tablet;
       productReference = AB0000000000000000000009;
       productType = "com.apple.product-type.bundle.ui-testing";
    };
    AB0000000000000000000006 = {isa = XCBuildConfiguration; buildSettings = {
       ALWAYS_SEARCH_USER_PATHS = NO;
       CLANG_ENABLE_MODULES = YES;
       CLANG_ENABLE_OBJC_ARC = YES;
       COPY_PHASE_STRIP = NO;
       ENABLE_TESTABILITY = YES;
       IPHONEOS_DEPLOYMENT_TARGET = 16.0;
       ONLY_ACTIVE_ARCH = YES;
       SDKROOT = iphonesimulator;
       SWIFT_VERSION = 5.0;
       SWIFT_OPTIMIZATION_LEVEL = "-Onone";
    }; name = Debug; };
    AB0000000000000000000007 = {isa = XCConfigurationList; buildConfigurations = (AB000000000000000000000D); defaultConfigurationIsVisible = 0; defaultConfigurationName = Debug; };
    AB0000000000000000000008 = {isa=PBXFileReference; lastKnownFileType=sourcecode.swift; path=WorldTreeUITests.swift; sourceTree="<group>"; };
    AB0000000000000000000009 = {isa=PBXFileReference; explicitFileType=wrapper.cfbundle; includeInIndex=0; path=Tablet.xctest; sourceTree=BUILT_PRODUCTS_DIR; };
    AB000000000000000000000A = {isa = PBXSourcesBuildPhase; buildActionMask = 2147483647; files = (AB000000000000000000000E); runOnlyForDeploymentPostprocessing = 0; };
    AB000000000000000000000B = {isa = PBXFrameworksBuildPhase; buildActionMask = 2147483647; files = (); runOnlyForDeploymentPostprocessing = 0; };
    AB000000000000000000000C = {isa = PBXResourcesBuildPhase; buildActionMask = 2147483647; files = (); runOnlyForDeploymentPostprocessing = 0; };
    AB000000000000000000000D = {isa = XCBuildConfiguration; buildSettings = {
       GENERATE_INFOPLIST_FILE = YES;
       INFOPLIST_KEY_CFBundleDisplayName = "WorldTree UI Tests";
       MARKETING_VERSION = 1.0;
       CURRENT_PROJECT_VERSION = 1;
       PRODUCT_BUNDLE_IDENTIFIER = org.worldtree.knowledge.TabletUITests;
       PRODUCT_NAME = "$(TARGET_NAME)";
       SUPPORTED_PLATFORMS = iphonesimulator;
       TARGETED_DEVICE_FAMILY = 2;
       SWIFT_EMIT_LOC_STRINGS = NO;
       SWIFT_VERSION = 5.0;
    }; name = Debug; };
    AB000000000000000000000E = {isa=PBXBuildFile; fileRef=AB0000000000000000000008; };
 };
 rootObject = AB0000000000000000000001;
}
""")
ref='<BuildableReference BuildableIdentifier="primary" BlueprintIdentifier="AB0000000000000000000005" BuildableName="Tablet.xctest" BlueprintName="Tablet" ReferencedContainer="container:Tablet.xcodeproj"></BuildableReference>'
(schemes/"Tablet.xcscheme").write_text(f"""<?xml version="1.0" encoding="UTF-8"?>
<Scheme LastUpgradeVersion="1600" version="1.7">
<BuildAction parallelizeBuildables="YES" buildImplicitDependencies="YES"><BuildActionEntries>
<BuildActionEntry buildForTesting="YES" buildForRunning="NO" buildForProfiling="NO" buildForArchiving="NO" buildForAnalyzing="NO">{ref}</BuildActionEntry>
</BuildActionEntries></BuildAction>
<TestAction buildConfiguration="Debug" selectedDebuggerIdentifier="Xcode.DebuggerFoundation.Debugger.LLDB" selectedLauncherIdentifier="Xcode.DebuggerFoundation.Launcher.LLDB" shouldUseLaunchSchemeArgsEnv="YES">
<Testables><TestableReference skipped="NO" parallelizable="NO">{ref}</TestableReference></Testables>
</TestAction>
<LaunchAction buildConfiguration="Debug" />
<ProfileAction buildConfiguration="Debug"/>
<AnalyzeAction buildConfiguration="Debug"/>
<ArchiveAction buildConfiguration="Debug" />
</Scheme>
""")
