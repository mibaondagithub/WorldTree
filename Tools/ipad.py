"""Private iPad handoff for this game's Unity-iPhone project. No identifiers are printed in the handoff.
check is read only. compile is unsigned. install uses an existing development team and
local credentials. Reopening explicitly restarts only the installed WorldTree beta.
"""
import argparse
import json
import os
import pathlib
import plistlib
import re
import subprocess
import sys
import time

ROOT = pathlib.Path(__file__).resolve().parents[1]
APP_ID = 'org.worldtree.knowledge.beta'
TARGET = 'Unity-iPhone'
PROJECT = 'Unity-iPhone.xcodeproj'
PRODUCT = 'ProductName.app'


class Blocked(Exception):
    pass


def need(ok, what):
    if not ok:
        raise Blocked(what)


def capture(cmd, timeout=40):
    try:
        result = subprocess.run(cmd, timeout=timeout, capture_output=True)
    except (OSError, subprocess.TimeoutExpired):
        raise Blocked('Local tool unavailable or timed out: ' + cmd[0]) from None
    need(result.returncode == 0, 'Command unavailable. Check connection, trust and signing in Xcode (' + cmd[0] + ')')
    return result.stdout


def device_result(*args):
    # The launch command treats trailing values after the bundle identifier
    # as arguments for the game. Keep the JSON option before that boundary.
    tail = ['--json-output', '-']
    if args[:3] in (('device','process','launch'), ('device','install','app')):
        command = [*args[:-1], *tail, args[-1]]
    else:
        command = [*args, *tail]
    raw = capture(['xcrun', 'devicectl', *command], 75)
    try:
        parsed = json.loads(raw)
        if parsed.get('info', {}).get('outcome') == 'failed':
            raise Blocked('Device operation failed. Check the device in Xcode.')
        return parsed['result']
    except (ValueError, KeyError):
        raise Blocked('Unrecognized device output. No further operation attempted.') from None


def select(table, attached):
    # Require agreement between CoreDevice and Xcode. A simulator, a stale
    # wireless pairing or another device family cannot be selected.
    matches = []
    for device in table:
        h = device.get('hardwareProperties', {})
        is_pro = 'ipad pro' in h.get('marketingName', '').lower() or h.get('productType') in ('iPad14,3', 'iPad14,4')
        if not is_pro or not h.get('udid') or not device.get('identifier'):
            continue
        if device.get('connectionProperties', {}).get('pairingState') != 'paired':
            continue
        pair = next((r for r in attached if r.get('identifier') == h['udid']
                     and r.get('simulator') is False and r.get('available') is True
                     and r.get('platform', '').endswith('iphoneos')), None)
        if pair:
            matches.append(device)
    return matches


def inspect(project):
    current = device_result('list', 'devices').get('devices', [])
    attached = json.loads(capture(['xcrun', 'xcdevice', 'list', '--timeout', '5']))
    physical = [d for d in attached if d.get('simulator') is False and d.get('platform', '').endswith('iphoneos')]
    matches = select(current, physical)
    raw = capture(['security', 'find-identity', '-v', '-p', 'codesigning']).decode(errors='replace')
    identities = [s for s in raw.splitlines() if re.search(r'"\s*(Apple Development|iPhone Developer):', s)]
    places = ('MobileDevice/Provisioning Profiles', 'Developer/Xcode/UserData/Provisioning Profiles')
    count = sum(len(list((pathlib.Path.home() / 'Library' / p).glob('*.mobileprovision'))) for p in places)
    pbx = (project / 'project.pbxproj').read_text()
    teams = set(re.findall(r'\bDEVELOPMENT_TEAM\s*=\s*"?([A-Z0-9]{10})"?;', pbx))
    need(APP_ID in pbx, 'Unexpected project bundle identifier')
    destinations = capture(['xcodebuild', '-project', str(project), '-scheme', TARGET,
                            '-disableAutomaticPackageResolution', '-showdestinations']).decode(errors='replace')
    print('Physical iOS devices', len(physical), '| paired and available iPad Pro', len(matches))
    print('Apple development identities', len(identities), '| local profiles', count, '| configured teams', len(teams))
    print('Generic iOS destination', 'yes' if 'Generic iOS Device' in destinations or 'placeholder' in destinations else 'unknown')
    need(len(matches) == 1, 'Connect and unlock one target iPad Pro, confirm trust and check its availability in Xcode.')
    device = matches[0]
    udid = device['hardwareProperties']['udid']
    props = device.get('deviceProperties', {})
    print('Reported system', props.get('osVersionNumber','unknown'), '| Developer Mode', props.get('developerModeStatus', 'unknown'))
    need(props.get('developerModeStatus') != 'disabled', 'Developer Mode is not available for this target.')
    need(udid in destinations.split('Ineligible destinations')[0], 'The actual project has no eligible destination for this iPad.')
    return device, identities, teams


