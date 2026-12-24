"""Losslessly recompress MSBuild's PNG inputs into obj, never the source assets."""
from concurrent.futures import ProcessPoolExecutor
from hashlib import sha256
import os
from pathlib import Path
import sys

os.environ.setdefault("RAYON_NUM_THREADS", "3")
sys.path.insert(0, str(Path("obj/PrivatePngBuildTool").resolve()))
try:
    import oxipng
except ImportError:
    sys.exit("Install the build tool: python -m pip install --target obj/PrivatePngBuildTool pyoxipng==9.1.1")

manifest = Path(sys.argv[1])
recipe = Path(__file__).read_bytes()


def pack(name):
    src = Path(name)
    if src.is_absolute() or ".." in src.parts or src.suffix.lower() != ".png":
        raise ValueError(name)
    dst = manifest.parent / "packed" / src
    dst.parent.mkdir(parents=True, exist_ok=True)
    original = src.read_bytes()
    stamp = dst.with_suffix(".sha256")
    key = sha256(recipe + original).hexdigest()
    if dst.exists() and stamp.exists() and stamp.read_text() == key:
        return len(original), dst.stat().st_size
    compressed = oxipng.optimize_from_memory(
        original, level=4, strip=oxipng.StripChunks.none(), optimize_alpha=False,
        bit_depth_reduction=False, color_type_reduction=False, palette_reduction=False,
        grayscale_reduction=False, scale_16=False,
    )
    best = min(original, compressed, key=len)
    dst.write_bytes(best)
    stamp.write_text(key)
    return len(original), len(best)


if __name__ == "__main__":
    names = manifest.read_text(encoding="utf-8-sig").splitlines()
    if not names or len(names) != len(set(names)):
        sys.exit("Missing or duplicate PNG resources")
    with ProcessPoolExecutor(max_workers=4) as pool:
        results = list(pool.map(pack, names))
    print("Packed %d PNGs, saved %d bytes" % (len(results), sum(a-b for a, b in results)))
