# Native compatibility

All five acquisitions use contract 2.
The builder maintains these target profiles:

| Release | Target | Native package version | Sandbox API baseline | Folder values |
|---|---|---|---|---|
| 2024.2 | epicor-11.3.200 | 4.3.200 | 4.3.200.0 | UserData, CompanyData |
| 2025.2 | epicor-12.1 | 5.1.100 | 5.1.100.0 | UserData, CompanyData, FileShare, Ftp |
| 2026.100 | epicor-12.2 | 5.2.100 | 5.1.100.0 | UserData, CompanyData, FileShare, Ftp |

Application release names and native package versions are different identifiers.
The native package version, not the release name, selects the target: the builder writes it into the package's `Version` and `EpicorVersion` fields.
Select the target from the receiving API. Do not select it from an environment name.

The native package version and the Sandbox API baseline are also separate.
The `epicor-12.2` target writes native package version 5.2.100 but uses Sandbox API baseline 5.1.100.0.
In `contracts/native-targets.json`, the Sandbox assembly recorded for that target has the same version and the same SHA-256 hash as the one recorded for `epicor-12.1`, so both targets describe the same Sandbox API.
The two targets also list the same folder values.

All targets build the same current contract-1 source with the same five acquisition signatures.
Do not infer compatibility with an unlisted target.

A package build does not establish native compilation, permissions, or runtime behavior.
Check the [installation procedure](INSTALLATION.md) in each receiving host.
Use the receiving host documentation for its Sandbox API.
