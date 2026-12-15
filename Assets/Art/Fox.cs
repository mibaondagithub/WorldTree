using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace WorldTree
{
    // Original sculpture, palette and motion by the project's Codex art worker.
    // Created for modification and distribution with the game and its demos.
    // All contours are authored here in millimetres. No external assets or credits.
    public sealed class Fox : IFamiliar
    {
        const int Saffron = 0xff9739, Apricot = 0xffbb58, Rust = 0xd55323,
            Chestnut = 0x87352b, Ink = 0x302233, Ivory = 0xfff4d5, Silk = 0xffdb9d,
            Red = 0xde3021, Plum = 0x851632, Gold = 0xffca52, Light = 0xfffbdc,
            Jade = 0x238f86, Mint = 0x98ffe2, Indigo = 0x34487c, Sky = 0x79dfff;

        Transform spine, face, brush, ribbon, crown, fins, garland;
        readonly Transform[] fans=new Transform[2];
        float trailing,lastPose;
        readonly Transform[] legs = new Transform[4], ears = new Transform[2], eyes = new Transform[2];
        Material pigment;

        static Vector3 Mm(float x, float y, float z) => new Vector3(x,y,z) * .001f;

        struct Ring
        {
            public Vector3 center;
            public float width, depth, tilt;
            public Color32 color;
        }

        static Ring R(float x, float y, float z, float width, float depth, int rgb, float tilt = 0)
            => new Ring {
                center = Mm(x,y,z), width = width, depth = depth, tilt = tilt * Deg2Rad,
                color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255)
            };

        // One vertex-painted mesh per moving part. Looking down +Y the rings
        // go X to Z. Tilt rotates their normal towards -Z for the brush.
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color32> colors = new List<Color32>();
        readonly List<int> indices = new List<int>();

        void Loft(int n, params Ring[] rings)
        {
            int start = vertices.Count;
            foreach (Ring r in rings)
            {
                int row = vertices.Count;
                for (int j = 0; j < n; j++)
                {
                    float a = 2 * PI * j / n;
                    float d = r.depth * Sin(a);
                    vertices.Add(r.center + Mm(r.width * Cos(a), d * Sin(r.tilt), d * Cos(r.tilt)));
                    colors.Add(r.color);
                    if (row == start) continue;
                    int p = row + j, q = row + (j+1) % n;
                    Triangle(p-n,p,q);
                    Triangle(p-n,q,q-n);
                }
            }
            int end = vertices.Count - n;
            for (int j = 1; j < n-1; j++)
            {
                Triangle(start,start+j,start+j+1);
                Triangle(end,end+j+1,end+j);
            }
        }

        void Triangle(int a, int b, int c)
        {
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
        }

        Transform Part(Transform parent, string label, Vector3 pivot)
        {
            var go = new GameObject(label);
            go.transform.SetParent(parent,false);
            go.transform.localPosition = pivot;
            var mesh = new Mesh { name = label };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = pigment;
            vertices.Clear();
            colors.Clear();
            indices.Clear();
            return go.transform;
        }

        public void Build(Transform parent, Func<Color,Material> paint)
        {
            pigment = paint(Color.white);
            // Tucked belly, high withers and a pale pointed bib.
            Loft(24, R(0,237,142,32,64,Silk), R(0,278,48,104,228,Ivory),
                R(0,325,4,144,313,Silk), R(0,380,-8,162,360,Rust),
                R(0,454,-12,168,367,Saffron), R(0,519,0,146,339,Saffron),
                R(0,561,57,100,257,Apricot), R(0,581,158,38,124,Saffron));
            Loft(18, R(0,262,313,4,5,Silk), R(0,345,301,92,81,Ivory),
                R(0,425,270,141,142,Ivory), R(0,510,251,153,151,Silk),
                R(0,636,278,140,126,Saffron));
            // Ruff flares under the mask, filling the nape above the knot.
            Loft(20, R(0,531,259,151,151,Rust), R(0,575,261,176,173,Silk),
                R(0,619,272,188,182,Ivory), R(0,663,295,166,161,Ivory));
            // Wrapped silk and a split brass bell.
            Loft(24, R(0,466,248,151,157,Plum), R(0,486,248,175,173,Red),
                R(0,498,248,180,179,Gold), R(0,504,248,180,179,Red),
                R(0,554,251,177,175,Red), R(0,567,252,162,161,Plum));
            Loft(14, R(0,407,427,12,10,Chestnut), R(0,418,427,30,29,Gold),
                R(0,437,427,38,37,Gold), R(0,440,427,39,38,Ink),
                R(0,444,427,39,38,Gold), R(0,463,427,28,27,Light),
                R(0,482,427,9,9,Gold));
            spine = Part(parent,"Kogane",Vector3.zero);

            // Two silk streamers flowing away from the left shoulder.
            Loft(10, R(-114,0,0,23,20,Plum,91), R(-164,5,-82,51,20,Red,91),
                R(-211,22,-180,54,16,Red,91), R(-246,2,-249,42,12,Plum,91),
                R(-253,-2,-258,39,12,Gold,91), R(-304,-24,-318,2,2,Gold,91));
            Loft(10, R(-114,0,0,22,21,Plum,91), R(-129,7,-99,36,14,Red,91),
                R(-149,15,-169,32,13,Red,91), R(-92,4,-222,2,2,Gold,91));
            ribbon = Part(spine,"Knot",Mm(0,532,132));
            SculptFace();
            SculptBrush();
            SculptFan(-1);SculptFan(1);
            for (int i = 0; i < 4; i++) SculptLeg(i);
            SculptMarks();
            StarRing();
            Pose(0,0,Mood.Idle,Marks.None,1);
        }

        void SculptFace()
        {
            Loft(32, R(0,-164,35,50,67,Silk), R(0,-138,19,137,141,Ivory),
                R(0,-96,8,207,174,Ivory), R(0,-63,4,239,185,Ivory),
                R(0,-40,0,245,191,Apricot), R(0,12,0,235,193,Saffron),
                R(0,78,-5,207,170,Saffron), R(0,132,-14,152,120,Apricot),
                R(0,154,-18,86,77,Saffron), R(0,162,-20,26,28,Rust));
            // Tapered muzzle, curved lip, ink nose and forehead lozenge.
            Loft(20, R(0,-135,151,32,30,Silk), R(0,-111,176,88,88,Ivory),
                R(0,-91,178,104,102,Ivory), R(0,-66,155,96,119,Ivory),
                R(0,-43,147,68,102,Apricot), R(0,-19,145,34,51,Saffron));
            Loft(12, R(0,-91,277,4,4,Ink), R(0,-72,277,36,23,Ink),
                R(0,-61,273,39,24,Ink), R(0,-55,268,22,18,Chestnut));
            Loft(6, R(0,31,190,1,1,Red), R(0,70,173,23,9,Red),
                R(0,113,137,2,3,Red));
            Loft(6, R(0,52,189,1,1,Gold), R(0,70,182,9,5,Gold),
                R(0,89,167,1,1,Light));
            for (int s = -1; s <= 1; s += 2)
            {
                Loft(8, R(19*s,-109,267,9,4,Ink), R(12*s,-105,273,14,4,Ink),
                    R(0,-87,281,3,2,Ink));
                Loft(8, R(22*s,-109,268,5,3,Ink), R(33*s,-104,269,9,3,Ink),
                    R(49*s,-96,267,1,1,Ink));
                // Wind-cut cheek feathers and two brush strokes.
                Loft(12, R(142*s,-118,32,24,46,Silk), R(187*s,-85,22,62,102,Ivory),
                    R(224*s,-49,4,47,99,Ivory), R(283*s,-12,-49,2,3,Silk));
                Loft(10, R(178*s,-103,16,26,56,Silk), R(234*s,-87,-17,23,58,Ivory),
                    R(277*s,-69,-68,2,3,Ivory));
                Loft(8, R(128*s,-80,166,2,3,Red), R(164*s,-65,143,18,15,Red),
                    R(214*s,-33,96,2,3,Red));
                Loft(8, R(153*s,-94,137,2,3,Rust), R(181*s,-81,118,11,12,Red),
                    R(207*s,-68,96,2,3,Red));
                Loft(8, R(66*s,43,184,3,3,Ivory), R(91*s,61,163,24,14,Ivory),
                    R(134*s,74,133,2,2,Silk));
            }
            face = Part(spine,"Mask",Mm(0,740,340));
            for (int i = 0; i < 2; i++)
            {
                int s = 2*i-1;
                Loft(16, R(-8*s,-42,0,7,6,Ink), R(0,-32,0,32,16,Ink),
                    R(0,2,0,41,20,Ink), R(7*s,29,0,34,14,Ink),
                    R(23*s,39,-3,8,5,Ink));
                Loft(12, R(0,-36,11,8,5,Gold), R(0,-24,14,24,8,Gold),
                    R(0,3,16,26,9,Chestnut), R(0,22,12,12,6,Ink));
                Loft(10, R(0,-23,23,3,2,Ink), R(0,3,23,11,5,Ink), R(0,24,16,6,3,Ink));
                Loft(10, R(-13,4,23,4,4,Light), R(-13,14,23,10,6,Light),
                    R(-13,23,21,4,4,Light));
                Loft(8, R(29*s,8,4,7,6,Ink), R(41*s,23,0,13,6,Ink),
                    R(65*s,45,-10,1,1,Ink));
                eyes[i] = Part(face,"Amber",Mm(108*s,-6,171));
                eyes[i].localRotation = Quaternion.Euler(0,24*s,0);

                Loft(16, R(0,-49,0,90,61,Rust), R(0,30,0,106,66,Saffron),
                    R(17*s,105,-4,94,59,Apricot), R(49*s,207,-21,61,41,Rust),
                    R(55*s,225,-25,53,37,Ink), R(81*s,296,-35,24,19,Ink),
                    R(92*s,330,-27,2,2,Ink));
                Loft(12, R(2*s,34,51,59,25,Ivory), R(14*s,92,50,73,24,Ivory),
                    R(49*s,185,24,45,18,Silk), R(79*s,279,-11,2,4,Silk));
                Loft(10, R(14*s,63,72,22,9,Plum), R(21*s,108,69,48,11,Plum),
                    R(49*s,173,44,27,8,Red), R(73*s,243,9,1,2,Rust));
                Loft(8, R(6*s,40,67,40,20,Ivory), R(12*s,84,79,32,12,Ivory),
                    R(-1*s,133,80,1,1,Silk));
                // Gold seed on the back of each ear catches the chase camera.
                Loft(6, R(29*s,124,-65,1,3,Gold), R(47*s,165,-66,22,8,Gold),
                    R(59*s,205,-63,1,3,Light));
                ears[i] = Part(face,"Listen",Mm(144*s,80,-44));
            }
        }

        void SculptLeg(int i)
        {
            bool fore = i < 2;
            int hock = fore ? -18 : -61;
            Loft(14, R(0,-405,26,43,64,Ink), R(0,-391,28,56,78,Ink),
                R(0,-364,20,54,71,Ink), R(0,-337,0,39,45,Ink),
                R(0,-270,hock,35,38,Ink), R(0,-230,hock,40,44,Chestnut),
                R(0,-194,hock/2,44,53,Rust), R(0,-123,fore ? -12 : 20,63,80,Saffron),
                R(0,-49,0,fore ? 71 : 84,fore ? 93 : 119,Saffron),
                R(0,33,0,62,74,Saffron), R(0,82,0,17,22,Apricot));
            legs[i] = Part(spine,fore ? "Forepaw" : "Hindpaw",
                Mm(i%2 == 0 ? -96 : 96,405,fore ? 227 : -227));
        }

        void SculptBrush()
        {
            // An offset S curve leaves the nape and one hind paw in view.
            Loft(24, R(0,0,0,64,62,Chestnut,104), R(32,-39,-140,96,91,Rust,96),
                R(98,-48,-261,142,137,Saffron,81), R(161,-5,-377,171,167,Saffron,63),
                R(195,62,-470,179,177,Apricot,52), R(203,128,-532,166,164,Rust,45),
                R(201,144,-546,162,161,Silk,45), R(179,229,-618,132,129,Ivory,43),
                R(93,313,-701,79,82,Ivory,46), R(54,384,-759,37,38,Silk,31),
                R(69,451,-769,2,2,Ivory,6));
            Loft(12, R(231,28,-438,60,86,Apricot,55), R(315,114,-508,67,78,Saffron,37),
                R(355,186,-532,36,52,Silk,13), R(338,283,-527,2,2,Ivory,0));
            Loft(12, R(111,48,-505,68,89,Rust,52), R(61,142,-609,73,76,Silk,43),
                R(-17,212,-665,34,41,Ivory,39), R(-73,296,-671,2,2,Ivory,4));
            // A vermilion petal nested in the white end of the plume.
            Loft(10, R(228,48,-676,4,3,Red), R(197,110,-723,32,15,Red),
                R(156,172,-754,21,13,Red), R(111,248,-780,2,3,Gold));
            brush = Part(spine,"Foxfire",Mm(0,432,-301.55f));
        }

        // New brushes grow from the same sacrum and fan out, with staggered bends.
        // Their tips frame the old crest and the blue fins, even from behind.
        void SculptFan(int side)
        {
            Loft(20,R(0,0,0,42,44,Plum,94),R(63*side,-28,-125,69,78,Rust,91),
                R(164*side,-33,-219,103,106,Saffron,79),R(265*side,-7,-300,125,128,Apricot,66),
                R(341*side,49,-351,135,133,Saffron,51),R(398*side,120,-384,129,126,Rust,43),
                R(412*side,144,-391,124,121,Silk,35),R(431*side,192,-400,116,114,Ivory,28),
                R(444*side,273,-420,92,99,Ivory,24),R(483*side,352,-457,55,63,Silk,19),
                R(535*side,404,-479,21,24,Ivory,14),R(561*side,472,-497,1,2,Light));
            Loft(11,R(397*side,106,-373,57,73,Saffron,44),
                R(499*side,173,-391,62,64,Silk,26),R(554*side,237,-406,44,48,Ivory,12),
                R(579*side,341,-423,1,1,Light));
            Loft(12,R(340*side,128,-415,62,74,Rust,47),R(345*side,227,-456,56,63,Ivory,32),
                R(311*side,334,-477,9,17,Ivory,8),R(310*side,358,-473,1,2,Light));
            // Split vermilion and gold leaf on the outer face of each brush.
            for(int j=0;j<2;j++)
            {
                float dx=j==0?0:46;
                Loft(9,R((360+dx)*side,114,-503+dx*.45f,2,4,Red),
                     R((406+dx)*side,191,-512+dx*.28f,24,18,j==0?Red:Gold),
                     R((432+dx)*side,237,-518+dx*.26f,17,14,j==0?Red:Gold),
                     R((443+dx)*side,285,-514+dx*.17f,2,2,Gold));
            }
            fans[side==1?1:0]=Part(spine,side==1?"朝の火":"夕の火",Mm(side*28,430,-290));
        }

        internal bool Crowned=>garland && garland.gameObject.activeSelf;
        // An openwork astrolabe follows the head without blocking the eye-line.
        void StarRing()
        {
            var m=new Carving();
            m.Ring(Vector3.zero,.295f,.024f,0xbc601f,true);
            m.Ring(Vector3.zero,.318f,.011f,0xffdd7b,true);
            m.Ring(Vector3.zero,.276f,.010f,Light,true);
            for(int i=0;i<8;i++)
            {
                float a=i*PI*.25f;
                Vector3 stem=new Vector3(Cos(a),0,Sin(a));
                Vector3 side=new Vector3(-stem.z,0,stem.x);
                float height=i%2==0?.453f:.385f;
                m.Ring(Vector3.zero,.387f,.0062f,Light,true,.0625f,i*.125f+.03125f);
                for(int k=-1;k<=1;k+=2)
                {
                    var joint=stem*.353f+side*(k*.057f);
                    m.Rod(stem*.267f,joint,.014f,Gold);
                    m.Rod(joint,stem*height,.013f,Light,.006f);
                }
                m.Oval(stem*.342f,new Vector3(.03f,.041f,.03f),i%2==0?Mint:Sky,8,6);
                m.Oval(stem*height,new Vector3(.017f,.037f,.017f),Light,8,6);
            }
            garland=m.Finish(spine,pigment,"星環");
        }
#if UNITY_EDITOR || UNITY_STANDALONE_OSX
        internal bool StarVisible(Camera camera)
        {
            Renderer ornament=garland.GetComponent<Renderer>();
            var center=camera.WorldToViewportPoint(ornament.bounds.center);
            Debug.Log($"WT crown in view {center:F3} world={ornament.bounds.center:F3} extent={ornament.bounds.size:F3} rendered={ornament.isVisible}");
            return ornament.isVisible&&center.z>0&&center.x>.04f&&center.x<.95f&&center.y>.1f&&center.y<.94f;
        }
#endif
        internal int TailCount=>1+(fans[0].gameObject.activeSelf?1:0)+(fans[1].gameObject.activeSelf?1:0);

        void FanPose(float t,float gait,float beat,float leap,float win,float bow,float molt,int stage)
        {
            float yaw=spine.parent.eulerAngles.y, dt=Clamp(t-lastPose,0,.08f);
            if(lastPose<=0||t-lastPose>.32f||t<lastPose)trailing=yaw;
            lastPose=t;
            trailing=LerpAngle(trailing,yaw,1-Exp(-dt*5.3f));
            float drag=Clamp(DeltaAngle(yaw,trailing),-32,32);
            float sway=Sin(t*2.62f)*13+Sin(t*1.27f-.4f)*4;
            float spread=stage>=2?.44f:1;
            brush.localRotation=Quaternion.Euler(4*Sin(3*t-.8f)+6*gait*Sin(beat-1)
                +15*win-22*bow+11*molt+(stage>=3?2:0),
                (stage>=3?13:-1)+spread*(sway+8*gait*Sin(beat*.5f-1)+19*win*Sin(10*t))
                +drag*.68f, 7*Sin(2.6f*t-1));
            for(int j=0;j<2;j++)
            {
                var tail=fans[j];
                bool show=stage>=2+j;
                if(tail.gameObject.activeSelf!=show)tail.gameObject.SetActive(show);
                if(!show)continue;
                float side=j*2-1, turn=Sin(2.6f*t-1.35f-j*.67f);
                float sweep=stage==2?4:14;
                tail.localRotation=Quaternion.Euler(-7+3.1f*turn+6*gait*Sin(beat-1.44f-.77f*j)
                    +14*win*leap-21*bow+7*molt, -side*(sweep+3.5f*turn+7*molt+8*win*leap)
                    +drag*.85f+6*Sin(1.85f*t-.84f*j),side*(5.2f*turn+6*bow));
            }
        }

        void SculptMarks()
        {
            // Math grows paired branching horns with stepped jade facets.
            for (int s = -1; s <= 1; s += 2)
            {
                Loft(6, R(44*s,106,12,33,32,Jade), R(46*s,174,8,32,30,Gold),
                    R(49*s,187,4,31,28,Jade), R(80*s,239,-22,25,23,Jade),
                    R(80*s,296,-52,18,17,Mint), R(55*s,365,-67,2,2,Light));
                Loft(6, R(75*s,222,-20,16,16,Jade), R(115*s,255,-60,17,17,Mint),
                    R(124*s,310,-99,2,2,Gold));
                Loft(8, R(81*s,244,-31,14,17,Gold),R(122*s,278,-39,19,14,Jade),
                    R(144*s,302,-47,12,13,Mint),R(157*s,348,-46,2,2,Light));
                Loft(8, R(113*s,237,-47,3,3,Gold),R(114*s,250,-49,11,11,Light),
                    R(114*s,261,-54,8,8,Gold),R(115*s,270,-58,1,1,Jade));
                Loft(7,R(129*s,191,-44,1,1,Gold),R(129*s,216,-43,9,6,Mint),
                    R(129*s,235,-44,1,1,Gold));
            }
            crown = Part(face,"Bisection",Vector3.zero);
            // Physics unfurls three swept, graduated vanes at each shoulder.
            for (int s = -1; s <= 1; s += 2)
            for (int j = 0; j < 3; j++)
            {
                int x = 462 - j*37, y = 356 - j*85, z = -367 - j*60;
                Loft(10, R(92*s,32,-j*37,39,56,Indigo,48),
                    R(213*s,y*.36f,z*.39f,71,79,Indigo,51),
                    R((x-111)*s,y*.66f,z*.71f,55,62,Sky,55),
                    R((x-91)*s,y*.71f,z*.76f,46,52,Gold,55),
                    R((x-78)*s,y*.75f,z*.8f,39,46,Sky,55),
                    R(x*s,y,z,2,2,Light,49));
            }
            fins = Part(spine,"Current",Mm(0,422,121));
        }

        public void Pose(float seconds, float speed01, Mood mood, Marks marks, int stage)
        {
            // Caller supplies the cumulative mask, so a new session can reset it.
            crown.gameObject.SetActive((marks & Marks.Math) != 0);
            fins.gameObject.SetActive((marks & Marks.Physics) != 0);
            float t = seconds;
            float gait = Clamp01(speed01);
            float beat = t * 13;
            float win = mood == Mood.Win ? 1 : 0;
            float bow = mood == Mood.Lose ? 1 : 0;
            float molt = mood == Mood.Molt ? 1 : 0;
            float leap = Max(0,Sin(9*t));
            float breath = Sin(3*t);
            float lift = .165f*win*leap + molt*(.13f+.04f*breath);
            float bob = .018f*gait*Sin(beat)*Sin(beat) + .005f*breath - .072f*bow;
            spine.localPosition = new Vector3(0,lift+bob,0);
            face.localRotation = Quaternion.Euler(2*breath + 29*bow - 19*win - 25*molt,
                6*Sin(1.7f*t), 4*Sin(2*t) + 10*win - 8*bow);
            float sweep = Sin(2.6f*t);
            FanPose(t,gait,beat,leap,win,bow,molt,stage);
            if(stage>=4)
            {
                if(!Crowned)garland.gameObject.SetActive(true);
                garland.localPosition=new Vector3(0,1.33f+.029f*Sin(t*1.7f)-.07f*bow,.27f);
                garland.localRotation=Quaternion.Euler(31+4*Sin(t),0,-6+4*Cos(t*.76f))*Quaternion.Euler(0,t*14,0);
            }
            else if(Crowned)garland.gameObject.SetActive(false);
            ribbon.localRotation = Quaternion.Euler(7*Sin(5*t)+12*gait,11*sweep,0);
            fins.localRotation = Quaternion.Euler(4*breath+12*molt*Sin(8*t),0,0);
            float blink = Clamp01((Sin(1.91f*t)-.991f)*110);
            for (int i = 0; i < 2; i++)
            {
                int s = 2*i-1;
                float flick = Max(0,Sin(3.6f*t+i)-.88f)*95;
                ears[i].localRotation = Quaternion.Euler(-4*gait*Cos(beat)-22*bow+flick,
                    s*(6+4*breath), -s*(3*sweep+46*bow-7*win+11*molt));
                eyes[i].localScale = new Vector3(1,1-.93f*Max(blink,bow),1);
            }
            for (int i = 0; i < 4; i++)
            {
                // Opposite diagonals advance together. Shorten the swing limb
                // and compensate the body's breathing on the planted pair.
                bool front = i < 2;
                float phase = (i == 0 || i == 3) ? 1 : -1;
                float swing = phase*gait*Sin(beat);
                float step = Max(0,phase*gait*Cos(beat));
                float angle = -19*swing + (front ? -32 : 16)*win*leap + (front ? 17 : 9)*molt;
                // Lowest point of the sole is the toe or heel after rotation.
                float pitch = -19*Deg2Rad*swing;
                float edge = Sin(pitch)*(pitch > 0 ? .090f : -.038f);
                float reach = (.405f+bob-.074f*step-edge)/(.405f*Cos(pitch));
                legs[i].localRotation = Quaternion.Euler(angle,0,0);
                legs[i].localScale = new Vector3(1,reach,1);
            }
        }
    }
}
