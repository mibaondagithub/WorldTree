using System;
using WorldTree;

internal static class ToolChecks
{
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception("InquiryTools " + name);
    }

    static InquiryReply Reply(string step)
    {
        var r = new InquiryReply {
            v = 1, status = "ok", source = "local_model", feature = "18", step = step,
            sessionId = "s", profileId = "p", profileRevision = 3, runId = "r"
        };
        if (step == "offer")
        {
            r.tool = "run_case";
            r.callId = "one";
            r.variantId = "D";
            r.a = "";
        }
        else
        {
            r.a = "r-a";
            r.b = "r-b";
            r.variantId = "";
            if (step == "compare")
            {
                r.tool = "compare_runs";
                r.callId = "two";
            }
            else
            {
                r.tool = "";
                r.change = "same";
            }
        }
        return r;
    }

    static InquiryTools Gate()
    {
        var variants = new[] { "A", "B", "D", "E" };
        var gate = new InquiryTools("s", "p", 3, "r", variants);
        variants[2] = "X";
        return gate;
    }

    internal static void Run()
    {
        var g = Gate();
        var offer = Reply("offer");
        var compare = Reply("compare");
        var explain = Reply("explain");
        Check(!g.Offer(null) && !g.Confirm(null) && !g.Compare(compare), "before offer");
        foreach (var mutate in new Action<InquiryReply>[] {
            r => r.v = 2, r => r.status = "failed", r => r.source = "saved", r => r.feature = "11",
            r => r.step = "compare", r => r.sessionId = "other", r => r.profileId = "other",
            r => r.profileRevision = 4, r => r.runId = "other", r => r.tool = "execute",
            r => r.callId = " ", r => r.variantId = "A", r => r.variantId = "X",
            r => r.a = "r-a", r => r.b = "r-b", r => r.change = "same", r => r.label = "both"
        })
        {
            var bad = Reply("offer");
            mutate(bad);
            Check(!g.Offer(bad), "forged offer");
        }
        Check(g.Offer(offer) && !g.Offer(offer) && g.Calls == 0, "offer replay");
        offer.variantId = "B";
        offer.callId = "two";
        Check(g.VariantId == "D" && !g.Confirm("B") && !g.Compare(compare), "pending confirmation");
        Check(g.Confirm("D") && !g.Confirm("D") && g.Calls == 1, "confirm once");
        Check(!g.Explain(explain, "same"), "early explanation");

        foreach (var mutate in new Action<InquiryReply>[] {
            r => r.callId = "one", r => r.callId = null, r => r.tool = "run_case",
            r => r.a = "r-b", r => r.b = "other-b", r => r.variantId = "D",
            r => r.change = "same", r => r.sessionId = "other"
        })
        {
            var bad = Reply("compare");
            mutate(bad);
            Check(!g.Compare(bad), "forged comparison");
        }
        Check(g.Compare(compare) && !g.Compare(compare) && g.Calls == 2, "compare once");
        Check(!g.Explain(explain, "half"), "local mismatch");
        foreach (var mutate in new Action<InquiryReply>[] {
            r => r.change = "unknown", r => r.tool = "compare_runs", r => r.callId = "three",
            r => r.a = "other-a", r => r.b = null, r => r.variantId = "D", r => r.runId = "other"
        })
        {
            var bad = Reply("explain");
            mutate(bad);
            Check(!g.Explain(bad, bad.change), "forged explanation");
        }
        Check(g.Explain(explain, "same") && !g.Explain(explain, "same") && g.Calls == 2, "finish once");

        foreach (string change in new[] { "half", "same", "double", "other", "supported",
                                          "contradicted", "undecided", "elements" })
        {
            g = Gate();
            explain.change = change;
            Check(g.Offer(Reply("offer")) && g.Confirm("D") && g.Compare(compare) &&
                g.Explain(explain, change), change);
        }

        for (int stage = 0; stage <= 3; stage++)
        {
            g = Gate();
            if (stage >= 1) Check(g.Offer(Reply("offer")), "setup offer");
            if (stage >= 2) Check(g.Confirm("D"), "setup confirm");
            if (stage >= 3) Check(g.Compare(compare), "setup compare");
            int calls = g.Calls;
            g.Cancel();
            g.Cancel();
            Check(!g.Offer(Reply("offer")) && !g.Confirm("D") && !g.Compare(compare) &&
                !g.Explain(explain, explain.change) && g.Calls == calls, "cancel");
        }
    }
}
