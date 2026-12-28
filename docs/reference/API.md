# Silica API reference

Silica supplies synchronous, typed capabilities for files, documents, locations, and traversal in Epicor Kinetic software.
All five acquisitions use contract version **1**. Call them through a declared Function-library reference to Silica.

## Start here

Copy the supplied [acquisition helpers](../../consumer/acquisition/) into your consumer Function.
They check the version, carrier structure, exact payload type, and required non-null capabilities.
The [first-call guide](../guide/FIRST-CALL.md) shows a complete consumer.
The [contracts reference](CONTRACTS.md) gives the exact transport casts.

```csharp
// Include the acquisition helper definitions in the same Function body.
var native = GetSilica();
var io = GetSilicaIO();
var path = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData, "reports/example.txt");
string text = null;
io.UseOwned(() => native.File.OpenText(path), resource =>
    text = io.ReadText((System.IO.TextReader)resource, 100000));
```

The example chooses a 100,000-character application limit. It is not a Silica maximum.

## Terms

- **Capability:** typed behavior supplied to a consumer, such as a delegate or a tuple of delegates.
- **Factory:** behavior that creates other behaviors already configured with the values you supply.
- **Closure:** local state captured and held by delegates.
- **Alias:** another reference to the same closures, so changes made through one are seen through the other.
- **Persistence:** storage that is saved and later reloaded.
- **Carrier:** the verified in-process envelope, a one-cell DataSet, that holds a fixed typed payload.
- **Contract version:** the identity of a payload's shape and meaning. All five acquisitions use version 2.
- **Package version:** the release identity of a built artifact. It can change while the contract version stays the same.

## Rules shared by every member

- Acquire and use capabilities within one server request. Do not cache native interfaces or delegates across requests or serialize them through REST.
- Acquisition performs no file I/O. Native operations use the current caller and company context; Silica does not grant storage permissions.
- Native methods forward to the host interface. Host validation, defaults, permissions, exceptions, and storage behavior remain in effect.
- Silica does not translate native exceptions into error codes. Function transport can omit details available to an in-process caller.
- Returned streams, readers, and writers belong to the caller. Dispose each acquired resource. Native interfaces are borrowed; do not dispose the host.
- A failed write, move, copy, or delete does not establish rollback. Inspect the target before repeating an operation with an unknown result.

Native operations below have no extra Silica size limit. Whole-file reads and directory listings allocate their results in memory.
For caller-selected limits, use the I/O and traversal helpers. Available memory, backend limits, and native permissions still apply.
Native methods do not gain atomicity, retry, cancellation, or thread-safety guarantees from Silica.
For omitted native optional arguments, use the receiving host's documented defaults. Supply explicit arguments when the choice matters.

The shared rules apply to every native overload and returned native type below.
Member-specific rules for Silica's own delegates follow their signatures.

## Acquisitions

Each acquisition has **no input parameters**. Each returns `oContractVersion: Int32`, always `2`, and the DataSet listed below.
Each DataSet contains one table, one object column, and one row. Its cell holds a typed tuple or delegate, not serializable data.
The carrier is an ordinary managed object; it does not own the native host or extend the request lifetime.
Host Function-call failures propagate. The supplied helpers throw `InvalidOperationException` for an invalid version, carrier, type, or null capability.

| Function | DataSet output and cell | Payload and purpose | Consumer helper |
|---|---|---|---|
| `GetFramework()` | `oFramework`, `Framework.Capabilities` | `Func<(IFile File, IDirectory Directory)>`; call once for native file and directory operations. The DataSet never holds the native objects, so no server path reaches a REST caller | `GetSilica()` |
| `GetDocumentFactory()` | `oFactory`, `Factory.CreateDocument` | `Func<int, Func<int,string>, Action<string>, object>`; creates a document operation tuple | `GetSilicaDocuments()` |
| `GetIOHelpers()` | `oHelpers`, `Helpers.BoundedIO` | Tuple of `ReadText`, `Copy`, `ReadRange`, and `UseOwned` delegates | `GetSilicaIO()` |
| `GetLocationFactory()` | `oFactory`, `Factory.CreateLocation` | `Func<ServerFolder,string,IFile,IDirectory,object>`; creates a location operation tuple | `GetSilicaLocations()` |
| `GetTraversal()` | `oTraversal`, `Traversal.Visit` | Typed `Visit` action for `FilePath` trees | `GetSilicaTraversal()` |

