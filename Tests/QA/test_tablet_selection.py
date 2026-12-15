"""Private target selection. No Apple calls or real device data."""
import unittest
from copy import deepcopy
from Tools.ipad import select


class TabletSelection(unittest.TestCase):
    def setUp(self):
        self.item = {
            'identifier': 'test-only', 'connectionProperties':{'pairingState':'paired'},
            'hardwareProperties':{'marketingName':'iPad Pro', 'udid':'unit-test'}
        }
        self.peer = {'simulator':False,'identifier':'unit-test','available':True,'platform':'com.apple.platform.iphoneos'}

    def test_one_target(self):
        self.assertEqual(select([self.item], [self.peer]), [self.item])

    def test_absent_and_unsupported(self):
        for entries in ([], [dict(self.peer, available=False)], [dict(self.peer, simulator=True)],
                        [dict(self.peer, platform='macosx')], [dict(self.peer, identifier='other')]):
            with self.subTest(entries=entries):
                self.assertEqual(select([self.item], entries), [])

    def test_other_device_or_unpaired(self):
        wrong = deepcopy(self.item)
        wrong['hardwareProperties']['marketingName'] = 'iPhone'
        self.assertEqual(select([wrong], [self.peer]), [])
        wrong['hardwareProperties']['marketingName'] = 'iPad Pro'
        wrong['connectionProperties']['pairingState'] = 'unpaired'
        self.assertEqual(select([wrong], [self.peer]), [])

    def test_preserves_ambiguity(self):
        other = deepcopy(self.item)
        other['hardwareProperties']['udid'] = other['identifier'] = 'second-test'
        self.assertEqual(len(select([self.item, other], [self.peer, dict(self.peer, identifier='second-test')])), 2)
