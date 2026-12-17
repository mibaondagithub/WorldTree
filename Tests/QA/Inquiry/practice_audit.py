"""Check direct progression writes in Inquiry*.cs. Aliases and indirect calls need review."""
import re
from pathlib import Path

ASSETS = Path(__file__).resolve().parents[3] / "Assets"
# Mask comments and ordinary literals while preserving offsets for diagnostics.
IGNORED = re.compile(r'//[^\n]*|/\*.*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'', re.S)
STATE = (r"\b(?:(?:logbook|stored)(?:\s*\.\s*\w+(?:\s*\[[^;]*?\])?)?"
         r"|progressVersion|lessonsDone|mathScore|physicsScore|unlocked|mastered|traits|stage"
         r"|standing|backtrack|cloudFrom|cloudTo)(?!\w)")
WRITE = re.compile(r"(?:\+\+|--)\s*" + STATE + "|" + STATE +
                   r"\s*(?:\+\+|--|(?:[+*/%&|^?-]|<<|>>|\?\?)?=(?!=|>))")
# Study is allowed only at the explicit chapter transition. Bracket that action
# separately in PlayTrace, since the witness includes read and Studied.
CALL = re.compile(
    r"\b(?:(?:logbook|stored)\s*\.\s*(?:Answer|Guide|Visit|Cross|FinishExam|RingBell)"
    r"|growth\s*\.\s*(?:Apply|Tick)|trials\s*\.\s*(?:Submit|NoteHint)|exam\s*\.\s*Add"
    r"|(?:history|usedHints|origins)\s*\.\s*(?:Add|Clear|Remove\w*|Insert\w*)"
    r"|SaveBranch|Land|Warp|NewAdventure|ResetCrown)\s*\(")


def violations(source):
    code = IGNORED.sub(lambda match: " " * len(match.group()), source)
    for rule in (CALL, WRITE):
        for match in rule.finditer(code):
            yield source.count("\n", 0, match.start()) + 1


def main():
    files = sorted(ASSETS.rglob("Inquiry*.cs"))
    if not files:
        raise SystemExit("Missing Inquiry sources")
    failures = 0
    for path in files:
        for line in sorted(set(violations(path.read_text(encoding="utf-8")))):
            print(f"{path.relative_to(ASSETS.parent)}:{line} possible progression write")
            failures += 1
    print(f"Checked {len(files)} Inquiry files, {failures} flagged lines")
    return int(bool(failures))


if __name__ == "__main__":
    raise SystemExit(main())