`GetFramework().File` and `.Directory` below refer to the named payload members returned by `GetSilica()`, not DataSet properties.
The document and location helpers cast the factories' boxed results and return named tuples.
The factories and tuples are described next; none is an additional Function endpoint.

## Document factory and document tuple

### CreateDocument

```csharp
(Action<bool> Load, Func<string> GetText, Action<string> SetText,
 Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)
    create(int characterLimit, Func<int, string> read, Action<string> write)
```

Obtain `create` from `GetSilicaDocuments()`. Calling it creates independent text, loaded, dirty, and callback-guard state.
It does not call `read` or `write` at creation.

| Parameter | Meaning |
|---|---|
| `characterLimit` | Positive maximum number of UTF-16 code units, not bytes or displayed characters |
| `read` | Receives that limit; must enforce it while reading and return a non-null string |
| `write` | Receives the entire string on Save; chooses storage, encoding, and write behavior |

Returns the five-member tuple above. A nonpositive limit throws `ArgumentOutOfRangeException`; null callbacks throw `ArgumentNullException`.
The factory owns no stream or persistent handle. Callbacks own any resources they acquire.
Aliases of one tuple share its state. Separate calls create independent memory, even if their callbacks use the same storage.
Use each document sequentially. The reentry guard is not a lock and does not make concurrent access safe.

### Load(bool discard)

Reads through the supplied callback and replaces the text. Returns no value.
`discard=false` refuses to discard pending edits; `discard=true` permits reload over dirty content.
Success sets `Loaded=true` and `Dirty=false`.
Dirty content with `discard=false`, or mutation during a storage callback, throws `InvalidOperationException`.
A null or oversized callback result throws `InvalidDataException`. Reader failures propagate.
Any failed load preserves the preceding text and flags. The guard is released even when reading fails.
The document retains the returned string, not the reader or a stream.

### GetText()

Takes no parameters and returns the current `string` without I/O.
Throws `InvalidOperationException` if content has never been loaded or set.
The string fits the configured character limit and is immutable; reading it does not change document state.
It can be read during a storage callback if the document is already loaded.

### SetText(string value)

Replaces the in-memory text, sets `Loaded=true`, and returns no value. It performs no storage I/O.
`value` must be non-null and fit `characterLimit`; empty text is valid.
Null throws `ArgumentNullException`; oversized text throws `ArgumentOutOfRangeException`.
Calling during a storage callback throws `InvalidOperationException`. These failures preserve state.
Ordinally different text, or any first value, sets `Dirty=true`. Setting the same value does not clear existing dirtiness.
Restoring an earlier value also does not clear dirtiness. The document retains the immutable string.

### Save()

Takes no parameters and returns no value. Calls `write(text)` only when loaded content is dirty.
Successful writing clears `Dirty`; a clean loaded document skips the callback.
An unloaded document or mutation during a callback throws `InvalidOperationException`.
Writer failures propagate and preserve the in-memory edit and dirty flag. Storage may already have changed.
No transaction, revision check, retry, or atomic replacement is supplied. Inspect storage before retrying an uncertain write.
The guard is released after success or failure. No resource ownership transfers to the document.

### GetStatus(), Loaded, and Dirty

`GetStatus()` takes no parameters, performs no I/O, and returns `(bool Loaded, bool Dirty)`.
`Loaded` means text has been successfully loaded or set. `Dirty` means it has edits not cleared by successful load or save.
Initially both are false. Reading status has no document-state precondition and may occur during callbacks.
The returned tuple is a value snapshot; changing a copy cannot change the document. It owns no resources.

```csharp
var create = GetSilicaDocuments();
string stored = "initial";
var document = create(1000, limit => stored, value => stored = value);
document.Load(false);
document.SetText(document.GetText() + " updated");
document.Save();
var status = document.GetStatus(); // Loaded=true, Dirty=false
```

This in-memory reader always returns a small fixed string. A file reader must enforce the limit during I/O.

## I/O helper tuple

The members returned by `GetSilicaIO()` are synchronous delegates.
They propagate reader, stream, callback, and allocation failures without converting them to status values.

