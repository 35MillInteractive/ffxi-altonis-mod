"""Apply the Altonis patch to a clean copy of the pinned Forever source."""
from pathlib import Path
import argparse, hashlib, json, subprocess

here = Path(__file__).resolve().parent
meta = json.loads((here / "sources.json").read_text(encoding="utf8"))

def verify(root, which):
    for rel, expected in meta[which].items():
        raw = (root / rel).read_bytes()
        if hashlib.sha256(raw).hexdigest() != expected:
            raise RuntimeError(f"Unexpected {which} contents of {rel}. Use the exact source archive with original line endings.")
    print(f"Verified {len(meta[which])} files ({which})")

if __name__ == "__main__":
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("source", type=Path)
    ap.add_argument("--verify-only", action="store_true", help="check an already patched tree")
    args = ap.parse_args()
    root = args.source.resolve()
    if not args.verify_only:
        verify(root, "before")
        cmd = ["git", "-c", "core.autocrlf=false", "apply", "--whitespace=nowarn"]
        for flags in (["--check"], []):
            subprocess.run([*cmd, *flags, str(here / "mastery.patch")], cwd=root, check=True)
    verify(root, "after")


