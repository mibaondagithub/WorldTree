namespace WorldTree
{
    internal static class WheelModel
    {
        internal static bool Try(double flowKgS, double headM, double effPct,
            out double input, out double shaft, out double other)
        {
            input = shaft = other = 0;
            // Exact membership also rejects NaN and both infinities.
            if ((flowKgS != 2 && flowKgS != 4 && flowKgS != 6) ||
                (headM != 1.5 && headM != 3 && headM != 4.5) ||
                (effPct != 0 && effPct != 50 && effPct != 75 && effPct != 100))
                return false;

            input = flowKgS * 10 * headM;
            shaft = input * effPct / 100;
            other = input - shaft;
            return true;
        }
    }
}