### ReadText(TextReader reader, int characterLimit) → string

Reads from the reader's current position to the end, up to a positive UTF-16 code-unit limit.
`reader` is borrowed and left open. Its position advances; an overflow failure may consume one extra character.
Returns the collected text, including an empty string at EOF. It does not normalize newlines.
Null reader throws `ArgumentNullException`; nonpositive limit throws `ArgumentOutOfRangeException`.
Content beyond the limit throws `InvalidDataException`.
The working buffer contains at most 4096 characters; collected output is bounded by the caller's limit.
Encoding and BOM handling belong to the supplied reader.

### Copy(Stream source, Stream destination, long byteLimit, int bufferSize) → long

Copies from the current source position to the current destination position and returns bytes copied.
`byteLimit` is a nonnegative maximum. `bufferSize` is a positive working-buffer size in bytes.
The acquired delegate requires all four arguments; the local C# convenience method defaults the buffer to 65,536 bytes.
That default is a working-memory choice, not a file-size limit.
Null streams throw `ArgumentNullException`; invalid limits throw `ArgumentOutOfRangeException`.
Both streams are borrowed and left open. Short reads are handled. At the limit, one extra source byte is probed.
An extra byte throws `InvalidDataException`, including when `byteLimit=0` and the source is not empty.
Overflow or write failure may leave a destination prefix. Copy does not truncate, rewind, flush, delete, or roll back the destination.
The buffer allocation is `bufferSize`; runtime array and memory limits apply.

### ReadRange(Stream source, long offset, int count, int maximumCount) → byte[]

Seeks to absolute byte `offset` from the beginning and reads up to `count` bytes or EOF.
`offset` and `count` must be nonnegative. `maximumCount` must be positive, and `count` must not exceed it.
Returns a new array containing only bytes actually read; EOF or zero count can return an empty array.
Null source throws `ArgumentNullException`. Invalid numeric arguments throw `ArgumentOutOfRangeException`.
A non-seekable source throws `NotSupportedException`. Seek and read failures propagate.
The borrowed stream stays open, but its position changes, including a seek when count is zero.
The initial result allocation is `count` bytes. The caller owns the returned managed array.

### UseOwned(Func<IDisposable> acquire, Action<IDisposable> work) → void

Calls `acquire` once, passes its resource to synchronous `work`, and disposes it once after work finishes or throws.
Both callbacks must be non-null, or `ArgumentNullException` is thrown.
A null acquisition result throws `InvalidOperationException`. Acquisition failures propagate before ownership starts.
Do not return a borrowed resource from `acquire`; this helper will dispose it.

If only disposal fails, that exception propagates. If work and disposal both fail, the original work exception remains primary.
When possible, cleanup failures are appended in order to `Exception.Data["Silica.CleanupFailures"]` as `List<Exception>`. That is the only key Silica writes.
Diagnostic attachment is best-effort; a read-only or failing Data dictionary does not replace the primary exception.
Function transport need not retain this in-process dictionary. Nested scopes can append further cleanup failures.
The helper does not retry callbacks or limit their work. Do not use the resource after the owned scope ends.

```csharp
var io = GetSilicaIO();
using (var source = new System.IO.MemoryStream(new byte[] { 1, 2, 3 }))
using (var destination = new System.IO.MemoryStream())
{
    long copied = io.Copy(source, destination, 3, 4096);
    byte[] middle = io.ReadRange(source, 1, 1, 1); // { 2 }
}
```

## Location factory and location tuples

### CreateLocation

```csharp
(Func<string, FilePath> Path,
 Func<string, (Func<Stream> OpenRead, Func<bool> Exists)> File,
 Func<string, (Func<FilePath[]> Files, Func<FilePath[]> Directories)> Directory)
    create(ServerFolder folder, string prefix, IFile file, IDirectory directory)
```

Obtain `create` from `GetSilicaLocations()`. `folder` selects the native storage root; `prefix` is a slash-separated relative directory.
`file` and `directory` are borrowed native interfaces, normally from `GetSilica()`.
Returns the named operation tuple without storage I/O. Captured folder and prefix values do not change when a returned FilePath is modified.
Null interfaces or prefix throw `ArgumentNullException`. An invalid prefix throws `ArgumentException`.
No product length cap is added. Native path, permission, and allocation rules still apply when an operation runs.
Retain the location only for its originating request; it borrows its interfaces and owns no persistent handle.

