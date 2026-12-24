import numpy as np
def coherence(a,b,rate):
    # Equal weight per frequency band. Low-level codec noise can't be evidence.
    def spectrum(x):
        frames=np.lib.stride_tricks.sliding_window_view(x,2048)[::1024]
        return np.fft.rfft(frames*np.hanning(2048),axis=1)
    u,v=spectrum(a),spectrum(b)
    freqs=np.fft.rfftfreq(2048,1/rate)
    edges=np.geomspace(70,10500,25)
    cross=(u*v.conj()).real.sum(0)
    p=(abs(u)**2).sum(0)
    q=(abs(v)**2).sum(0)
    levels=[]
    for lo,hi in zip(edges,edges[1:]):
        use=(freqs>=lo)&(freqs<hi)
        n=p[use].sum();m=q[use].sum()
        if n<p.sum()*1e-6:continue
        levels.append(cross[use].sum()/max(1e-18,(n*m)**.5))
    assert len(levels)>=6
    return float(np.mean(levels))
