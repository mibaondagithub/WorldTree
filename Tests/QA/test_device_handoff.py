"""Test the handoff using synthetic responses only. Never invoke Apple tools."""
import json
from pathlib import Path
import plistlib
import re
import subprocess
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

from Tools import ipad


class DeviceHandoff(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.device = {"identifier":"test-device","hardwareProperties":{"udid":"test-tablet"}}
        self.details = (self.device, ["local-identity"], {"TESTTEAM01"})

    def test_json_before_bundle_identifier(self):
        payload = json.dumps({"result":{"process":{"processIdentifier":77}}}).encode()
        with patch.object(ipad,"capture",return_value=payload) as capture:
            ipad.device_result("device","process","launch","--device","test-device",
                               "--terminate-existing",ipad.APP_ID)
            cmd = capture.call_args.args[0]
            self.assertEqual(cmd[-3:], ["--json-output","-",ipad.APP_ID])
            self.assertIn("--terminate-existing",cmd)
            ipad.device_result("device","install","app","--device","test-device","test.app")
            self.assertEqual(capture.call_args.args[0][-3:], ["--json-output","-","test.app"])

    def test_existing_application_is_preserved(self):
        folder=self.root/"Builds/Beta/try"
        project=folder/"iOS"/ipad.PROJECT
        project.mkdir(parents=True)
        (project/"project.pbxproj").write_text("test")
        (folder/"revision").write_text("fixture")
        with patch.object(ipad,"ROOT",self.root), patch.object(ipad.os,"umask"), \
             patch.object(ipad.sys,"argv",["ipad.py","try","install"]), \
             patch.object(ipad,"inspect",return_value=self.details), \
             patch.object(ipad,"device_result",return_value={"apps":[{"bundleIdentifier":ipad.APP_ID}]}) as dev, \
             patch.object(ipad,"build") as build, patch.object(ipad,"launch") as launch:
            with self.assertRaisesRegex(ipad.Blocked,"already present"):
                ipad.main()
            self.assertEqual(dev.call_count,1)
            self.assertEqual(dev.call_args.args[:3],("device","info","apps"))
            build.assert_not_called()
            launch.assert_not_called()

    def test_rebuild_never_overwrites_a_failed_attempt(self):
        (self.root/"device-compile.log").write_text("earlier failure")
        (self.root/"DeviceDerived").mkdir()
        def fake(cmd, **kwargs):
            self.assertNotIn("-allowProvisioningUpdates",cmd)
            self.assertNotIn("-allowProvisioningDeviceRegistration",cmd)
            self.assertIn("CODE_SIGN_IDENTITY=Apple Development",cmd)
            self.assertIn(str(self.root/"DeviceDerived-2"),cmd)
            kwargs["stdout"].write(b"** BUILD SUCCEEDED **")
            return subprocess.CompletedProcess(cmd,0)
        with patch.object(ipad.subprocess,"run",side_effect=fake), \
             patch.object(ipad,"verify") as check, patch("builtins.print"):
            product=ipad.build(self.root,self.details)
            check.assert_called_once_with(product,True,"test-tablet","TESTTEAM01")
        self.assertEqual((self.root/"device-compile.log").read_text(),"earlier failure")
        self.assertTrue((self.root/"device-compile-2.log").exists())

    def test_missing_or_ambiguous_signing(self):
        with patch.object(ipad.subprocess,"run") as shell:
            for keys,teams in (([],{"TESTTEAM01"}),(["key"],set()),(["key"],{"team1","team2"})):
                with self.assertRaises(ipad.Blocked):
                    ipad.build(self.root,(self.device,keys,teams))
            shell.assert_not_called()

    def test_profile_must_match_device_team_and_development(self):
        source=(ipad.ROOT/"Assets/Core/Beta.cs").read_text()
        title=re.search(r'const string Title\s*=\s*"([^"]+)"',source)[1]
        (self.root/"Data").mkdir()
        (self.root/"Data/level0").write_bytes(b"fixture")
        (self.root/"main").write_bytes(b"fixture")
        (self.root/"Info.plist").write_bytes(plistlib.dumps(dict(DTPlatformName="iphoneos",
            UIDeviceFamily=[2], CFBundleIdentifier=ipad.APP_ID, CFBundleDisplayName=title,
            CFBundleExecutable="main")))
        profile = {"TeamIdentifier":["TESTTEAM01"],"ProvisionedDevices":["test-tablet"],
                   "Entitlements":{"get-task-allow":True}}
        for override in ({},{"TeamIdentifier":["OTHER"]},{"ProvisionedDevices":["other"]},
                         {"Entitlements":{"get-task-allow":False}}):
            results = [b"arm64", b"cmd LC_LOAD_WEAK_DYLIB cmdsize 32 name /System/FoundationModels.framework/",
                       b"",plistlib.dumps(dict(profile,**override))]
            with self.subTest(change=override), patch.object(ipad,"capture",side_effect=results), patch("builtins.print"):
                if override:
                    with self.assertRaises(ipad.Blocked):
                        ipad.verify(self.root,True,"test-tablet","TESTTEAM01")
                else:
                    ipad.verify(self.root,True,"test-tablet","TESTTEAM01")

    def test_launch_must_remain_alive(self):
        for rows in ([],[{"processIdentifier":11}],[{"processIdentifier":77}]):
            results = [{"process":{"processIdentifier":77}},{"runningProcesses":rows}]
            with patch.object(ipad,"device_result",side_effect=results), \
                 patch.object(ipad.time,"sleep") as pause, patch("builtins.print"):
                if rows and rows[0]["processIdentifier"]==77:
                    self.assertEqual(ipad.launch("test-device",True),77)
                else:
                    with self.assertRaises(ipad.Blocked):
                        ipad.launch("test-device")
                pause.assert_called_once_with(7)