### Relative-name rules

Prefix and relative names reject backslashes, colons, control characters, empty segments, `.` segments, and `..` segments.
Use `reports/2026`, not absolute paths or leading/trailing slashes.
An empty prefix is allowed. `Path` and `Directory` accept an empty relative name to address the location root; `File` does not.
Null names throw `ArgumentNullException`; other invalid names throw `ArgumentException`.
These rules validate addresses. They do not replace authorization or establish a storage security boundary.

### Path(string relative) → FilePath

Combines the captured prefix and `relative` with `/`, then returns a new mutable `FilePath(folder, combined)`.
Uses the relative-name rules above, with empty input allowed. It performs no storage I/O.
Native FilePath construction errors propagate. The returned object belongs to the caller; changing it cannot redirect the captured location.

### File(string relative) → (OpenRead, Exists)

Validates a nonempty relative file name and returns two parameterless delegates without I/O.
Each invocation constructs a fresh path from the captured values. The tuple owns no open resource and shares the request lifetime.

| Member | Result and behavior | Errors, limits, and ownership |
|---|---|---|
| `OpenRead()` | `Stream`; calls native `IFile.OpenRead` at the file address | Native errors propagate. No Silica read limit. Caller must dispose the returned stream. |
| `Exists()` | `bool`; calls native `IFile.Exists` | Native rules apply. Does not reserve the file or guarantee a later open. No resource transfers. |

### Directory(string relative) → (Files, Directories)

Validates a relative directory name, including empty for the root, and returns two parameterless delegates without I/O.
Each invocation constructs a fresh path. The tuple owns no open resource and shares the request lifetime.

| Member | Result and behavior | Errors, limits, and ownership |
|---|---|---|
| `Files()` | `FilePath[]`; calls native `IDirectory.GetFiles` | Native listing errors propagate. The whole native array is allocated before return; no Silica entry limit. Caller receives the array. |
| `Directories()` | `FilePath[]`; calls native `IDirectory.GetDirectories` | Same listing and allocation rules; returns directory addresses rather than files. |

```csharp
var native = GetSilica();
var create = GetSilicaLocations();
var location = create(Ice.Customization.Sandbox.ServerFolder.CompanyData,
    "reports", native.File, native.Directory);
var file = location.File("example.txt");
bool exists = file.Exists();
// A later OpenRead may still fail if the file or permissions change.
```

## Traversal delegate

```csharp
void visit(FilePath root, Func<FilePath, string> identity,
    Func<FilePath, FilePath[]> directories, Func<FilePath, FilePath[]> files,
    Func<FilePath, bool> include, Action<FilePath> emit,
    int maximumDepth, int maximumEntries)
```

Obtain `visit` from `GetSilicaTraversal()`. It runs synchronously and returns no value.

| Parameter | Meaning |
|---|---|
| `root` | Starting directory, at depth zero; passed to identity and listing callbacks |
| `identity` | Stable key uniquely identifying an address; use folder plus subpath when roots may differ |
| `directories` | Returns a non-null array of child directory addresses |
| `files` | Returns a non-null array of file addresses at a directory |
| `include` | Decides whether to emit each file; does not control descent |
| `emit` | Receives each included file; earlier emissions remain if a later operation fails |
| `maximumDepth` | Nonnegative depth; zero lists root files only |
| `maximumEntries` | Positive budget for examined files and discovered child directories, including filtered files |

For each directory, files are ordered by ordinal identity and emitted first. Child directories follow depth-first in ordinal identity order.
Repeated directory identities are skipped to avoid cycles. Child entries still consume budget when discovered.
The root itself does not consume an entry. Supply callbacks that accept the root and produce valid addresses and stable keys.

Invalid numeric limits throw `ArgumentOutOfRangeException`; null callbacks throw `ArgumentNullException`.
An oversized listing throws `InvalidOperationException` before sorting, per-entry identity calls, filtering, or emission from that listing.
Previously accepted listings may already have emitted files. Callback exceptions propagate immediately.
Listings must not be null; there is no null-list fallback.

