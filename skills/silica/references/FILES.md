# 3. Save and reopen a real document

You have already made a native call and created a document in memory. Now the read/write delegates will use Sandbox CompanyData. The document state rules remain the same. The storage implementation changes.

This page creates one fresh synthetic directory containing document.txt and copy.txt. Use an authorized development target with configured CompanyData. Record the address before running anything so a failed call cannot hide where it was working.

## Step 1: choose and record the address

Choose a fresh value consisting of SilicaSample- followed by 32 lowercase hexadecimal characters. For example, in PowerShell:

```text
$location = 'SilicaSample-' + [guid]::NewGuid().ToString('N')
$location
```

Record the printed value in your test notes. Use that exact value for every call in this walkthrough. Do not reuse a directory from an earlier attempt.

## Step 2: create the Workflow Function

In your calling library, with its declared Silica reference, create a custom-code Function named Workflow:

| Direction | Argument | Type |
|---|---|---|
| Input | iLocation | System.String |
| Output | oLocation | System.String |
| Output | oCopiedBytes | System.Int64 |
| Output | oFileCount | System.Int32 |
| Output | oSuccess | System.Boolean |

Paste the [complete Workflow body](../resources/consumer/functions/Workflow.cs), including its acquisition helpers. The application portion is below. It is longer because it includes real ownership and failure cleanup. Before pasting it, notice the three parts:

1. Acquire the native file/directory capabilities, document factory and I/O helpers. The shared helpers validate contract 2 before returning typed capabilities.
2. Build a document whose reader opens the file within UseOwned and applies ReadText's character limit. Save, reload, copy and inspect the result.
3. On failure after confirmed creation, attempt exact cleanup while preserving the primary exception. On success, retain the sample for the separate read in the next step.

```csharp
// The caller records iLocation before execution; failed calls never hide their reconciliation address.
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply a fresh recorded synthetic location.");
var native = GetSilica();
var create = GetSilicaDocuments();
var helpers = GetSilicaIO();
oLocation = iLocation;
var folder = new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, oLocation);
if (native.Directory.Exists(folder)) throw new InvalidOperationException("Sample location already exists.");
bool created = false;
try
{
    native.Directory.CreateDirectory(folder);
    created = true;
    var path = new Ice.Customization.Sandbox.FilePath(folder, "document.txt");
    Func<int, string> read = limit =>
    {
        string result = null;
        helpers.UseOwned(() => native.File.OpenText(path), resource => result = helpers.ReadText((System.IO.TextReader)resource, limit));
        return result;
    };
    Action<string> write = text => native.File.WriteAllText(path, text, new System.Text.UTF8Encoding(false));
    var document = create(1024, read, write);
    document.SetText("Silica synthetic document");
    document.Save();
    document.Load(false);
    if (document.GetText() != "Silica synthetic document" || document.GetStatus().Dirty) throw new InvalidOperationException("Document verification failed.");
    var copyPath = new Ice.Customization.Sandbox.FilePath(folder, "copy.txt");
    helpers.UseOwned(() => native.File.OpenRead(path), input =>
    {
        helpers.UseOwned(() => native.File.Create(copyPath), output => oCopiedBytes = helpers.Copy((System.IO.Stream)input, (System.IO.Stream)output, 4096, 256));
    });
    helpers.UseOwned(() => native.File.OpenRead(copyPath), input =>
    {
        if (helpers.ReadRange((System.IO.Stream)input, 0, 6, 64).Length != 6) throw new InvalidOperationException("Range verification failed.");
    });
    oFileCount = native.Directory.GetFiles(folder).Length;
    if (oFileCount != 2) throw new InvalidOperationException("Sample listing verification failed.");
    oSuccess = true;
}
catch (Exception primary)
{
    // Exception.Data is virtual and may be read-only or throw. Diagnostics must
    // never replace the primary exception, so a failed annotation is skipped.
    List<Exception> cleanupFailures = null;
    try
    {
        var diagnostics = primary.Data;
        diagnostics["Silica.Location"] = iLocation;
        if (created)
        {
            cleanupFailures = diagnostics["Silica.CleanupFailures"] as List<Exception>;
            if (cleanupFailures == null)
            {
                cleanupFailures = new List<Exception>();
                diagnostics["Silica.CleanupFailures"] = cleanupFailures;
            }
        }
    }
    catch (Exception)
    {
        // Keep the primary failure when its diagnostic carrier is unavailable.
    }
    // Never remove a pre-existing directory or guess ownership after an ambiguous CreateDirectory failure.
    if (created)
    {
        Action<Action> attempt = cleanup =>
        {
            try
            {
                cleanup();
            }
            catch (Exception failure)
            {
                if (cleanupFailures != null) cleanupFailures.Add(failure);
            }
        };
        attempt(() => native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "document.txt")));
        attempt(() => native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "copy.txt")));
        attempt(() => native.Directory.Delete(folder, false));
    }
    throw;
}
```

