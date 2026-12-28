# Public contracts

## Caller API

Use the supplied local functions to acquire behavior once per request. They validate the native carrier and return named, statically typed members. Include the matching helper definitions in your Function body. The [first-call walkthrough](../guide/FIRST-CALL.md) provides a complete paste-ready example.

| Helper | You receive | Typical use |
|---|---|---|
| GetSilica() | File, Directory | `native.File.Exists(path)` |
| GetSilicaDocuments() | Typed document factory | `create(limit, read, write)` then `document.Save()` |
| GetSilicaIO() | ReadText, Copy, ReadRange, UseOwned | `io.ReadText(reader, limit)` |
| GetSilicaLocations() | Typed location factory | `create(folder, root, file, directory)` then `location.Path(name)` |
| GetSilicaTraversal() | Typed traversal delegate | Visit a bounded tree using supplied listings and identity |

The shared implementation is [SilicaPayload](../../consumer/acquisition/SilicaPayload.cs) and [SilicaValue](../../consumer/acquisition/SilicaValue.cs), with [root](../../consumer/acquisition/GetSilica.cs), [documents](../../consumer/acquisition/GetSilicaDocuments.cs), [I/O](../../consumer/acquisition/GetSilicaIO.cs), [locations](../../consumer/acquisition/GetSilicaLocations.cs), and [traversal](../../consumer/acquisition/GetSilicaTraversal.cs) adapters. Acquisition performs no storage I/O. Reuse the returned capabilities for repeated calls during their supported request lifetime.

## Native transport reference for library maintainers

The following shapes describe the transport inside the adapter. Application code uses the helpers above. It does not repeat this extraction.

Silica has one current contract version, 2, shared by every acquisition. Each acquisition has its own documented payload shape. There are no supported older shapes or independently versioned groups.

Silica.GetFramework() outputs `oFramework: System.Data.DataSet` and `oContractVersion: System.Int32` (2). Table Framework, column Capabilities contains exactly `Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)>`. Check the scalar before the explicit cast, then call the delegate once to receive the request's File and Directory. The DataSet holds only the delegate, so a REST caller never receives the native objects or their server paths. Native interfaces expose their full retained declarations directly. No name is dispatched or discovered at runtime.

Silica.GetDocumentFactory() outputs oFactory: DataSet and oContractVersion: Int32 (2). Table Factory, column CreateDocument contains `Func<int, Func<int, string>, Action<string>, object>`. Arguments are characterLimit, bounded read and write. The returned object must be cast to `(Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)`.

Silica.GetIOHelpers() outputs oHelpers: DataSet and oContractVersion: Int32 (2). Table Helpers, column BoundedIO contains `(Func<System.IO.TextReader, int, string> ReadText, Func<System.IO.Stream, System.IO.Stream, long, int, long> Copy, Func<System.IO.Stream, long, int, int, byte[]> ReadRange, Action<Func<IDisposable>, Action<IDisposable>> UseOwned)`.

Silica.GetLocationFactory() outputs oFactory: DataSet and oContractVersion: Int32 (2). Table Factory, column CreateLocation contains `Func<ServerFolder, string, IFile, IDirectory, object>` (native Sandbox types). Return shape: `(Func<string, FilePath> Path, Func<string, (Func<System.IO.Stream> OpenRead, Func<bool> Exists)> File, Func<string, (Func<FilePath[]> Files, Func<FilePath[]> Directories)> Directory)`.

Silica.GetTraversal() outputs oTraversal: DataSet and oContractVersion: Int32 (2). Table Traversal, column Visit contains `Action<FilePath, Func<FilePath, string>, Func<FilePath, FilePath[]>, Func<FilePath, FilePath[]>, Func<FilePath, bool>, Action<FilePath>, int, int>`. Arguments are root, identity, directory listing, file listing, inclusion filter, emit callback, maximumDepth and maximumEntries. Use the supplied GetSilicaTraversal helper in application code. The fully qualified transport cast is:

