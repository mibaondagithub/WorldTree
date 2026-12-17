using UnityEngine;

namespace WorldTree
{
    internal static class InquiryAnchors
    {
        internal static Vector3 Center(string objectId)
        {
            if (objectId == "wheel") return Beta.Mill + Vector3.up * 6.57f;
            if (objectId == "bridge") return new Vector3(0, .72f, 30);
            return Vector3.zero;
        }

        internal static bool Visible(Camera cam, string objectId, Rect viewport)
        {
            bool wheel = objectId == "wheel";
            if (!cam || (!wheel && objectId != "bridge") ||
                !(viewport.xMin >= 0 && viewport.yMin >= 0 &&
                  viewport.width > 0 && viewport.height > 0 &&
                  viewport.xMax <= 1 && viewport.yMax <= 1)) return false;

            Vector3 center = Center(objectId);
            // A distant second landmark must not steal the centre of the shot.
            Vector3 mid = cam.WorldToViewportPoint(center);
            if (mid.z <= 0 || Mathf.Abs(mid.x - viewport.center.x) > .315f*viewport.width ||
                Mathf.Abs(mid.y - viewport.center.y) > .35f*viewport.height) return false;
            float face = cam.transform.position.z < center.z ? -.91f : .91f;
            int count = wheel ? 16 : 15;
            int visible = 0;
            Vector2 min = Vector2.one, max = Vector2.zero;
            for (int i = 0; i < count; i++)
            {
                Vector3 point = wheel ? Rim(center, face, i) : Bridge(i);
                Vector3 p = cam.WorldToViewportPoint(point);
                if (!(p.z > 0 && p.z >= cam.nearClipPlane && p.z <= cam.farClipPlane &&
                      viewport.Contains((Vector2)p))) continue;

                // The rotor has no collider. The deck shares one with other solids.
                // Start at the near plane and stop just short of the sampled surface.
                Ray ray = cam.ViewportPointToRay(p);
                float distance = Vector3.Dot(point - ray.origin, ray.direction);
                if (distance > .02f && Physics.Raycast(ray, distance - .02f,
                    cam.cullingMask, QueryTriggerInteraction.Ignore)) continue;

                visible++;
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }

            // Require 40% of the samples and a measurable span in both crop axes.
            Vector2 span = max - min;
            return visible * 5 >= count * 2 &&
                   span.x >= .06f * viewport.width && span.y >= .06f * viewport.height &&
                   (span.x >= .30f * viewport.width || span.y >= .30f * viewport.height);
        }

        // ValleyWater.Mill rotates around Z, so both continuous rings stay in place.
        static Vector3 Rim(Vector3 center, float face, int i)
        {
            float angle = i * Mathf.PI / 4;
            float radius = i < 8 ? 4.7f : 2.14f;
            return center + new Vector3(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle), face);
        }

        // ValleyRoad.Bridge has posts every two metres along the arched deck.
        static Vector3 Bridge(int i)
        {
            float z = 22 + 4 * (i / 3);
            float deck = .36f * (1 + Mathf.Cos((z - 30) * Mathf.PI / 10));
            int side = i % 3 - 1;
            return new Vector3(side * 3.68f, deck + (side == 0 ? 0 : 1.18f), z);
        }
    }
}
