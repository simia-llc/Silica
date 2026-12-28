# Build Silica

Python 3.10 or later is sufficient; no additional Python packages are needed.
Run from the repository root:

```text
python tools/BuildTarget.py --target epicor-11.3.200 --company SILICADEMO --owner SILICAOWNER
python tools/BuildTarget.py --target epicor-12.1 --company SILICADEMO --owner SILICAOWNER
python tools/BuildTarget.py --target epicor-12.2 --company SILICADEMO --owner SILICAOWNER
```

These public placeholders reproduce the shipped packages in dist/targets.
The shipped packages install as they are, through Simia Setup.
To build for a specific company and owner instead, replace both placeholders. This is optional.
All inputs are in this checkout. No server connection or runtime assembly is needed to package the Functions.
Compilation and runtime acceptance occur in the receiving installation.

For the optional local course, install a .NET 8 SDK and follow docs/lessons/README.md.

## Portable AI resources

After building all three native targets, run `python tools/PackageSkill.py`.
This rebuilds the self-contained skill, AI kit, and release-bound resource manifests under `ai/`.
The archives contain guidance and consumer helpers, not native installs.
