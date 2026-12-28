# Install Silica

## Requirements

Silica uses the Epicor Kinetic Sandbox API supplied by the receiving host.
No separate Call library or custom assembly is required.
Select the target from the actual native API and package version.
Read [compatibility](COMPATIBILITY.md).

## Shipped packages

The shipped packages are in `dist/targets/<target>/Silica.efxj`.
They use the neutral company `SILICADEMO` and owner `SILICAOWNER`.
Install them as they are, through Simia Setup. This is the recommended default.
Do not create accounts or companies to match these names.

## Build for a specific company (optional)

Rebuilding for a specific company and owner is optional. See [BUILD.md](../../BUILD.md).
Use Python 3.10 or later. Run one command for the selected target:

```text
python tools/BuildTarget.py --target epicor-11.3.200 --company YOUR_COMPANY --owner YOUR_OWNER
python tools/BuildTarget.py --target epicor-12.1 --company YOUR_COMPANY --owner YOUR_OWNER
python tools/BuildTarget.py --target epicor-12.2 --company YOUR_COMPANY --owner YOUR_OWNER
```

Output is in `dist/targets/<target>/`.

## Install and check

1. Export the existing library for recovery.
2. Import the selected EFXJ through Simia Setup, or through Kinetic Function Library Designer.
3. Check the owner, company mappings, signatures, and references.
4. Compile all five acquisition Functions.
5. Enable and publish Silica for declared-reference calls.
6. Export the installed library and compare its bodies and signatures with the intended package.
7. Test a representative call with the intended caller.

Add a declared Silica library reference to each consuming Function library.
Use the host-provided Sandbox context.
Keep delegates and native interfaces within the originating request.
Use the [first-call guide](../guide/FIRST-CALL.md) for a read-only example.

The optional [consumer](../guide/FILES.md) contains demonstration and verification Functions.
Installing Silica does not install this consumer.
Use explicit authorization and exact cleanup addresses for examples that write files.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
