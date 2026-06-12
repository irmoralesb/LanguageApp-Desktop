import re
from collections import Counter
from pathlib import Path

base = Path(__file__).parent.parent / "LanguageApp.Desktop/Infrastructure/Data/Scripts/Catalogs"
for f in base.glob("*_en.sql"):
    lines = f.read_text(encoding="utf-8").splitlines()
    print(f.name, "lines", len(lines))

words = []
for line in open(base / "adverbs_en.sql", encoding="utf-8"):
    m = re.search(r"VALUES \('[^']+', '[^']+', '([^']+)'", line)
    if m:
        words.append(m.group(1).lower())
dups = [w for w, c in Counter(words).items() if c > 1]
print("adverb dups", dups[:20], "count", len(dups))
