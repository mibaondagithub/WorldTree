"""Synthetic independent measurements. Do not accept an unstated rescaling."""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[2]/'Tools'))
from inquiry_verdict import numerical_match


class UnitAgreement(unittest.TestCase):
    def test_explicit_decimal_relation(self):
        trial=dict(unit='％',valueA=45,valueB=75)
        review=dict(measure=[.45,.75],abJa='0.45（45％）と0.75（75％）')
        self.assertTrue(numerical_match(trial,review))
        self.assertFalse(numerical_match(trial,dict(review,abJa='割合の差')))
        self.assertFalse(numerical_match(trial,dict(review,abJa='0.45（54％）と0.75（75％）')))
        self.assertFalse(numerical_match(dict(trial,unit='kg'),review))
        self.assertFalse(numerical_match(dict(trial,valueA=44.998),review))

    def test_no_adaptive_units(self):
        trial=dict(unit='%',valueA=.7,valueB=45)
        review=dict(measure=[.7,45],abJa='0.7％から45％')
        self.assertTrue(numerical_match(trial,review))
        self.assertFalse(numerical_match(dict(trial,valueA=70),review))
        self.assertFalse(numerical_match({},review))