```csharp
var visit = (System.Action<Ice.Customization.Sandbox.FilePath,
    System.Func<Ice.Customization.Sandbox.FilePath, string>,
    System.Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>,
    System.Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>,
    System.Func<Ice.Customization.Sandbox.FilePath, bool>,
    System.Action<Ice.Customization.Sandbox.FilePath>, int, int>)
    oTraversal.Tables["Traversal"].Rows[0]["Visit"];
```

These carriers contain one fixed typed payload per acquisition. They are not serializable behavioral contracts. No delegate, stream or closure is advertised across requests. Acquisition creates no storage resources. The connected user/company context supplies native interfaces. No session cache or service proxy is retained across requests. Separate acquisitions keep groups readable while sharing one version. Local DocumentGroup.Create is a language-only document-group example using that same version marker. It is not a substitute for the native GetFramework acquisition.

## Document behavior

`Create(int characterLimit, Func<int,string> read, Action<string> write)` requires a positive character limit and non-null capabilities. It captures configuration and private text/loaded/dirty/busy state. The reader must enforce that limit while reading. Defensive result validation is additional protection. Limits count UTF-16 code units, not encoded bytes or grapheme clusters. Equality is ordinal. Null text is invalid. Empty text is valid and creates an edit when unloaded.

| Operation | Result and state | Side effects and failures |
|---|---|---|
| Load(discard) | Successful read replaces content and clears dirty | Dirty state rejects unless discard is true; failed or oversized read preserves all previous state |
| GetText() | Returns loaded string | Unloaded throws InvalidOperationException; never performs I/O |
| SetText(text) | Loads supplied text; marks changed/unloaded content dirty | Null/oversized input preserves state; unchanged dirty content remains dirty |
| Save() | Successful write clears dirty | Unloaded is invalid; clean loaded state skips write; failed write preserves edit, but storage outcome may be partial/unknown |
| GetStatus() | Returns an immutable value-tuple snapshot | No I/O or mutable state reference |

Load(true) is explicit reload/discard. Only successful load/save clears dirtiness. Restoring old content does not independently clear dirty. Mutations during a read/write callback throw. Finally releases the guard after both success and failure. Sequential non-reentrant use is supported. This guard does not establish thread safety. Callbacks can observe status but cannot commit another edit during Save.

The factory owns no streams, service proxies or persistent handles. Delegates remain reachable through aliases. A fresh factory invocation owns independent memory. Storage dependencies may still address the same resource. Last successful writer wins under the supplied storage semantics. There are no implied transactions, revision checks, rollback, retries or atomic replacement.

Encoding/BOM/newlines belong to supplied I/O: the native consumer writes UTF-8 without a BOM, reads through native OpenText and preserves the supplied text without newline normalization. FilePath/stream and encoding behavior remain native. InvalidDataException reports a bounded read violation.  ArgumentOutOfRangeException reports invalid configured limits or oversized SetText. Native exceptions propagate through direct capabilities. Function host error transport may preserve less exception detail than an in-process delegate. No stable error code is inferred from messages.

## Bounded I/O

ReadText(reader, characterLimit) borrows the reader, leaves it open, and reads within the positive character limit plus one overflow probe. It returns a string of at most that limit or throws InvalidDataException. It allocates a buffer up to 4096 chars and an output bounded by the chosen limit. It may consume one character past the limit on failure.

Copy(source, destination, byteLimit, bufferSize=65536 locally) borrows both streams, leaves them open, requires byteLimit >= 0 and a positive Int32 bufferSize. The caller selects the working buffer. Allocation is subject to the runtime's array and available-memory constraints. The local 64 KiB default is a tunable working-buffer choice, not a file-size ceiling. Native delegate acquisition takes all four arguments explicitly. Copy returns bytes copied, handles short reads and checks one overflow byte. It allocates a fixed buffer. A bound or write failure can leave a destination prefix. No atomicity, destination truncation, cleanup deletion or automatic retry is promised.

