# AI entry point

Select the receiving lane from `contracts/native-targets.json`.
Build with `tools/BuildTarget.py` using the actual owner and company.
Read [compatibility](../reference/COMPATIBILITY.md) for the package versions and available folder values.
Compile and test all five acquisitions in the receiving host.
Do not introduce another carrier or fallback for absent APIs.

Read [contracts](../reference/CONTRACTS.md) for the typed caller helpers and their maintained transport shapes. Read [architecture](../reference/ARCHITECTURE.md), [API reference](../reference/API.md), and [compatibility](../reference/COMPATIBILITY.md) for API behavior and supported targets. All five acquisitions use the single current contract version 2. Do not create parallel or legacy contract paths.

The packaged Function bodies are in [src/functions](../../src/functions/GetFramework.cs); [Capabilities](../../src/Capabilities.cs) is a local copy of the same helpers for tests and examples. The [files guide](../guide/FILES.md) documents the consumer Functions, exact scalar signatures and effects. The [course](../lessons/README.md) supplies teaching examples and worked solutions. Usage and extension guidance is in the [Silica skill](../../skills/silica/SKILL.md). The actual installable skill folder and every linked resource are included in the package. See [AI resource installation and checks](../reference/AI-RESOURCES.md).

Fixed DataSet table/column identifiers carry known typed payloads. They do not dispatch strings as method names. Use GetSilica, GetSilicaDocuments, GetSilicaIO, GetSilicaLocations and GetSilicaTraversal in caller logic. The shared adapters check the scalar version, schema, cardinality and exact types. Document creation and location creation also return typed results. Do not reproduce transport extraction in business code. Delegates and native interfaces remain within their originating request. Use UseOwned for owned resources when preserving work and cleanup failures. Borrow streams only when the owner remains responsible for disposal. Cleanup diagnostic attachment is best-effort when Exception.Data is unavailable or read-only. The original work exception still propagates.

Traversal rejects an oversized listing before sorting or per-entry callbacks. This does not bound allocation inside the native listing operation. Record your workflow's intended storage address before execution and retain it for failure reconciliation. Do not infer output delivery after an exception or replay uncertain writes.

This repository contains source, packages, documentation, examples, and the reusable silica skill.
Confirm which server and company you may change before importing packages or writing files.
A local build passing does not show that the package compiles, runs or has permission on the server; check each separately.
Contract 2 has no compatibility paths for earlier versions.