Accepted listings reserve the remaining budget before counters are added. Sorting and pending traversal state stay within that accepted budget.
Native listing allocation occurs before this check, so the helper cannot bound backend allocation.
Callbacks and native interfaces are borrowed, no resources are disposed, and no lazy enumeration or background work escapes the call.

```csharp
var native = GetSilica();
var visit = GetSilicaTraversal();
var root = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData, "reports");
var found = new System.Collections.Generic.List<string>();
visit(root, p => p.Folder.ToString() + ":" + p.Subpath,
    p => native.Directory.GetDirectories(p), p => native.Directory.GetFiles(p),
    p => p.Subpath.EndsWith(".txt", StringComparison.Ordinal),
    p => found.Add(p.Subpath), 2, 1000);
```

Depth 2 and 1,000 entries are example caller choices, not fixed Silica limits.

## Native FilePath

`Ice.Customization.Sandbox.FilePath` identifies a native `ServerFolder` plus a subpath.
It is mutable address data, not an open file. Native constructors and methods do not acquire a stream.
The caller owns each constructed address. Native validation exceptions propagate; Silica adds no validation to direct FilePath use.
The stricter location rules apply only when using the location factory.

| Member | Parameters and behavior | Return |
|---|---|---|
| `FilePath(ServerFolder folder)` | Selects the native folder root | New FilePath |
| `FilePath(ServerFolder folder, string subpath)` | Selects a folder and relative native subpath | New FilePath |
| `FilePath(FilePath path, string subpath)` | Builds an address relative to `path` using `subpath` | New FilePath |
| `FilePath(FilePath path, string[] subpaths)` | Builds an address from `path` and supplied path parts | New FilePath |
| `Folder { get; }` | No parameters; reads the selected folder | `ServerFolder` value |
| `Parent { get; }` | No parameters; asks the host for the parent address | `FilePath`; use native root behavior when already at a root |
| `Subpath { get; set; }` | Getter reads the path text; setter receives the replacement `string` | Getter: string; setter: void |
| `Combine(string subpath)` | Adds a path part to this mutable address | void |
| `Combine(string[] subpaths)` | Adds the supplied path parts to this mutable address | void |
| `ToString()` | No parameters; formats the native address | string; not a persistence or canonical-identity format supplied by Silica |

Properties include their listed getter and setter operations; call them through ordinary C# property syntax.
Native path length, null handling, normalization, and root-parent behavior are controlled by the receiving host.
Do not use `ToString()` as a substitute for the stable identity callback required by traversal.

```csharp
var address = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData, "reports");
address.Combine("example.txt");
string relativeName = address.Subpath;
```

## ServerFolder

`Ice.Customization.Sandbox.ServerFolder` is an enum used to select the native storage root.
These named values take no parameters, own no resource, and do not themselves perform I/O or check access.
Pass the named value rather than assuming a numeric representation.

| Value | Selected storage root | Availability |
|---|---|---|
| `UserData` | User-data storage | All listed targets |
| `CompanyData` | Company-data storage | All listed targets |
| `FileShare` | Configured file-share storage | 5.1.100 and 5.2.100 target profiles |
| `Ftp` | Configured FTP storage | 5.1.100 and 5.2.100 target profiles |

Folder configuration and rights belong to the receiving host. Selecting a value does not create a backend or grant access.
See [compatibility](COMPATIBILITY.md) for the package-to-target mapping. Do not use absent values in the 4.3.200 target.

## Native IFile

`GetSilica().File` is the borrowed `Ice.Customization.Sandbox.IFile` interface.
The shared native error, limit, and ownership rules apply to **every overload** below.
All paths are `FilePath`. Text encoding without an explicit `Encoding` argument is the host default.
Use an explicit encoding when byte format matters. Native line-ending and BOM behavior are not changed by Silica.

### Read and open operations

