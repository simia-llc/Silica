# Troubleshooting and extension

For the terms used on this page, such as capability, carrier and contract version, see [Terms](API.md#terms).

A local build succeeds but native import fails: retain the exact package, inspect target state, and obtain compiler diagnostics. Local compilation does not reproduce the host. A failed import can persist disabled functions. Restore the validated prior package when required and read back enabled state.

Invalid cast after acquisition: check scalar contract version before the cast, then compare the exact ordered generic tuple types in CONTRACTS.md. Do not introduce reflection or structural-name matching. All acquisitions must report the single current version, 1. The I/O helper tuple includes UseOwned as its fourth element. An unexpected version is an installation mismatch. Do not add fallback casts.

Unloaded document: Load or SetText before GetText/Save. Dirty reload: choose explicit Load(true) only when edits may be discarded. Failed save: retained dirty text is expected. Storage may have changed, so reconcile before retry. Reentrant mutation: move that mutation outside the read/write callback. No thread safety is implied.

Bounds failure: choose a positive explicit document limit, or reduce content. Count units are UTF-16 chars for documents and bytes for copy/range. Raising a bound is not proof of a platform maximum. Borrowed streams stay open. Callers still dispose what they own. Traversal’s listing arrays retain native allocation behavior.

Native permission/configuration failure: preserve the facility, backend, connected user and exact failing operation. Avoid message-based categorization. Backend rights checks are context specific. Consult the receiving host documentation for available APIs.

Workflow throws after creating storage: retain the caller-recorded iLocation. The Function attempts exact exceptional cleanup only after creation reported success. Inspect that same location after any failure. A creation exception is explicitly uncertain. Do not infer the address from an output that may never arrive, and do not recursively delete an inferred root.

Work and disposal both fail: UseOwned preserves the work exception and appends nested cleanup exceptions to Exception.Data["Silica.CleanupFailures"]. Native transport may omit that diagnostic collection. A disposal-only error is still a failure. Do not replace the helper with nested using blocks when both failures must be retained.
