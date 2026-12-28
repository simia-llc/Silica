# Silica

Silica provides typed file and directory capabilities for Epicor Kinetic Functions.
It also provides document state, I/O helpers, configured locations, and ordered traversal.
All five acquisition Functions use contract 2. This is Silica version 1.0.0.
Returned delegates stay within the originating request. Do not serialize or store them for later requests.

## Start here

- [Install Silica](docs/reference/INSTALLATION.md).
- [Make your first call](docs/guide/FIRST-CALL.md).
- [Read the contracts](docs/reference/CONTRACTS.md).
- [Read the API index](docs/reference/API.md).
- [Follow the course](docs/lessons/README.md).
- [Use the AI guide](docs/ai/README.md).
- [Build the packages](BUILD.md).

## Native packages

Packages are in `dist/targets/<target>/Silica.efxj`.
The maintained targets are `epicor-11.3.200`, `epicor-12.1`, and `epicor-12.2`.
Read [compatibility](docs/reference/COMPATIBILITY.md) before selecting a target.
The shipped packages use the neutral company `SILICADEMO` and owner `SILICAOWNER`.
Install them as they are, through Simia Setup. This is the recommended default.
Rebuilding for a specific company and owner is optional. See [BUILD.md](BUILD.md).

Silica uses the host-provided Kinetic Sandbox API. It requires no separate Call library or custom assembly.
The optional consumer and lessons are examples. They are not required installations.

Building these packages does not establish native compilation or runtime behavior in your installation.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.

## License

Copyright 2026 Simia LLC. Licensed under the Apache License, Version 2.0.

See [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md).
