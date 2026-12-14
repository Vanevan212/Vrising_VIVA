"""Recreate the file contents of Progenitor-VIVA-Source.zip from the pinned source and review overlay."""

from argparse import ArgumentParser
from hashlib import sha256
import json
from pathlib import Path
from zipfile import ZipFile


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("upstream_zip", type=Path)
    parser.add_argument("destination", type=Path)
    args = parser.parse_args()
    here = Path(__file__).resolve().parent
    manifest = json.loads((here / "source-manifest.json").read_text(encoding="utf-8"))
    files = {}
    with ZipFile(args.upstream_zip) as upstream:
        originals = {entry.partition("/")[2]: entry for entry in upstream.namelist()}
        for name, expected in manifest["files"].items():
            if expected["overlay"]:
                data = (here / "overrides" / name).read_bytes()
            else:
                data = upstream.read(originals[name])
            if sha256(data).hexdigest() != expected["sha256"]:
                raise ValueError(f"Source hash mismatch: {name}")
            files[name] = data

    args.destination.mkdir(parents=True, exist_ok=False)
    for name, data in files.items():
        path = args.destination / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
    print(f"Verified and reconstructed {len(files)} files.")


if __name__ == "__main__":
    main()
