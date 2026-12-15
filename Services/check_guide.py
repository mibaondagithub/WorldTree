"""Optional Mono smoke test with inert stubs for Beta's Unity value types."""
import json
import os
from pathlib import Path
import subprocess
import tempfile

from experiment import CONCEPTS, FIXTURE, load, prepare

ROOT = Path(__file__).resolve().parents[1]
HARNESS = r"""
using System;
using WorldTree;
namespace UnityEngine {
    public class Transform {}
    public class Material {}
    public struct Color {}
    public struct Vector3 { public Vector3(float x, float y, float z) {} }
}
class Test {
    static void Main() {
        Guide.SelfTest();
        string line;
        while ((line = Console.ReadLine()) != null) {
            var p = line.Split('\t');
            var labels = p[3].Split(',');
            var ids = Array.ConvertAll(labels, s => "id" + Array.IndexOf(labels, s));
            var item = new Lesson { id = p[0], version = 1, conceptId = p[1],
                promptJa = p[2], choices = labels, choiceIds = ids };
            var a = new Attempt { attemptId = "trial", questionId = p[0],
                version = 1, choiceId = ids[Array.IndexOf(labels, p[4])] };
            var g = new Guide();
            Console.WriteLine(g.Begin("r", a, item, p[5], p[6]));
            if (g.Saved("r", a, item) == null) throw new Exception(p[0]);
        }
    }
}
"""


def main():
    fixture = load(FIXTURE)
    expected = {q: p for q, arm, p in prepare(fixture, 42).values() if arm == "B"}
    lines = ["\t".join([q, CONCEPTS["ulvd".index(q[0])], prompt, ",".join(choices),
                        wrong, question, prior])
             for q, _, prompt, choices, wrong, question, prior in fixture["rows"]]
    mono = os.environ.get("MONO", "mono")
    compiler = [mono, os.environ["MCS_EXE"]] if "MCS_EXE" in os.environ else ["mcs"]
    with tempfile.TemporaryDirectory(dir=ROOT / "Services") as folder:
        source = Path(folder) / "check.cs"
        binary = Path(folder) / "check.exe"
        source.write_text(HARNESS, encoding="utf-8")
        subprocess.run([*compiler, "-out:" + str(binary), "Assets/Core/Beta.cs",
                        "Assets/Tutor/Guide.cs", str(source)], cwd=ROOT, check=True)
        output = subprocess.check_output([mono, str(binary)], input="\n".join(lines),
                                         encoding="utf-8")
    if [json.loads(line) for line in output.splitlines()] != [expected[r[0]] for r in fixture["rows"]]:
        raise AssertionError("Guide and condition B diverged")
    print("PASS Guide.SelfTest, 12 JSON comparisons and fallbacks")


if __name__ == "__main__":
    main()
