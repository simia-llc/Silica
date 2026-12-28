"""Build self-contained Silica skill and AI-kit archives from release resources."""
# Copyright 2026 Simia LLC. Licensed under the Apache License, Version 2.0.
import hashlib
import json
import posixpath
import re
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SKILL = ROOT / "skills/silica"
RESOURCES = {
    "references/CONTRACTS.md": "docs/reference/CONTRACTS.md",
    "references/INSTALLATION.md": "docs/reference/INSTALLATION.md",
    "references/COMPATIBILITY.md": "docs/reference/COMPATIBILITY.md",
    "references/FIRST-CALL.md": "docs/guide/FIRST-CALL.md",
    "references/DOCUMENT.md": "docs/guide/DOCUMENT.md",
    "references/FILES.md": "docs/guide/FILES.md",
    "references/API.md": "docs/reference/API.md",
    "references/TROUBLESHOOTING.md": "docs/reference/TROUBLESHOOTING.md",
    "references/native-signatures.json": "contracts/native-signatures.json",
    "references/native-targets.json": "contracts/native-targets.json",
    "assets/FirstCall.cs": "consumer/guide/FirstCall.cs",
    "assets/MemoryDocument.cs": "consumer/guide/MemoryDocument.cs",
    **{"assets/acquisition/" + name + ".cs": "consumer/acquisition/" + name + ".cs"
       for name in ("GetSilica", "GetSilicaDocuments", "GetSilicaIO",
                    "GetSilicaLocations", "GetSilicaTraversal", "SilicaPayload", "SilicaValue")},
    "LICENSE": "LICENSE",
    "NOTICE.md": "NOTICE.md",
    "THIRD-PARTY-NOTICES.md": "THIRD-PARTY-NOTICES.md",
}
# Files authored inside the skill folder itself; they are not copied from elsewhere.
SKILL_FILES = ("SKILL.md", "references/index.md", "assets/Index.cs")


def bundled_sources(resources):
    """Map each repository path to its path inside the skill."""
    sources = {source: destination for destination, source in resources.items()}
    sources.update({"skills/silica/" + name: name for name in SKILL_FILES})
    return sources


def linked_resources():
    """Return RESOURCES plus every file the bundled Markdown links to, so the skill needs no website."""
    resources = dict(RESOURCES)
    known = bundled_sources(resources)
    pending = list(resources.values())
    while pending:
        source = pending.pop()
        if not source.endswith(".md"):
            continue
        text = (ROOT / source).read_text(encoding="utf-8")
        for target in re.findall(r"\]\(([^)]+)\)", text):
            if "://" in target or target.startswith("#"):
                continue
            resolved = posixpath.normpath(posixpath.join(posixpath.dirname(source), target.split("#")[0]))
            path = ROOT / resolved
            if not path.resolve().is_relative_to(ROOT.resolve()) or not path.exists():
                raise ValueError("Missing portable resource: " + resolved)
            paths = sorted(p for p in path.rglob("*") if p.is_file()) if path.is_dir() else [path]
            for item in paths:
                name = item.relative_to(ROOT).as_posix()
                if name not in known:
                    destination = "resources/" + name
                    known[name] = destination
                    resources[destination] = name
                    pending.append(name)
    return resources


def digest(data):
    return hashlib.sha256(data).hexdigest()


def archive(path, files):
    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED) as target:
        for name, data in sorted(files.items()):
            entry = zipfile.ZipInfo(name, (2026, 11, 23, 0, 0, 0))
            entry.compress_type = zipfile.ZIP_DEFLATED
            entry.external_attr = 0o100644 << 16
            target.writestr(entry, data)
    with zipfile.ZipFile(path) as result:
        assert result.testzip() is None
        assert set(result.namelist()) == set(files)
        assert all(result.read(name) == data for name, data in files.items())