| Member | Parameters and behavior | Return and ownership |
|---|---|---|
| `Exists(FilePath path)` | Checks the addressed file | bool; no resource; not a guarantee that a later open succeeds |
| `OpenRead(FilePath path)` | Opens the addressed file for reading | `FileStream`; caller disposes |
| `OpenText(FilePath path)` | Opens a text reader using native encoding behavior | `StreamReader`; caller disposes |
| `OpenWrite(FilePath path)` | Opens the addressed file for writing using native open behavior | `FileStream`; caller disposes; do not assume this truncates existing content |
| `Open(FilePath path, FileMode mode)` | Opens using the requested create/open/truncate mode and native access/share defaults | `FileStream`; caller disposes |
| `Open(FilePath path, FileMode mode, FileAccess access)` | Adds explicit read/write access | `FileStream`; caller disposes |
| `Open(FilePath path, FileMode mode, FileAccess access, FileShare share)` | Adds explicit sharing permissions for other opens | `FileStream`; caller disposes |
| `ReadAllBytes(FilePath path)` | Reads the whole file as bytes | `byte[]`; caller receives the managed array, not an open stream |
| `ReadAllText(FilePath path)` | Reads the whole file using native text defaults | string; no open resource transfers |
| `ReadAllText(FilePath path, Encoding encoding)` | Reads the whole file with the supplied text encoding | string; no open resource transfers |
| `ReadAllLines(FilePath path)` | Reads file lines using native text defaults | `string[]`; no open resource transfers |
| `ReadAllLines(FilePath path, Encoding encoding)` | Reads file lines with the supplied encoding | `string[]`; no open resource transfers |

Whole-file methods are not bounded by Silica. For large or externally supplied content, open a stream or reader and choose an I/O helper limit.
No `Exists` result suppresses an open error or reserves an address.

### Create, write, and append operations

| Member | Parameters and behavior | Return and ownership |
|---|---|---|
| `Create(FilePath path)` | Creates the file using native creation behavior | `FileStream`; caller disposes |
| `Create(FilePath path, int bufferSize)` | Creates with the requested byte buffer size; native validation applies | `FileStream`; caller disposes |
| `CreateText(FilePath path)` | Creates a text writer at the address | `StreamWriter`; caller disposes |
| `AppendText(FilePath path)` | Opens a text writer for appending | `StreamWriter`; caller disposes |
| `WriteAllBytes(FilePath path, byte[] bytes)` | Writes the supplied complete byte content | void; no open resource transfers |
| `WriteAllText(FilePath path, string contents)` | Writes supplied text using native encoding defaults | void; no open resource transfers |
| `WriteAllText(FilePath path, string contents, Encoding encoding)` | Writes supplied text with explicit encoding | void; no open resource transfers |
| `WriteAllLines(FilePath path, string[] contents)` | Writes supplied lines using native encoding defaults | void; no open resource transfers |
| `WriteAllLines(FilePath path, string[] contents, Encoding encoding)` | Writes supplied lines with explicit encoding | void; no open resource transfers |
| `WriteAllLines(FilePath path, IEnumerable<string> contents)` | Enumerates and writes supplied lines | void; input enumeration is consumed by the native operation |
| `WriteAllLines(FilePath path, IEnumerable<string> contents, Encoding encoding)` | Enumerates and writes lines with explicit encoding | void; no open resource transfers |
| `AppendAllText(FilePath path, string contents)` | Appends supplied text using native encoding defaults | void; no open resource transfers |
| `AppendAllText(FilePath path, string contents, Encoding encoding)` | Appends supplied text with explicit encoding | void; no open resource transfers |
| `AppendAllLines(FilePath path, IEnumerable<string> contents)` | Enumerates and appends lines using native encoding defaults | void; no open resource transfers |
| `AppendAllLines(FilePath path, IEnumerable<string> contents, Encoding encoding)` | Enumerates and appends lines with explicit encoding | void; no open resource transfers |

These calls can change storage. Native errors and input-enumeration failures propagate; failure can leave partial content.
Silica adds no size cap, rollback, or automatic retry. Keep borrowed input arrays and enumerables stable during the call.
Disposing returned writers completes their normal flush/cleanup; disposal can itself fail.

### Copy, move, delete, and rights

| Member | Parameters and behavior | Return |
|---|---|---|
| `Copy(FilePath sourcePath, FilePath destinationPath)` | Copies from source to destination using native overwrite defaults | void |
| `Copy(FilePath sourcePath, FilePath destinationPath, bool overwrite)` | Copies with explicit permission to replace an existing destination | void |
| `Move(FilePath sourcePath, FilePath destinationPath)` | Moves from source to destination using native overwrite defaults | void |
| `Move(FilePath sourcePath, FilePath destinationPath, bool overwrite)` | Moves with explicit permission to replace an existing destination | void |
| `Delete(FilePath path)` | Deletes the addressed file using native missing-file and permission rules | void |
| `GetFolderAccessRights(ServerFolder serverFolder)` | Queries native file access rights for the selected folder | `(bool, bool)` native rights tuple |

