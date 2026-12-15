using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley : ITerrain
    {
        const float Water = -1.4f;
        readonly System.Random seed = new System.Random(7319);
        readonly List<Rect> obstacles = new List<Rect>();
        Transform wheel, streaks, eddies, spray;
        float Rand(float lo, float hi) => Lerp(lo, hi, (float)seed.NextDouble());
        static float Ease(float a, float b, float x) => SmoothStep(0,1,InverseLerp(a,b,x));
        static float Road(float z) => 1.18f * Sin(.22f*z) * Ease(10,19,Abs(z-30));
        static float Deck(float z) => .72f * (1 + Cos((z-30)*PI/10)) * .5f;

        // Metres. Both shores terminate in the same level sill, with a separate
        // recessed millrace running from the north shore under the paddles.
        static float Land(float x, float z)
        {
            float side = Ease(3,24,Abs(x));
            float folds = .15f*Sin(.36f*z+.19f*x) + .12f*Cos(.45f*x-.21f*z)
                + side*(2.4f + 1.45f*Sin(.21f*x+.16f*z) + .85f*Cos(.31f*z-.28f*x));
            float hills = folds * Ease(10,17,Abs(z-30)) + 8.2f*Ease(56,78,z);
            float race = Ease(5.5f,6.5f,x)*Ease(15,14,x)*Ease(57,56,z)*Ease(39,40,z);
            return Lerp(hills,-2.1f,race);
        }

        public float Height(float x, float z)
        {
            if (z > 20 && z < 40) return Deck(z);
            // Match the two triangles of each half-metre ground cell exactly.
            float a = Floor(x*2)*.5f, b = Floor(z*2)*.5f;
            float u = 2*(x-a), v = 2*(z-b);
            float left = Land(a,b+.5f), right = Land(a+.5f,b);
            return u+v <= 1 ? (1-u-v)*Land(a,b)+u*right+v*left
                : (u+v-1)*Land(a+.5f,b+.5f)+(1-u)*left+(1-v)*right;
        }

        public bool Walkable(float x, float z)
        {
            if (!(Abs(x)<=34 && z>=-22 && z<=88)) return false;
            if (z>20 && z<40) return Abs(x)<=3.4f;
            if (x>5.25f && x<15.25f && z>=40 && z<57.25f) return false;
            foreach (var rect in obstacles)
                if (rect.Contains(new Vector2(x,z))) return false;
            return true;
        }

        void Reserve(float x, float z, float rx, float rz)
            => obstacles.Add(new Rect(x-rx,z-rz,2*rx,2*rz));

        public void Build(Transform parent, Func<Color,Material> paint)
        {
            Material wash = paint(Color.white);
            Ground(-30,20).Finish(parent,wash,"草原",true);
            Ground(40,96).Finish(parent,wash,"峠",true);
            var stone = new Batch();
            var details = new Batch();
            Bridge(stone,details);
            Gates(stone,details);
            SummitArt(stone,details,parent,wash);
            Mill(stone,details,parent,wash);
            Springs(stone,details,parent,wash);
            Groves(stone,details);
            stone.Finish(parent,wash,"石と木",true);
            details.Finish(parent,wash,"葉と象嵌");
            Meadow(parent,wash);
            Canal(parent,wash);
            Banks(parent,wash);
            Tick(0);
        }

        static Batch Ground(int min, int max)
        {
            var m = new Batch();
            const int stride = 169;
            bool north = min==40;
            for (int j=min*2;j<=max*2;j++)
            for (int i=-84;i<=84;i++)
            {
                float x = i*.5f, z = j*.5f;
                float wash = .5f + .21f*Sin(.54f*x+.29f*z) + .18f*Cos(.97f*z-.31f*x)
                    + .12f*Sin(.67f*x+1.83f*z) + .09f*Cos(4.5f*x-2.33f*z);
                Color c = Color.Lerp(Ink(north?0x427780:0x539988),Ink(north?0x96c6ae:0xc6d879),wash);
                float path = Abs(x-Road(z)) + .27f*Sin(1.9f*z) + .17f*Sin(3.2f*x+z);
                float width = 1.7f + 1.3f*Ease(16,10,Abs(z-30)) + Ease(4,0,Abs(z-79));
                c = Color.Lerp(c, Color.Lerp(Ink(north?0x849baf:0xc39258),Ink(north?0xe7d4ab:0xf8d697),wash),
                    Ease(width+.7f,width-.42f,path));
                // Dapple in the grass, with a cooler wash under the three overhead arches.
                float arches=Min(Abs(z-9+.113f*x),Min(Abs(z-16+.113f*x),Abs(z+16+.113f*x)));
                float shade=Ease(1.87f,.04f,arches)*Ease(8.1f,5.9f,Abs(x));
                if(north)
                {
                    shade=.67f*Ease(8.5f,2f,Abs(x-6)+Abs(z-52))+
                          .66f*Ease(4f,.11f,Abs(z-53))*Ease(11,13,x);
                }
                float foliate=SmoothStep(0,1,InverseLerp(.29f,.76f,wash+.16f*Sin(x*.62f+z*.56f)));
                c=Color.Lerp(c,c*Ink(0x7e9bba),.54f*shade+.26f*(1-foliate)*Ease(3,9,path));
                int k = m.Add(new V(x,Land(x,z),z),c);
                if (j>min*2 && i>-84)
                {
                    m.Face(k-stride-1,k-1,k-stride);
                    m.Face(k,k-stride,k-1);
                }
            }
            return m;
        }

        public void Tick(float seconds)
        {
            TurnInstruments(seconds);
            Flow(seconds);
            wheel.localRotation = Quaternion.AngleAxis(-seconds*14,Z);
            streaks.localPosition = X*(1.4f*Sin(seconds*.54f))+Z*(.09f*Cos(seconds));
            eddies.localPosition = X*(.38f*Cos(seconds*1.43f));
            spray.localPosition = -Y*Repeat(seconds*5,1);
        }
    }
}