ReadRange(source, offset, count, maximumCount) borrows a seekable stream. Offset/count must be nonnegative. MaximumCount must be positive and count <= maximumCount. It seeks, reads until count/EOF, returns the actual bytes and changes the borrowed stream position. Non-seekable streams throw NotSupportedException. The result allocation is bounded by count.

UseOwned(acquire, work) is available in the native I/O helper tuple. Its exact type is `Action<Func<IDisposable>, Action<IDisposable>>`. It acquires once, rejects a null resource, runs work synchronously, and disposes once. Cast the resource to the concrete known stream/reader type inside work. The acquiring callback runs before a resource is owned. An acquisition failure propagates without retry or guessed cleanup.

If work and disposal both fail, the original work exception propagates. When its diagnostic dictionary permits it, every nested cleanup failure is appended to `Data["Silica.CleanupFailures"]`, a `List<Exception>`, in cleanup order. That is the only key Silica writes. Diagnostic attachment is best-effort: a read-only dictionary or an exception thrown by `Exception.Data` must not replace the primary work failure. Cleanup-only failure propagates as the primary failure. An outer scope can append its own cleanup failure to it. Function exception transport may omit `Exception.Data`: these are in-process diagnostics, not a promised remote error envelope.

The local `WithOwned<TResource,T>` convenience delegates to the same implementation and returns the work result. The Workflow and ReadDocument examples use UseOwned, including nested input/output stream scopes. Check for the single current version, 1, before casting the four-element I/O helper payload. The same expected version applies to every other acquisition.

## Locations and traversal

Locations freeze folder and slash-separated relative prefix values. Empty prefix/root is allowed. File objects require a nonempty relative name. Empty segments, dot/dot-dot, backslashes, colons and control characters are rejected. This is address validation for the composed object, not a replacement for native authorization. Each Path call constructs a new FilePath. Mutation of one returned path cannot redirect the location. OpenRead transfers ownership of its acquired stream to the caller. Exists is a direct native call. Directory listings return native arrays with native allocation behavior.

Traversal visits files at a directory in ordinal identity order, then child directories depth-first in ordinal order. Root depth is zero. MaximumDepth zero visits root files only. Inclusion filters affect emitted files, not descent. MaximumEntries counts examined files and discovered child directories, including filtered-out files. Cycles with repeated identity are skipped. Identity must be stable and uniquely distinguish locations. Use folder plus subpath when roots can differ. Negative depth/nonpositive entry limit is invalid. A callback failure propagates immediately after any prior emissions. Each returned listing is checked against the remaining entry budget before sorting, per-entry identity callbacks, filtering or emission. An oversized listing is rejected as a unit: no entry from that listing is emitted, though earlier accepted listings may already have emitted files. Accepted file and child counts reserve budget using subtraction before addition, avoiding counter overflow. Sorting and pending traversal state are bounded by the accepted entry budget. The root identity check still occurs. Native listing arrays may allocate before Silica sees their lengths. Backend allocation is not bounded by this helper. There is no deferred enumeration escaping the request lifetime and no background work.

## Supported scope

Silica exposes the documented Sandbox interfaces and synchronous capabilities. Use the receiving host documentation for native defaults, exceptions and permissions. A package build does not establish receiving-host execution or another user's rights.

## File workflow and reconciliation

The teaching Workflow takes `iLocation`, a caller-recorded `SilicaSample-` plus exactly 32 lowercase hexadecimal characters. Generate and record a fresh value before calling it. `oLocation` echoes the input on success. It is not the only record of the address. Existing locations are rejected before mutation. Successful execution retains the two sample files for a later ReadDocument call.

If an operation fails after directory creation succeeds, Workflow attempts each exact file deletion and the non-recursive directory deletion independently. It retains the primary exception and appends cleanup failures. If directory creation itself fails, its outcome is uncertain: Workflow does not infer ownership or delete the directory. Use the recorded input for inspection and reconciliation, never blind replay. Foreign content prevents non-recursive directory removal. Strict input anchors reject trailing newlines as well as malformed paths. These are teaching fixture safeguards, not a general storage ownership protocol.
