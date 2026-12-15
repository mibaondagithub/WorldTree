using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed class Atlas : ITree
    {
        // Local coordinates. Comments give (x, y cos 10° + z sin 10°) before camera scaling.
        static readonly V[] Nodes = {
            new V(-4.65f,-3.35f,-1.4f), // 自然科学       -4.65 -3.542
            new V(6.5f,-2f,1.6f),       // 工学・技術      6.50 -1.692
            new V(6.9f,2f,-1.9f),       // 医学・保健学    6.90  1.640
            new V(-6f,3.3f,2f),         // 農学・獣医学   -6.00  3.597
            new V(-2.2f,6f,1f),         // 社会科学       -2.20  6.082
            new V(2.65f,5.5f,-1.4f),    // 人文学・芸術    2.65  5.173
            new V(-7.12f,0f,-2f),       // math          -7.12 -0.347
            new V(-2.56f,.4f,-3.4f)     // physics       -2.56 -0.196
        };

        const int Gold = 0xffbf54, Pearl = 0xfff5cf, Bark = 0x67465c, Ink = 0x433959;
        static readonly int[] Petals = {
            0x6fdaca, 0xffac77, 0xf991ac, 0xbede78, 0x8fcaff, 0xc49af2, 0x59c7a6, 0x699edf
        };
        static readonly V U = V.up, X = V.right, Z = V.forward;
        const float Tau = 2 * PI;

        Transform root, selection, motes, satellites, wheel, spark;
        GameObject shortcut, meadowLamp, millLamp;
        static V Polar(float a) => X * Cos(a) + Z * Sin(a);
        static V Face(float a) => X * Cos(a) + U * Sin(a);
        static Color Tint(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        static V Arc(V a, V b, V c, V d, float t)
        {
            float s = 1 - t;
            return s*s*s*a + 3*s*s*t*b + 3*s*t*t*c + t*t*t*d;
        }

        public V Anchor(int index) => root.TransformPoint(Nodes[index]);

        public void Build(Transform parent, Func<Color, Material> paint)
        {
            root = parent;
            var m = new Batch(parent, paint(Color.white));
            Grow(m);
            for (int i = 0; i < Nodes.Length; ++i) Island(m, i);
            Bridge(m);
            m.Flush("Orchard");

            for (int i = 0; i < 12; i++)
            {
                V r = Face(i * Tau / 12);
                m.Line(.48f*r, .60f*r, .064f, .06f, 0xb35c38);
                if (i % 2 == 0) m.Line(V.zero, r*.51f, .048f, .034f, 0xe0874b);
            }
            m.Ring(V.zero, X, U, .48f, .068f, 0xd97946);
            m.Ring(-Z*.05f, X, U, .44f, .022f, Gold);
            m.Gem(-Z*.065f, .115f, Gold);
            wheel = m.Flush("Copper wheel");
            wheel.localPosition = Nodes[7] + U*.56f - Z*.28f;

            m.Tube(Warp, .083f, .083f, Gold, 32);
            m.Tube(t => Warp(t) - .066f*Z, .032f, .032f, Pearl, 32);
            for (int i = 1; i < 8; ++i) Star(m, Warp(i/8f), i == 4 ? .23f : .125f);
            shortcut = m.Flush("Light path").gameObject;
            Star(m, V.zero, .26f);
            spark = m.Flush("Guide star");
            for (int i = 6; i <= 7; ++i)
            {
                V p = Nodes[i] - .86f*Z;
                m.Ring(p, X, U, .18f, .025f, Gold);
                Star(m, p, .18f);
                var lamp = m.Flush("Visit seal").gameObject;
                if (i == 6) meadowLamp = lamp;
                else millLamp = lamp;
            }
            m.Ring(V.zero, X, Z, 1.37f, .054f, Gold);
            m.Ring(-.12f*U, X, Z, 1.26f, .027f, Pearl);
            for (int i = 0; i < 8; ++i) Star(m, 1.37f*Polar(i*Tau/8), .18f);
            selection = m.Flush("Selected island");

            for (int i = 0; i < 10; ++i)
            {
                V p = Polar(i*2.4f)*(5.4f + .8f*(i%4)) + U*(-5.1f + i*1.23f);
                m.Ring(p, X, U + .4f*Z, .31f, .018f, Gold);
                Star(m, p, .32f);
            }
            satellites = m.Flush("Lanterns");
            for (int i = 0; i < 140; ++i)
            {
                V p = Polar(i*2.4f)*(1.6f + 5.8f*Repeat(i*.618f,1)) + U*(12.6f*Repeat(i*.337f,1)-6);
                m.Oval(p, new V(.036f,.074f,.036f), i%3 == 0 ? Gold : Pearl, 4, 2);
            }
            motes = m.Flush("Pollen");
            Show(-1, false, false, false, 0);
        }

        public void Show(int selected, bool mathVisited, bool physicsVisited, bool warped, float seconds)
        {
            bool valid = selected >= 0 && selected < Nodes.Length;
            selection.gameObject.SetActive(valid);
            if (valid)
            {
                selection.localPosition = Nodes[selected] + U*(.08f + .09f*Sin(3*seconds));
                selection.localRotation = Quaternion.Euler(0, seconds*32, 0);
            }
            meadowLamp.SetActive(mathVisited);
            millLamp.SetActive(physicsVisited);
            shortcut.SetActive(warped);
            spark.gameObject.SetActive(warped);
            if (warped) spark.localPosition = Warp(Repeat(seconds*.48f,1));
            wheel.localRotation = Quaternion.Euler(0,0,-seconds*25);
            satellites.localRotation = Quaternion.Euler(0,seconds*3,0);
            motes.localRotation = Quaternion.Euler(0,-seconds*6,0);
            motes.localPosition = U*(.47f*Sin(seconds*1.4f));
        }

        static V Warp(float t)
        {
            V a = Nodes[6] + .52f*X + .35f*U - .55f*Z;
            V b = Nodes[7] - .52f*X + .35f*U - .55f*Z;
            return V.Lerp(a,b,t) + (1.37f*U - .43f*Z)*Sin(PI*t);
        }

        static void Bridge(Batch m)
        {
            V a = Nodes[6] + .83f*X - .25f*Z, b = Nodes[7] - .83f*X - .25f*Z;
            Func<float,V> deck = t => V.Lerp(a,b,t) - .31f*U*Sin(PI*t);
            foreach (float side in new[]{-.21f,.21f})
            {
                m.Tube(t => deck(t) + side*Z, .058f,.058f,Ink,16);
                m.Tube(t => deck(t) + side*Z + U*.23f, .026f,.026f,0x815441,16);
                for (int j = 0; j <= 4; j++)
                {
                    V p = deck(j*.25f) + side*Z;
                    m.Line(p,p + .28f*U,.04f,.03f,Bark);
                }
            }
            for (int j = 0; j <= 16; j++)
            {
                V p = deck(j/16f);
                m.Line(p-.26f*Z,p+.26f*Z,.085f,.085f,0xf0d2a3);
            }
        }

        static V Spine(float t) => new V(.49f*Sin(8*t), -6.6f+12*t, .42f*Sin(6*t));
        static float Width(float t) => .12f + .93f*Pow(1-t,1.45f) + .62f*Exp(-18*t);

        static void Grow(Batch m)
        {
            m.Tube(Spine, 0,0,Bark,42,20,Width);
            for (int i = 0; i < 12; i++)
            {
                float a = Tau*i/12;
                Func<float,V> rib = t => Spine(t) + Polar(a+4*t+.32f*Sin(t*11))*Width(t)*.94f;
                m.Tube(rib,0,0,i%2 == 0 ? 0x905d57 : 0x794959,36,7,t => Width(t)*.22f);
                if (i%2 == 0)
                    m.Tube(t => rib(t) + (rib(t)-Spine(t))*.22f,.061f,.014f,Gold,42);

                V outward = Polar(a), curl = Polar(a+.87f);
                V tip = (3.3f+i%4*.67f)*curl - U*(7.97f-.34f*(i%3));
                Func<float,V> rootPath = t => Arc(Spine(.14f),outward*1.8f-6.45f*U,
                    outward*3.2f-7.64f*U,tip,t);
                m.Tube(rootPath,.64f,.025f,i%2 == 0 ? Bark : 0x845356,18,9);
                m.Tube(t => rootPath(t)+U*.59f*(1-t),.058f,.013f,Gold,18);
                V fork = rootPath(.55f);
                m.Tube(t => Arc(fork,fork+.8f*curl,tip-1.6f*curl,tip-curl+outward,t),
                    .21f,.012f,Bark,10);
                m.Gem(tip,.075f,Pearl);
            }

            float[] starts = { .20f,.24f,.43f,.51f,.68f,.73f };
            for (int i = 0; i < 8; ++i)
            {
                V origin = i < 6 ? Spine(starts[i]) : Nodes[0] + .16f*U;
                V target = Nodes[i] - U*.52f;
                V side = X*Sign(target.x-origin.x);
                V elbow = origin + side*(i < 6 ? 1.95f : .91f) + .42f*U;
                V wrist = target - side*.74f - U*(i == 0 ? 1.25f : 2.24f);
                // Leave sky behind the unlock arc and keep the two eastern limbs apart.
                if (i == 3) { elbow += U*2.42f; wrist += U*1.6f; }
                if (i == 2) { elbow += U*1.23f; wrist += U*.76f; }
                Func<float,V> path = t => Arc(origin,elbow,wrist,target,t);
                float r = i < 6 ? .5f - starts[i]*.29f : .18f;
                m.Tube(path,r,.092f,Bark,22,10);
                m.Tube(t => path(t) - (Z*.91f-U*.34f)*Lerp(r,.092f,t),.049f,.022f,Gold,22);
                for (int j = 0; j < 3; j++)
                {
                    if (i == 0 && j == 2) continue;
                    V fork = path(.36f+.17f*j);
                    V reach = side*(j == 1 ? -.55f : .76f) + Z*(j == 1 ? -1.2f : 1.04f);
                    V bud = fork + reach + U*(i >= 6 ? .64f : 1.28f+.22f*j);
                    if (i == 3) bud -= .6f*U;
                    Twig(m,fork,bud,reach,Petals[i],i >= 6 ? .29f : i == 0 ? .44f : .63f);
                }
            }
            Twig(m,Spine(.88f),new V(.22f,7.23f,.32f), X, 0xffb6be,1.08f);
        }

        static void Twig(Batch m, V fork, V bud, V reach, int color, float size)
        {
            Func<float,V> twig = t => Arc(fork, fork+.32f*U, bud-.66f*U+.32f*reach, bud,t);
            m.Tube(twig,.16f*size,.022f,Bark,9);
            for (int k = -1; k <= 1; k++)
            {
                V p = bud + size*(X*k*.74f - U*Abs(k)*.31f + Z*k*.4f);
                if (k != 0)
                {
                    V joint = twig(.47f);
                    m.Tube(t => Arc(joint,joint+k*X*.44f*size,p-.36f*U,p,t),.072f*size,.013f,Bark,6,5);
                }
                Blossom(m,p,color,size*(k == 0 ? 1 : .62f));
            }
        }

        // Overlapping petal whorls with contrasting undersides and pollen tips.
        static void Blossom(Batch m, V p, int color, float s)
        {
            m.Oval(p, new V(.75f,.39f,.64f)*s, color, 8,4);
            for (int j = 0; j < 7; j++)
            {
                V dir = Polar(j*Tau/7 + p.y);
                V q = p + (dir*.63f + U*(.09f+.16f*Sin(4*j)))*s;
                m.Oval(q,new V(.46f,.29f,.43f)*s,color,6,3);
                m.Gem(q + (U*.28f+dir*.18f)*s,.084f*s,Pearl);
            }
            m.Oval(p+U*.29f*s,new V(.56f,.3f,.5f)*s,color,7,3);
        }

        static void Star(Batch m, V p, float size)
        {
            m.Gem(p,size*.54f,Gold);
            m.Oval(p,new V(.24f,1,.24f)*size,Pearl,5,2);
            m.Oval(p,new V(.86f,.19f,.21f)*size,Pearl,5,2);
        }

        static void Island(Batch m, int i)
        {
            V p = Nodes[i];
            int color = Petals[i];
            m.Line(p-U*1.16f,p-U*.18f,.045f,1.02f,Ink,9);
            m.Line(p-U*.21f,p-U*.1f,1.04f,1.09f,Gold,12);
            m.Oval(p-.1f*U,new V(1.14f,.22f,.93f),color,12,4);
            for (int j = 0; j < 7; j++)
            {
                V rim = p + .7f*Polar(j*Tau/7);
                m.Line(rim-U*(.5f+.32f*Abs(Sin(j*4))),rim-.18f*U,.017f,.28f,0x78618a,5);
            }
            m.Gem(p-U*1.18f,.09f,Gold);
            if (i < 6)
            {
                V outer = X*Sign(p.x);
                Twig(m,p+.54f*outer,p+.89f*outer+1.03f*U+.26f*Z,outer,color,.66f);
                Blossom(m,p-.66f*outer+.26f*Z+.29f*U,color,.4f);
            }
            else
            {
                Blossom(m,p+X*(i == 6 ? -.82f : .82f)+.29f*U+.21f*Z,color,.36f);
            }

            switch (i)
            {
                case 0: // Armillary sphere on the shared stem
                    m.Ring(p+.69f*U,X,U,.48f,.047f,Gold);
                    m.Ring(p+.69f*U,X+.48f*U,Z,.5f,.032f,Pearl);
                    Star(m,p+.69f*U,.32f);
                    break;
                case 1: // Tapered lattice spire
                    for (int k = 0; k < 4; k++)
                        m.Line(p+.48f*Polar(k*PI/2),p+U*1.48f,.108f,.034f,0xc47144);
                    m.Ring(p+.58f*U,X,Z,.32f,.061f,Gold);
                    Star(m,p+1.47f*U,.2f);
                    break;
                case 2: // Double helix
                    for (int k = 0; k < 2; k++)
                        m.Tube(t => p+U*t*1.43f+.34f*Polar(t*Tau+PI*k),.068f,.045f,k==0 ? Pearl : Gold,20);
                    for (int k = 1; k < 8; k++)
                    {
                        V d = .34f*Polar(k*Tau/8), c = p+U*k*.179f;
                        m.Line(c-d,c+d,.027f,.027f,0xde5879);
                    }
                    break;
                case 3: // Wheat
                    for (int k = -1; k <= 1; k++)
                    {
                        V stalk = U*(1.46f-.37f*Abs(k)) + X*k*.41f;
                        m.Line(p,p+stalk,.044f,.018f,0x4e8656);
                        for (int j = 0; j < 5; j++)
                            m.Oval(p+stalk*(.54f+j*.105f)+X*(j%2==0 ? .09f : -.09f),
                                new V(.1f,.16f,.097f),Gold,5,3);
                    }
                    break;
                case 4: // Colonnade
                case 6: // Paired monoliths and stone lintel
                    for (int k = -1; k <= 1; k++)
                    {
                        if (k == 0 && i == 6) continue;
                        V foot = p + .41f*k*X;
                        m.Line(foot,foot+U,.14f,.11f,Pearl, i==6 ? 4 : 8);
                        m.Line(foot+.84f*U,foot+.96f*U,.16f,.16f,Gold);
                    }
                    m.Line(p+U-.69f*X,p+U+.69f*X,.14f,.14f,Pearl,4);
                    if (i == 4) m.Line(p+1.1f*U,p+1.46f*U,.75f,.03f,0x5380af,4);
                    else m.Gem(p+.96f*U-.16f*Z,.11f,0x47af97);
                    break;
                case 5: // Three swept eaves
                    m.Line(p,p+1.55f*U,.26f,.06f,Pearl);
                    for (int k = 0; k < 3; k++)
                    {
                        V tier = p+(.44f+k*.38f)*U;
                        m.Line(tier,tier+.33f*U,.69f-k*.13f,.12f,0x914878,6);
                        for (int j = 0; j < 6; j++)
                            m.Gem(tier+Polar(j*Tau/6)*(.69f-k*.13f),.06f,Gold);
                    }
                    m.Gem(p+U*1.57f,.11f,Gold);
                    break;
                case 7:
                    m.Line(p-.34f*X,p+.56f*U,.097f,.06f,Ink);
                    m.Line(p+.34f*X,p+.56f*U,.097f,.06f,Ink);
                    for (int k = 0; k < 3; k++)
                    {
                        V lip = p+.71f*X+Z*(k-1)*.16f;
                        m.Tube(t => Arc(lip,lip+.63f*X,lip+.53f*X-U,lip+.59f*X-1.52f*U,t),
                            .098f,.022f,k==1 ? Pearl : 0x7bd9f2,10);
                    }
                    break;
            }
        }

        // A single shared paint, split only at the vertex budget or a moving part.
        sealed class Batch
        {
            readonly List<V> vertices = new List<V>();
            readonly List<Color32> colors = new List<Color32>();
            readonly List<int> triangles = new List<int>();
            readonly Transform parent;
            readonly Material material;
            public Batch(Transform parent, Material material)
            {
                this.parent = parent;
                this.material = material;
            }

            public Transform Flush(string name)
            {
                var go = new GameObject(name);
                go.layer = parent.gameObject.layer;
                go.transform.SetParent(parent,false);
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetColors(colors);
                mesh.SetTriangles(triangles,0);
                mesh.RecalculateNormals();
                mesh.UploadMeshData(true);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                vertices.Clear();
                triangles.Clear();
                colors.Clear();
                return go.transform;
            }

            void Reserve(int count)
            {
                if (vertices.Count+count > 64000) Flush("Orchard");
            }

            void Strip(int first, int n)
            {
                for (int i = 0; i < n; i++)
                {
                    int a = first+i, b = first+(i+1)%n;
                    Triangle(a,b,a+n);
                    Triangle(b,b+n,a+n);
                }
            }

            void Triangle(int a,int b,int c)
            {
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }

            public void Gem(V p,float r,int color) => Oval(p,V.one*r,color,5,2);

            public void Oval(V p,V scale,int color,int sides,int steps)
            {
                Reserve((steps-1)*sides+2);
                int bottom = vertices.Count;
                vertices.Add(p-U*scale.y);
                colors.Add(Color.Lerp(Tint(color),Tint(Ink),.42f));
                for (int j = 1; j < steps; j++)
                {
                    float b = PI*j/steps;
                    Color wash = Color.Lerp(Tint(color),Tint(Pearl),.54f*j/steps);
                    for (int k = 0; k < sides; k++)
                    {
                        V dir = Polar(-k*Tau/sides)*Sin(b)-U*Cos(b);
                        vertices.Add(p+V.Scale(scale,dir));
                        colors.Add(wash);
                    }
                    if (j > 1) Strip(vertices.Count-2*sides,sides);
                }
                int top = vertices.Count;
                vertices.Add(p+U*scale.y);
                colors.Add(Color.Lerp(Tint(color),Tint(Pearl),.84f));
                for (int j = 0; j < sides; j++)
                {
                    int next = (j+1)%sides;
                    Triangle(bottom,bottom+1+next,bottom+1+j);
                    Triangle(top,top-sides+j,top-sides+next);
                }
            }

            public void Ring(V p,V a,V b,float r,float width,int color)
                => Tube(t => p+r*(a*Cos(t*Tau)+b*Sin(t*Tau)),width,width,color,36);

            public void Line(V a,V b,float r,float end,int color,int sides = 6)
                => Tube(t => V.Lerp(a,b,t),r,end,color,1,sides);

            public void Tube(Func<float,V> path,float r,float end,int color,int steps,
                int sides = 6,Func<float,float> radius = null)
            {
                Reserve((steps+1)*sides);
                int first = vertices.Count;
                V axis = V.zero;
                for (int j = 0; j <= steps; j++)
                {
                    float t = (float)j/steps;
                    V p = path(t);
                    V tangent = (path(Min(1,t+.001f))-path(Max(0,t-.001f))).normalized;
                    if (j == 0) axis = Abs(tangent.x) < .88f ? X : Z;
                    V other = V.Cross(tangent,axis).normalized;
                    axis = V.Cross(other,tangent).normalized;
                    float width = radius == null ? Lerp(r,end,t) : radius(t);
                    for (int k = 0; k < sides; k++)
                    {
                        float a = Tau*k/sides;
                        V normal = axis*Cos(a)+other*Sin(a);
                        vertices.Add(p+width*normal);
                        colors.Add(Color.Lerp(Tint(color),Tint(Pearl),.18f*Max(0,normal.y)));
                    }
                    if (j > 0) Strip(vertices.Count-2*sides,sides);
                }
                int last = vertices.Count-sides;
                for (int j = 1; j < sides-1; j++)
                {
                    Triangle(first,first+j+1,first+j);
                    Triangle(last,last+j,last+j+1);
                }
            }
        }
    }
}