def portable_markdown(text, source, destination, sources):
    """Resolve copied guide links to their bundled copies inside the skill."""
    def link(match):
        label, target = match.groups()
        if "://" in target or target.startswith("#"):
            return match.group(0)
        name, separator, fragment = target.partition("#")
        resolved = posixpath.normpath(posixpath.join(posixpath.dirname(source), name))
        if resolved in sources:
            target = posixpath.relpath(sources[resolved], posixpath.dirname(destination))
        elif (ROOT / resolved).is_dir():
            children = {posixpath.dirname(value) for key, value in sources.items()
                        if posixpath.dirname(key) == resolved}
            if len(children) != 1:
                raise ValueError("Ambiguous portable directory: " + resolved)
            target = posixpath.relpath(children.pop(), posixpath.dirname(destination))
        else:
            raise ValueError("Unbundled portable link: " + resolved)
        if separator:
            target += "#" + fragment
        return "[" + label + "](" + target + ")"
    return re.sub(r"\[([^\]]+)\]\(([^)]+)\)", link, text)


def build():
    """Write the skill folder and archives; return the bundled resources (skill path to source path)."""
    release = json.loads((ROOT / "contracts/release.json").read_text(encoding="utf-8"))
    if "Contract version " + str(release["contractVersion"]) + "." not in (SKILL / "SKILL.md").read_text(encoding="utf-8"):
        raise ValueError("Skill contract must match contracts/release.json")
    resources = linked_resources()
    sources = bundled_sources(resources)
    for destination, source in resources.items():
        path = SKILL / destination
        path.parent.mkdir(parents=True, exist_ok=True)
        data = (ROOT / source).read_bytes()
        if source.endswith(".md"):
            data = portable_markdown(data.decode("utf-8"), source, destination, sources).encode("utf-8")
        path.write_bytes(data)
    contents = {name: (SKILL / name).read_bytes() for name in (*SKILL_FILES, *resources)}
    manifest = {
        "product": "Silica", "skill": "silica",
        "version": release["packageVersion"], "contractVersion": release["contractVersion"],
        "license": "Apache-2.0", "copyright": "Copyright 2026 Simia LLC",
        "nativeTargets": list(json.loads((ROOT / "contracts/native-targets.json").read_text(encoding="utf-8"))),
        "nativePackages": {p.relative_to(ROOT).as_posix(): digest(p.read_bytes())
                           for p in sorted((ROOT / "dist/targets").glob("*/Silica.efxj"))},
        "files": {name: {"sha256": digest(data)} for name, data in contents.items()},
    }
    if len(manifest["nativePackages"]) != len(manifest["nativeTargets"]):
        raise ValueError("Build every native target before packaging the skill")
    contents["manifest.json"] = (json.dumps(manifest, indent=2) + "\n").encode()
    (SKILL / "manifest.json").write_bytes(contents["manifest.json"])
    output = ROOT / "ai"
    output.mkdir(parents=True, exist_ok=True)
    skill_files = {"silica/" + name: data for name, data in contents.items()}
    archive(output / "Silica-skill.zip", skill_files)
    readme = ("# Silica AI kit\n\nContract version 2. See manifest.json for the release identifier.\n\n"
              "Extract the complete silica folder into your assistant's supported skill directory. "
              "For a host without skill discovery, provide its SKILL.md and linked resources as context. "
              "Use references/CONTRACTS.md for all five acquisitions and references/INSTALLATION.md for native installation. "
              "Native packages are supplied separately. This kit grants no execution or deployment permission.\n\n"
              "Example request: Use the skill to write a Silica document consumer with supplied read and write callbacks. "
              "Explain dirty state and recovery when Save throws. Do not execute storage operations.\n\n"
              "Copyright 2026 Simia LLC. Licensed under the Apache License, Version 2.0.\n")
    archive(output / "Silica-AI-Kit.zip", {**skill_files, "README.md": readme.encode(),
            **{name: contents[name] for name in ("LICENSE", "NOTICE.md", "THIRD-PARTY-NOTICES.md")}})
    (output / "manifest.json").write_text(json.dumps({
        "version": release["packageVersion"],
        "files": {name: digest((output / name).read_bytes())
                  for name in ("Silica-skill.zip", "Silica-AI-Kit.zip")},
    }, indent=2) + "\n", encoding="utf-8", newline="\n")
    return resources


if __name__ == "__main__":
    build()
