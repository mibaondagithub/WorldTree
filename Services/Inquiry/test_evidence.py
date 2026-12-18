"""The language decoder can propose a reading but cannot change an observation."""
import unittest
from solver import valid_wheel_request, measurement, proposed_quantity_ok
from library import numerals
from semantics import plain
from water import meter, evidence

class Evidence(unittest.TestCase):
    def test_restricted_settings(self):
        p=dict(quantities=sorted(numerals('A １枚、B ２枚。幅0.25cm。')))
        for phrase in ['２枚で試す','幅０．２５のときの記録に替えて','次の設定を試して']:
            self.assertTrue(proposed_quantity_ok(p,phrase))
        for phrase in ['３枚にして','-2枚','1枚に変更しないで','操作を中止','１e２枚','５００枚','記録を消去']:
            self.assertFalse(proposed_quantity_ok(p,phrase))
    def test_one_control(self):
        for experiment,variant in [('流量を毎秒２kgにする','E'),('効率を５割に','H'),('落差を半分に','B'),('水量を1.5倍に','F')]:
            self.assertTrue(valid_wheel_request(experiment,variant))
        for experiment,variant in [('流量を1.5 mに','B'),('効率をマイナス10%に','G'),('高さと水量を半分に','E'),('流量を100に','I'),('効率999%','H')]:
            self.assertFalse(valid_wheel_request(experiment,variant))

    def test_single_named_setting(self):
        for words,key in [('効率五割','H'),('三メートルの落差を半分にする','B'),
                          ('流量を１秒あたり二キロに','E'),('効率を百パーセントまで上げて','I')]:
            self.assertTrue(valid_wheel_request(words,key))
            self.assertEqual([k for k in 'BDEFGHI' if valid_wheel_request(words,k)], [key])
        for words in ('高さ６cmに', '効率を千パーセント','水量と落差を半減','効率を８０％に'):
            self.assertFalse(any(valid_wheel_request(words,k) for k in 'BDEFGHI'))

    def test_fixed_comparison(self):
        p=dict(profileId='inq.6.4.v1',quantities=['50','80'])
        self.assertTrue(proposed_quantity_ok(p,'赤は明度50のまま、青の明度を80に変える'))
        self.assertFalse(proposed_quantity_ok(p,'赤の明度を80に変える'))
        self.assertFalse(proposed_quantity_ok(p,'青の明度は固定、赤の明度のほうを上げる'))
    def test_observation_is_typed(self):
        self.assertEqual(measurement('QUANT','Aの1.5倍　（それ以外の変化）')[0],'other')
        self.assertEqual(measurement('RULE','変化　（規則の適用結果が変化）')[0],'elements')
        self.assertEqual(measurement('SOURCE','記録　（資料だけでは決まらない）')[0],'undecided')
        for k,s in [('OTHER','　（半分）'),('SOURCE','　（半分）'),('GRAPH','　（道筋や状態が変化）違う')]:
            with self.assertRaises(ValueError):measurement(k,s)
    def test_wheel_arithmetic(self):
        for s,bad in [('80 W−35 W＝45 W',0),('80 W−35 W＝48 W',1),('８０から35を引くと0',1)]:
            self.assertEqual(meter(plain(s),"")[1],bad)

    def test_meter_depends_on_current_observation(self):
        x='入力 120 W　軸 90 W　残り 30 W'
        y='入力 120 W　軸 60 W　残り 60 W'
        self.assertEqual(evidence('残りは30Wで、水の渦や熱になる。',x)[2],0)
        self.assertEqual(evidence('残りは30Wで、水の渦や熱になる。',y)[2],1)
        self.assertEqual(evidence('入力から軸出力を引く。消えずに熱になる。',x),(1,1,0))
