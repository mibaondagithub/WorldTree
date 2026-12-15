using System;
using UnityEngine;

namespace WorldTree
{
    public static class Beta
    {
        public const string Title = "エーツ・ハッダアット・トーヴ・ヴァーラー";
        public const string Version = "0.2";
        public const string Math = "math", Physics = "physics";
        public const string Edge = "speed.average:wheel", Wheel = "wheel", Home = "meadow";
        public const float Border = 30f, WarpYaw = 23f;
        public static readonly Vector3 Start = new Vector3(0,0,-5);
        public static readonly Vector3 Arrival = new Vector3(0,0,48);
        public static readonly Vector3 Ridge = new Vector3(0,0,79);
        public static readonly Vector3 Mill = new Vector3(7,0,54);
        public static readonly Vector3[] Battles = { new Vector3(-3,0,3), new Vector3(-3,0,51) };
        public static readonly Vector3[] Stones = { new Vector3(3,0,3), new Vector3(3,0,51) };
        public static readonly Vector3 Gate = new Vector3(-5,0,-2);
        public static readonly string[] Fields = { "自然科学", "工学・技術", "医学・保健学", "農学・獣医学", "社会科学", "人文学・芸術" };
        public static string Region(float z) => z < Border ? Math : Physics;
    }

    [Flags] public enum Marks { None=0, Math=1, Physics=2 }
    public enum Mood { Idle, Walk, Win, Lose, Molt }
    // Geometry in metres. Construct once. Parent transforms have unit scale.
    public interface ITerrain
    {
        void Build(Transform parent, Func<Color, Material> paint);
        float Height(float x, float z);
        bool Walkable(float x, float z);
        void Tick(float seconds);
    }
    public interface IFamiliar
    {
        void Build(Transform parent, Func<Color, Material> paint);
        void Pose(float seconds, float speed01, Mood mood, Marks marks, int stage);
    }
    public interface ITree
    {
        void Build(Transform parent, Func<Color, Material> paint);
        Vector3 Anchor(int index); // world coordinates, 0..5 FORD, 6 math, 7 physics
        void Show(int selected, bool mathVisited, bool physicsVisited, bool warped, float seconds);
    }

    [Serializable] public class Lesson
    {
        public string id, region, conceptId, promptJa, hintJa;
        public int version;
        public string[] choices, choiceIds;
    }
    [Serializable] public class Attempt
    {
        public string attemptId, questionId, choiceId, outcome;
        public bool correct, hintUsed;
        public int version;
    }
    [Serializable] public class Hint
    {
        public string requestId, attemptId, mode, hintJa;
        public string[] sourceIds, suggestedConceptIds;
    }
    public struct Waypoint
    {
        public string regionId, conceptId, spawnId;
        public Vector3 position;
        public float yaw, pitch;
    }
}
