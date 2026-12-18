"""Exercise framing with synthetic bytes only. No learner input or device access."""
import io,json,struct,unittest
from worker import transaction

class Probe:
    def __init__(self): self.requests=0
    def handle(self,q,pixels):
        self.requests+=1
        self.kept=pixels
        self.had_frame=bool(pixels and pixels[-1])
        if q.get('break'):raise ValueError('deliberate')
        return {'status':'ok'}

def frame(body):
    return struct.pack('<I',len(body))+body

class Transport(unittest.TestCase):
    def test_fail_before_delivery(self):
        for msg in [b'[]',b'{}{}',b'{',b'\xff',b'{"w":1,"w":2}',b'{"t":NaN}',
                    b'{"height":true}',b'{"width":384,"height":384}',
                    b'{"feature":"04","step":"see","width":512,"height":512}']:
            src=io.BytesIO(frame(msg));dst=io.BytesIO();p=Probe()
            with self.assertRaises(ValueError):transaction(src,dst,p)
            self.assertEqual((p.requests,dst.tell()),(0,0))
    def test_bounded(self):
        for n in [0,65536,2**32-1]:
            with self.assertRaises(ValueError):
                transaction(io.BytesIO(struct.pack('<I',n)),io.BytesIO(),Probe())
        for data in [b'a',frame(b'{}')[:-1],frame(b'{"feature":"04","step":"see","width":384,"height":384}')+b'fake']:
            with self.assertRaises(EOFError):
                transaction(io.BytesIO(data),io.BytesIO(),Probe())
    def test_discard_on_both_paths(self):
        for development in [False,True]:
            for fail in [False,True]:
                q={'feature':'04','step':'specimen' if development else 'see','width':384,'height':384,'break':fail}
                body=frame(json.dumps(q).encode())+b'\x79'*(384*384*3)
                src=io.BytesIO(body);dst=io.BytesIO();p=Probe()
                transaction(src,dst,p)
                self.assertEqual((p.requests,p.had_frame,any(p.kept),src.tell()),(1,True,False,len(body)))
                reply=dst.getvalue()
                self.assertEqual(struct.unpack('<I',reply[:4])[0],len(reply)-4)
                self.assertEqual(json.loads(reply[4:])['status'],'failed' if fail else 'ok')
