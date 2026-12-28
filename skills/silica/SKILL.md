---
name: silica
description: Integrate, explain, install, or troubleshoot Silica and its five server-side typed capability acquisitions. Use for Silica documents, I/O, locations, traversal, and native package selection; not generic capability-library design.
license: Apache-2.0
---

# Silica

Copyright 2026 Simia LLC. Licensed under the Apache License, Version 2.0.

Silica provides typed file, directory, document, I/O, location, and traversal capabilities for Epicor Kinetic software.

Contract version 2. `manifest.json` records the release,
native targets, exact native package hashes, and every portable resource hash.

- Read [contracts](references/CONTRACTS.md) for all five public acquisitions, exact argument and output shapes, errors, state changes, and ownership rules.
- Read [installation](references/INSTALLATION.md) and [compatibility](references/COMPATIBILITY.md) before selecting or importing a native package.
- Read [API overview](references/API.md) and [troubleshooting](references/TROUBLESHOOTING.md) for consumer entry points and failures.
- Read [first call](references/FIRST-CALL.md) for a complete read-only consumer.
- Copy the actual [acquisition helpers](assets/acquisition/) into the consumer Function, including SilicaPayload and SilicaValue. Make System and Ice.Customization.Sandbox available; use the receiving host's declared Silica reference.

## API and request lifetime

GetFramework, GetDocumentFactory, GetIOHelpers, GetLocationFactory, and GetTraversal
take no inputs. Each returns its documented DataSet and oContractVersion (Int32, 1).
See [native signatures](references/native-signatures.json). These are server-only
capability carriers, not REST response payloads. Return ordinary scalar data from
your own consumer when a remote client needs a result.

Do not claim native API members beyond the receiving host's documented Sandbox
interfaces. The bundled index is a standalone teaching example, not a sixth Silica Function.

Use Silica's acquisition helpers with a declared reference to the installed Silica library.
All five native acquisitions use contract version 2.
The helpers validate the DataSet structure, row count, version, and exact payload types.
Keep their definitions with the consumer Function. Use the returned named members in application code.

Acquire once per request and reuse the returned capabilities during that request.
Do not serialize delegates, retain native interfaces across requests, or treat them as durable handles.
Document and location factory calls return typed operation groups with their own captured configuration.
Document factories perform no storage I/O until Load or Save invokes the supplied callbacks.

Use [the index reference](references/index.md) with [the complete C# example](assets/Index.cs).
It describes the shipped example's state, aliasing, normalization, and failure behavior.
Supply your own normalization callback to extend that example.

For Silica consumers, use the bundled first-call and contract references.
Use the actual installed signature and host permissions; do not infer them from an example.
Dispose resources your operation acquires. Leave borrowed resources open.
Use UseOwned when work failures must remain primary if cleanup also fails.
If a storage write has an uncertain outcome, inspect the intended address before another attempt.

## Install the skill

Extract the complete silica folder from Silica-skill.zip into your assistant's supported skill directory. Keep all references, assets, manifest, and legal files together. For a host without skill discovery, provide SKILL.md and its linked resources as context. Compare an existing copy before replacing it. Installing this skill does not install the native library.
The skill does not grant permission to import libraries or execute storage changes.

## Troubleshooting

If acquisition fails, check the declared library reference, publication, company mapping, contract version, and exact payload types. A storage access failure calls for checking the caller and configured backend, not weakening contract validation. If Save throws, preserve dirty state and inspect the target before retrying an uncertain write. Local builds do not prove receiving-host execution.

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
