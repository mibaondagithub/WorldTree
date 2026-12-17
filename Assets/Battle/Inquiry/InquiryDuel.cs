using System;
using System.Collections.Generic;

namespace WorldTree
{
    internal sealed class InquiryDuel
    {
        readonly int keyA, keyB;
        readonly bool[] acceptedC = new bool[3];
        readonly HashSet<string> requests = new HashSet<string>(StringComparer.Ordinal);

        internal string ProfileId { get; }
        internal string RunId { get; }
        internal string Next { get; private set; } = "choose_cards";
        internal bool SealA { get; private set; }
        internal bool SealB { get; private set; }
        internal bool Complete { get; private set; }
        internal bool Cancelled { get; private set; }
        internal int Turns => requests.Count;
        bool Closed => Complete || Cancelled;

        internal InquiryDuel(string profileId, string runId, int keyA, int keyB, int[] validC)
        {
            if (string.IsNullOrWhiteSpace(profileId)) throw new ArgumentException(nameof(profileId));
            if (string.IsNullOrWhiteSpace(runId)) throw new ArgumentException(nameof(runId));
            if (keyA < 0 || keyA > 1) throw new ArgumentOutOfRangeException(nameof(keyA));
            if (keyB < 0 || keyB > 1) throw new ArgumentOutOfRangeException(nameof(keyB));
            if (validC == null) throw new ArgumentNullException(nameof(validC));
            if (validC.Length == 0) throw new ArgumentException(nameof(validC));
            foreach (int index in validC)
            {
                if (index < 0 || index >= acceptedC.Length || acceptedC[index])
                    throw new ArgumentException(nameof(validC));
                acceptedC[index] = true;
            }
            ProfileId = profileId;
            RunId = runId;
            this.keyA = keyA;
            this.keyB = keyB;
        }

        // Without a request ID each registered label identifies one distinct pair.
        internal bool Suggest(string label, string next)
            => Accept("label:" + label, label, next);

        internal bool Suggest(string requestId, string label, string next)
            => !string.IsNullOrWhiteSpace(requestId) && Accept("id:" + requestId, label, next);

        bool Accept(string token, string label, string next)
        {
            if (Closed || Turns >= 2) return false;
            string expected = label switch
            {
                "missing_a" => "ask_a",
                "missing_b" => "ask_b",
                "both" => "confirm",
                "contradiction" => "recheck",
                "abstain" => "choose_cards",
                _ => null
            };
            if (expected == null || expected != next || !requests.Add(token)) return false;

            // Next is the only provisional state. Recheck replaces any prior advice
            // without revoking either player-confirmed seal.
            Next = expected;
            return true;
        }

        internal bool Choose(int seal, int index)
        {
            if (Closed) return false;
            if (seal == 0 && !SealA && index == keyA) SealA = true;
            else if (seal == 1 && !SealB && index == keyB) SealB = true;
            else return false;
            return true;
        }

        internal bool Transfer(int index)
        {
            if (Closed || !SealA || !SealB || index < 0 || index >= acceptedC.Length || !acceptedC[index])
                return false;
            Complete = true;
            return true;
        }

        internal void Cancel()
        {
            if (Closed) return;
            Cancelled = true;
            Next = "choose_cards";
        }
    }
}