Run Workflow once with the recorded iLocation. Expect oSuccess = True, oCopiedBytes = 25, oFileCount = 2, and oLocation equal to your recorded input.

UseOwned matters in this body: it owns each opened stream/reader for the operation and disposes it afterward. If both work and disposal fail, it preserves the work error and retains cleanup diagnostics in process. Copy itself borrows its two streams and does not dispose them.

## Step 3: read it in a separate request

Create ReadDocument with input iLocation: System.String and output oText: System.String. Use the complete listing linked below. Its application portion is:

```csharp
// Read only the exact synthetic location returned by Workflow; do not infer another resource root.
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply the exact sample location.");
var native = GetSilica();
var helpers = GetSilicaIO();
var path = new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, iLocation + "/document.txt");
helpers.UseOwned(() => native.File.OpenText(path), resource => oText = helpers.ReadText((System.IO.TextReader)resource, 1024));
```

Call ReadDocument after Workflow has returned, with the same address. Expect `Silica synthetic document`. This separate request reads persisted storage. It does not reuse a document closure from the previous request.

## Step 4: remove the sample

Create Cleanup with input iLocation: System.String and output oRemoved: System.Boolean:

```csharp
// Cleanup is non-recursive and names only the two sample files; foreign content prevents directory deletion.
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply the exact sample location.");
var native = GetSilica();
var folder = new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, iLocation);
native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "document.txt"));
native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "copy.txt"));
native.Directory.Delete(folder, false);
oRemoved = !native.Directory.Exists(folder);
```

Call it with your recorded address. Expect True. It deletes only the two named sample files and then removes the directory non-recursively. Unexpected foreign content prevents directory removal.

## Step 5: independently check absence

Create SampleStatus with input iLocation: System.String and output oExists: System.Boolean:

```csharp
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply the exact sample location.");
var native = GetSilica();
oExists = native.Directory.Exists(new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, iLocation));
```

Call SampleStatus separately after Cleanup. Expect False. This is stronger than assuming a cleanup call must have worked because it returned.

## If a call fails

Keep the recorded address. A failure after confirmed creation triggers best-effort exact cleanup, but cleanup can also fail. A failure during directory creation has an uncertain outcome, so the Function does not guess ownership and delete. Inspect the recorded location before replaying a mutation. The exception's in-process diagnostic data may not survive remote transport. Your recorded input is the reliable reconciliation address.

The workflow acquires behavior and injects native I/O. It changes and saves document state. A later request reads the saved document. Cleanup removes only the owned fixture. Use the [contracts reference](CONTRACTS.md) for exact limits and the [course](../resources/docs/lessons/README.md) to study the language technique in smaller steps.

## Complete bodies to paste

The excerpts above focus on your application logic. Each complete listing below includes the matching local acquisition helpers. Paste the entire listing into the corresponding Function, with the signature shown above. These are the maintained native-qualified consumer bodies, not separately rewritten examples.

- [Workflow](../resources/consumer/functions/Workflow.cs)
- [ReadDocument](../resources/consumer/functions/ReadDocument.cs)
- [Cleanup](../resources/consumer/functions/Cleanup.cs)
- [SampleStatus](../resources/consumer/functions/SampleStatus.cs)