def verify(app, signed=False, udid=None, team=None):
    root = (ROOT / 'Assets/Core/Beta.cs').read_text()
    title = re.search(r'const string Title\s*=\s*"([^"]+)"', root)[1]
    metadata = plistlib.loads((app / 'Info.plist').read_bytes())
    need(metadata.get('DTPlatformName') == 'iphoneos' and metadata.get('UIDeviceFamily') == [2], 'Not an iPad device app')
    need(metadata.get('CFBundleIdentifier') == APP_ID and metadata.get('CFBundleDisplayName') == title,
         'Incorrect product or display name')
    need((app / 'Data/level0').stat().st_size and (app / metadata['CFBundleExecutable']).is_file(), 'Missing game payload')
    binary = app / 'Frameworks/UnityFramework.framework/UnityFramework'
    need('arm64' in capture(['xcrun','lipo','-archs',str(binary)]).decode(), 'Missing arm64 Unity binary')
    linkage = capture(['xcrun','otool','-l',str(binary)]).decode()
    need(re.search(r'cmd LC_LOAD_WEAK_DYLIB\s+cmdsize \d+\s+name .*/FoundationModels\.framework/', linkage),
         'Expected optional local inference framework')
    if signed:
        capture(['codesign','--verify','--deep','--strict',str(app)])
        raw = capture(['security','cms','-D','-i',str(app/'embedded.mobileprovision')])
        profile = plistlib.loads(raw)
        need(team and team in profile.get('TeamIdentifier', []),
             'The development profile and the configured game team differ')
        need(udid in profile.get('ProvisionedDevices', []), 'Provisioning profile does not include this iPad')
        need(profile.get('Entitlements', {}).get('get-task-allow') is True,
             'Only an existing development profile may be used')
    print('Verified device product, iPad family, Japanese title, scene, arm64 and weak model link.')
    return metadata


def build(folder, signed=None):
    project = folder/'iOS'/PROJECT
    derived = folder/('DeviceDerived' if signed else 'Derived')
    log = folder/('device-compile.log' if signed else 'release-compile.log')
    # Keep the original logs even after a failed signing attempt. A retry
    # always builds fresh for the current developer identity and target.
    serial = 1
    while signed and (log.exists() or derived.exists()):
        serial += 1
        derived = folder/f'DeviceDerived-{serial}'
        log = folder/f'device-compile-{serial}.log'
    need(not log.exists() and not derived.exists(), 'Build output already exists. Use verify, or a fresh build directory.')
    args = ['xcodebuild','-project',str(project),'-scheme',TARGET,'-configuration','Release','-sdk','iphoneos',
            '-derivedDataPath',str(derived),'-jobs','3','-disableAutomaticPackageResolution','-destination']
    udid = None
    if signed:
        device, identities, teams = signed
        need(identities, 'No valid Apple development identity. Check the existing Xcode account.')
        need(len(teams) == 1, 'Select the existing approved team in the game project. No automatic team changes.')
        udid = device['hardwareProperties']['udid']
        args += ['platform=iOS,id=' + udid, 'CODE_SIGN_IDENTITY=Apple Development']
    else:
        args += ['generic/platform=iOS','CODE_SIGNING_ALLOWED=NO','CODE_SIGNING_REQUIRED=NO']
    # No automatic registration, provisioning updates, credential arguments or team overrides.
    # Xcode's products are local only. Never copy the device build log to Git.
    with log.open('xb') as f:
        result = subprocess.run(args+['build'],cwd=project.parent,stdout=f,stderr=subprocess.STDOUT)
    need(result.returncode == 0 and b'** BUILD SUCCEEDED **' in log.read_bytes(), 'Compile failed. Inspect the private build log in the output folder.')
    app = derived/'Build/Products/Release-iphoneos'/PRODUCT
    verify(app, signed is not None, udid, next(iter(teams)) if signed else None)
    print('Built', app)
    return app


def launch(identifier, relaunch=False):
    args = ['device','process','launch','--device',identifier]
    if relaunch:
        args.append('--terminate-existing')
    result = device_result(*args, APP_ID)
    proc = result.get('process', {})
    pid = proc.get('processIdentifier')
    need(pid, 'Launch command returned, but process not confirmed. Check the device.')
    time.sleep(7)
    rows = device_result('device','info','processes','--device',identifier,
                         '--filter','processIdentifier == ' + str(int(pid))).get('runningProcesses', [])
    need(any(str(row.get('processIdentifier')) == str(pid) for row in rows),
         'Game process not verified seven seconds after launch. Inspect the device.')
    print('Process remained running for seven seconds. Check the visible title and touch path separately.')
    return pid


def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('build_id')
    ap.add_argument('action', choices=['check','compile','verify','install','relaunch'], nargs='?', default='check')
    args = ap.parse_args()
    need(re.fullmatch(r'[a-zA-Z0-9][a-zA-Z0-9._-]*', args.build_id), 'Invalid build tag')
    folder = ROOT/'Builds/Beta'/args.build_id
    project = folder/'iOS'/PROJECT
    need((folder/'revision').is_file() and (project/'project.pbxproj').is_file(), 'Game export not found')
    os.umask(0o077)
    if args.action == 'compile':
        build(folder)
    elif args.action == 'verify':
        verify(folder/'Derived/Build/Products/Release-iphoneos'/PRODUCT)
    else:
        details = inspect(project)
        device, identities, teams = details
        if args.action == 'check':
            need(identities and len(teams)==1, 'Existing signing identity and game team required.')
            print('Prerequisites visible. Signing, installation and play remain separate checks.')
            return
        identifier = device['identifier']
        existing = device_result('device','info','apps','--device',identifier,'--bundle-id',APP_ID,'--include-all-apps')
        apps = existing.get('apps')
        need(isinstance(apps,list), 'Could not confirm installed app state')
        if args.action == 'install':
            need(not apps, 'The beta bundle ID is already present. No update, removal or replacement attempted.')
            app = build(folder, details)
            device_result('device','install','app','--device',identifier,str(app))
            print('Install returned successfully.')
            launch(identifier)
        else:
            need(len(apps)==1 and apps[0].get('bundleIdentifier')==APP_ID, 'No exact game app found')
            launch(identifier, True)


if __name__ == '__main__':
    try:
        main()
    except (Blocked, FileNotFoundError, KeyError, ValueError, OSError) as exc:
        sys.exit('BLOCKED. ' + (str(exc) if isinstance(exc, Blocked) else type(exc).__name__))
