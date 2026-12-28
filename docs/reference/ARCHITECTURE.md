# Architecture

The consumer depends on Silica.  Silica depends on supported Sandbox interfaces. Configured objects accept narrow explicit capabilities. No application policy, credentials, target profiles or unrelated protocols belong in the library.

```mermaid
flowchart TD
    C[Consumer] --> G[GetFramework — current contract]
    C --> F[Other acquisitions — same contract]
    G --> N[Native File and Directory interfaces]
    F --> O[Configured objects and private closure state]
    O --> D[Injected read/write and listing capabilities]
    D --> N
    D --> S[Consumer substitutes]
    N --> A[Supported Sandbox API]
```

The native carrier is a fixed DataSet cell containing an exact boxed tuple or delegate plus a scalar contract version. There is no reflection, dynamic invocation or string-based member dispatch.

Three paths are visible: data-only Function calls, direct delegate invocation (document operations), and declared-reference Function dispatch (EfxLib.Silica acquisitions). A delegated call does not recreate Function authorization or transaction setup. Native backend permissions remain effective.

Factory construction validates configuration but performs no file I/O. Short-lived readers/writers are acquired within operations. Native interfaces are used inside the originating server request. No cross-request closure retention is implemented. State ownership, aliases and persisted reconstruction are described in CONTRACTS.md and the course.

The source includes the five native acquisition Function bodies, portable capabilities, and native adapters. The package builder reads the included Function bodies and contract signatures.