These operations transfer no open resource. Copy/move/delete failures propagate and may require checking both addresses before retry.
The two-boolean rights result retains the receiving host's tuple meaning and order; Silica does not rename or reinterpret its fields.
Use the receiving host's `IFile.GetFolderAccessRights` contract when consuming this raw tuple.
Rights inspection is not an authorization token and does not bypass permission checks on later operations.

```csharp
var native = GetSilica();
var path = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData, "reports/example.txt");
// Changes storage; run only for an address your application is allowed to replace.
native.File.WriteAllText(path, "example", new System.Text.UTF8Encoding(false));
string text = native.File.ReadAllText(path, System.Text.Encoding.UTF8);
```

## Native IDirectory

`GetSilica().Directory` is the borrowed `Ice.Customization.Sandbox.IDirectory` interface.
The shared native error, limit, and ownership rules apply to **every overload** below.

| Member | Parameters and behavior | Return |
|---|---|---|
| `CreateDirectory(FilePath path)` | Creates the addressed directory using native creation rules | void |
| `Delete(FilePath path)` | Deletes with native recursion defaults | void |
| `Delete(FilePath path, bool recursive)` | Explicitly selects whether deletion includes child content | void |
| `Exists(FilePath path)` | Checks the addressed directory | bool; does not reserve it or promise a later operation succeeds |
| `GetDirectories(FilePath path)` | Lists child directory addresses using native defaults | `FilePath[]` |
| `GetDirectories(FilePath path, string searchPattern)` | Lists directories matching the native search pattern | `FilePath[]` |
| `GetDirectories(FilePath path, string searchPattern, SearchOption searchOption)` | Adds explicit top-directory-only or all-directories search | `FilePath[]` |
| `GetFiles(FilePath path)` | Lists file addresses using native defaults | `FilePath[]` |
| `GetFiles(FilePath path, string searchPattern)` | Lists files matching the native search pattern | `FilePath[]` |
| `GetFiles(FilePath path, string searchPattern, SearchOption searchOption)` | Adds explicit top-directory-only or all-directories search | `FilePath[]` |
| `GetFolderAccessRights(ServerFolder serverFolder)` | Queries native directory access rights for the selected folder | `(bool, bool)` native rights tuple |

`searchPattern` uses the receiving host's matching rules; it is not a Silica regular expression.
List ordering is native; use traversal for its documented ordinal order.
Each listing returns a fully allocated array. Silica adds no paging or entry cap to these native methods.
The caller receives the array and mutable path objects, not open directory handles.
The rights tuple keeps the host's meaning and order; use its `IDirectory.GetFolderAccessRights` contract rather than assuming file rights are identical.
All native failures propagate. Deletion may change storage before a failure; explicit `recursive=false` is appropriate when foreign child content must prevent removal.

```csharp
var native = GetSilica();
var root = new Ice.Customization.Sandbox.FilePath(
    Ice.Customization.Sandbox.ServerFolder.CompanyData, "reports");
var paths = native.Directory.GetFiles(root, "*.txt", System.IO.SearchOption.TopDirectoryOnly);
```

## Framework result types

`Stream`, `FileStream`, `TextReader`, `StreamReader`, and `StreamWriter` retain their .NET APIs and the native backend's capabilities.
Check stream capabilities before seeking or writing. Disposing a reader or writer normally also closes its underlying stream unless configured otherwise.
Silica's borrowed I/O helpers leave them open; native open methods transfer ownership to the caller.
Strings, arrays, bools, numeric results, and value tuples are ordinary managed values. No disposal is needed for those values.
`DataSet` is only the acquisition carrier. Use the helpers instead of treating its object cell as a REST response.

For exact native transport shapes, see [contracts](CONTRACTS.md).
For complete storage examples, see [file workflows](../guide/FILES.md).

Epicor is a trademark or registered trademark of Epicor Software Corporation registered in the United States and other countries. Kinetic is a brand of Epicor Software Corporation. Simia is independent and not affiliated with Epicor.
