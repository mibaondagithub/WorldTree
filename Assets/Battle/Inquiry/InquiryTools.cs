using System;
using System.Collections.Generic;

namespace WorldTree
{
    internal sealed class InquiryTools
    {
        readonly string session, profile, run;
        readonly int profileRevision;
        readonly HashSet<string> variants;
        string offerId;
        bool closed;

        internal string VariantId { get; private set; }
        internal int Calls { get; private set; }

        internal InquiryTools(string session, string profile, int profileRevision, string run, string[] allowedVariants)
        {
            if (string.IsNullOrWhiteSpace(session)) throw new ArgumentException(nameof(session));
            if (string.IsNullOrWhiteSpace(profile)) throw new ArgumentException(nameof(profile));
            if (string.IsNullOrWhiteSpace(run)) throw new ArgumentException(nameof(run));
            foreach (char c in run)
                if (c < ' ' || c > '~') throw new ArgumentException(nameof(run));
            if (allowedVariants == null) throw new ArgumentNullException(nameof(allowedVariants));

            this.session = session;
            this.profile = profile;
            this.profileRevision = profileRevision;
            this.run = run;
            variants = new HashSet<string>(allowedVariants, StringComparer.Ordinal);
        }

        // InquirySession validates the pending request and deadline before dispatch.
        bool Matches(InquiryReply r, string step)
        {
            return !closed && r != null && r.v == 1 && r.status == "ok" && r.source == "local_model" &&
                r.feature == "18" && r.step == step && r.sessionId == session && r.profileId == profile &&
                r.profileRevision == profileRevision && r.runId == run && string.IsNullOrEmpty(r.frameId) &&
                string.IsNullOrEmpty(r.label) && string.IsNullOrEmpty(r.next) &&
                string.IsNullOrEmpty(r.objectId) && string.IsNullOrEmpty(r.attribute) &&
                r.first == 0 && r.second == 0 && (r.leaves == null || r.leaves.Length == 0) && (r.scores == null || r.scores.Length == 0) &&
                (r.evidenceIds == null || r.evidenceIds.Length == 0) && (r.reasons == null || r.reasons.Length == 0);
        }

        internal bool Offer(InquiryReply r)
        {
            if (offerId != null || !Matches(r, "offer") || r.tool != "run_case" ||
                string.IsNullOrWhiteSpace(r.callId) || string.IsNullOrWhiteSpace(r.variantId) ||
                r.variantId == "A" || !variants.Contains(r.variantId) ||
                !string.IsNullOrEmpty(r.a) || !string.IsNullOrEmpty(r.b) || !string.IsNullOrEmpty(r.change))
                return false;

            offerId = r.callId;
            VariantId = r.variantId;
            return true;
        }

        internal bool Confirm(string variantId)
        {
            if (closed || offerId == null || Calls != 0 || variantId != VariantId) return false;
            Calls = 1;
            return true;
        }

        bool Pair(InquiryReply r)
        {
            return string.IsNullOrEmpty(r.variantId) && r.a == run + "-a" && r.b == run + "-b";
        }

        internal bool Compare(InquiryReply r)
        {
            if (Calls != 1 || !Matches(r, "compare") || !Pair(r) || r.tool != "compare_runs" ||
                string.IsNullOrWhiteSpace(r.callId) || r.callId == offerId || !string.IsNullOrEmpty(r.change))
                return false;

            Calls = 2;
            return true;
        }

        internal bool Explain(InquiryReply r, string expected)
        {
            if (Calls != 2 || !Matches(r, "explain") || !Pair(r) ||
                !string.IsNullOrEmpty(r.tool) || !string.IsNullOrEmpty(r.callId) || r.change != expected)
                return false;

            switch (expected)
            {
                case "half": case "same": case "double": case "other":
                case "supported": case "contradicted": case "undecided": case "elements":
                    closed = true;
                    return true;
                default:
                    return false;
            }
        }

        internal void Cancel() => closed = true;
    }
}
