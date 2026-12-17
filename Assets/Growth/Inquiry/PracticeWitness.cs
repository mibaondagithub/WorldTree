using System;
using System.Collections.Generic;

namespace WorldTree
{
    // Capture at PlayTrace boundaries. Only the digest survives the call.
    internal sealed class PracticeWitness
    {
        readonly ulong digest;

        // Supply Journey's private counters in the same order via a local capture function.
        internal PracticeWitness(BranchBook book, Evolution growth, IReadOnlyList<Attempt> history,
            Trials trials, params int[] counters)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (growth == null) throw new ArgumentNullException(nameof(growth));
            if (history == null) throw new ArgumentNullException(nameof(history));
            if (trials == null) throw new ArgumentNullException(nameof(trials));

            // Order-sensitive, process-local comparison, including same-count replacements.
            ulong hash = 14695981039346656037UL;
            void Add(long value) => hash = unchecked((hash ^ (ulong)value) * 1099511628211UL);
            void AddArray(int[] values)
            {
                Add(values?.Length ?? -1);
                if (values != null) foreach (int value in values) Add(value);
            }

            Add(book.edition);
            Add(book.bookmark);
            Add(book.visits);
            Add(book.read);
            Add(book.correct);
            Add(book.mastered);
            Add(book.crossings);
            Add(book.pending);
            Add(book.independent);
            Add(book.fallen);
            Add(book.awakened);
            AddArray(book.answers);
            AddArray(book.leaves); // Includes studied, walked, crossed, passed and bell flags.
            AddArray(book.exams);
            AddArray(book.ends);
            AddArray(book.badges);
            AddArray(book.bonds);

            Add(history.Count);
            foreach (var attempt in history)
            {
                if (attempt == null) { Add(-1); continue; }
                Add(attempt.version);
                Add(attempt.attemptId?.GetHashCode() ?? 0);
                Add(attempt.questionId?.GetHashCode() ?? 0);
                Add(attempt.choiceId?.GetHashCode() ?? 0);
                Add(attempt.outcome?.GetHashCode() ?? 0);
                Add(attempt.correct ? 1 : 0);
                Add(attempt.hintUsed ? 1 : 0);
            }
            // Errors would clone the entire notebook. Read the per-question totals instead.
            Add(trials.Unlocked ? 1 : 0);
            foreach (string id in trials.Ids)
            {
                Add(trials.Failures(id));
                Add(trials.Explain(id) == null ? 0 : 1);
            }

            // Passive Tick adds BodyXp and decays Expression (180 s half-life) and can
            // affect Share. Compare BodyXp separately when the trace guarantees no Tick.
            Add(growth.Stage);
            Add((int)growth.Traits);
            Add(growth.Level(Beta.Math));
            Add(growth.Level(Beta.Physics));
            Add(BitConverter.DoubleToInt64Bits(growth.Genome(Beta.Math)));
            Add(BitConverter.DoubleToInt64Bits(growth.Genome(Beta.Physics)));
            AddArray(counters);
            digest = hash;
        }

        internal bool Unchanged(PracticeWitness current) => current != null && digest == current.digest;
    }
}
