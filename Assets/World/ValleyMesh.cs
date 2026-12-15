using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace WorldTree
{
    public sealed partial class Valley
    {
        static readonly V X = V.right, Y = V.up, Z = V.forward;
        static Color Ink(int rgb) => new Color((rgb >> 16) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
        static V Polar(float a) => X * Cos(a) + Y * Sin(a);

        // Faces use independent vertices for broken highlights on masonry and leaves.
        // The landscape instead shares grid vertices for continuous normals.
        sealed class Batch
        {
            readonly List<V> points = new List<V>();
            readonly List<Color32> colors = new List<Color32>();
            readonly List<int> indices = new List<int>();

            public int Add(V p, Color c)
            {
                points.Add(p);
                colors.Add(c);
                return points.Count - 1;
            }

            public void Face(int a, int b, int c)
            {
                indices.Add(a);
                indices.Add(b);
                indices.Add(c);
            }

            public void Tri(V a, V b, V c, Color low, Color high, bool both = false)
            {
                int i = Add(a, low);
                Add(b, low);
                Add(c, high);
                Face(i, i+1, i+2);
                if (both) Tri(b,a,c,low,high);
            }

            public void Quad(V a, V b, V c, V d, Color tint)
            {
                int i = Add(a,tint);
                Add(b,tint);
                Add(c,tint);
                Add(d,tint);
                Face(i,i+1,i+2);
                Face(i,i+2,i+3);
            }

            // Extrude a counterclockwise polygon (as viewed from +depth).
            public void Slab(V a, V b, V c, V d, V depth, Color tint)
            {
                Quad(d,c,b,a,tint);
                Quad(a+depth,b+depth,c+depth,d+depth,tint);
                Quad(a,b,b+depth,a+depth,tint*.77f);
                Quad(b,c,c+depth,b+depth,tint*.91f);
                Quad(c,d,d+depth,c+depth,tint);
                Quad(d,a,a+depth,d+depth,tint*.91f);
            }

            public void Box(V p, V x, V y, V z, Color tint)
            {
                V a = p - (x+y+z)*.5f;
                Slab(a,a+x,a+x+y,a+y,z,tint);
            }

            public void Block(V p, float w, float h, float d, Color tint)
                => Box(p,X*w,Y*h,Z*d,tint);

            public void Beam(V a, V b, float w, float d, Color tint)
            {
                V up = (b-a).normalized;
                V right = V.Cross(up, Abs(up.z) > .95f ? X : Z).normalized;
                Box((a+b)*.5f, right*w, b-a, V.Cross(right,up)*d, tint);
            }

            public void Arc(V p, float r, float outer, float start, float end, float depth, Color tint)
            {
                V a = Polar(start), b = Polar(end);
                p -= Z*(depth*.5f);
                Slab(p+a*r,p+a*outer,p+b*outer,p+b*r,Z*depth,tint);
            }

            public Transform Finish(Transform parent, Material paint, string name, bool solid = false)
            {
                var mesh = new Mesh { name = name };
                if (points.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(points);
                mesh.SetColors(colors);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();
                var node = new GameObject(name);
                node.transform.SetParent(parent,false);
                node.AddComponent<MeshFilter>().sharedMesh = mesh;
                node.AddComponent<MeshRenderer>().sharedMaterial = paint;
                if (solid) node.AddComponent<MeshCollider>().sharedMesh = mesh;
                return node.transform;
            }
        }
    }
}
