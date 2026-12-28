# 2. Build a document without touching disk

The first example returned native file/directory capabilities. This one returns a factory: a delegate that can create a document with its own text and state. You supply the read and write behavior. Silica supplies the rules for loading, editing, saving and preserving edits after failure.

We will use a string variable as storage so you can see the difference between the document's memory and its backing storage. This example does not create any files, and its data disappears when the request finishes.

## Step 1: create the teaching Function

In the calling library you prepared on the [first page](FIRST-CALL.md), create another custom-code Function named TryDocument. It needs the same declared reference to Silica, no inputs, and these outputs:

| Direction | Argument | Type |
|---|---|---|
| Output | oText | System.String |
| Output | oDirtyBeforeSave | System.Boolean |
| Output | oDirtyAfterSave | System.Boolean |

Paste the [complete TryDocument body](../assets/MemoryDocument.cs), including its local acquisition helpers. Its application code is shown below. The factory adapter returns a typed document, so neither acquisition nor document creation needs a cast here.

```csharp
var create = GetSilicaDocuments();
string stored = "Original";
Func<int, string> read = limit =>
{
    if (stored.Length > limit) throw new InvalidOperationException("Example storage exceeds the document limit.");
    return stored;
};
Action<string> write = text => stored = text;
var document = create(1024, read, write);
document.Load(false);
document.SetText("Edited");
oDirtyBeforeSave = document.GetStatus().Dirty;
document.Save();
oText = stored;
oDirtyAfterSave = document.GetStatus().Dirty;
```

## Step 2: run it

Expect oText = Edited, oDirtyBeforeSave = True, and oDirtyAfterSave = False.

Here is the execution in order:

| Moment | Document text | stored variable | Dirty? |
|---|---|---|---|
| Immediately after create | Unloaded | Original | False |
| After Load(false) | Original | Original | False |
| After SetText("Edited") | Edited | Original | True |
| After Save() | Edited | Edited | False |

Creating the document does not read or write anything. Load invokes your read delegate. SetText changes only the document's private state. Save invokes your write delegate, and only a successful write clears Dirty.

## What is a delegate here?

`Func<int, string>` means “a callable value that accepts an int and returns a string.” Here the int is the character limit. `Action<string>` means “a callable value that accepts a string and returns no value.” Here it writes the new text.

The `create` delegate accepts a limit, a reader and a writer. Its result contains five delegates. You can call them by the readable tuple names Load, GetText, SetText, Save and GetStatus. Each document gets independent text/loaded/dirty state. The factory call does not create a C# class definition. It creates behavior with captured state.

## Try an edit without saving

Temporarily remove only the `document.Save();` line. Run again. The document is dirty, but oText is still Original because oText reads the storage variable. Editing and persisting are deliberately separate operations.

Restore Save before continuing. Keep the supplied acquisition helper intact: it checks the native boundary for you.

## What happens when a dependency fails?

If read throws, Load leaves the previous document state alone. If write throws, Save preserves the pending edit and Dirty stays True. A real backend might have partly written before throwing. Keeping the edit is not a promise of storage rollback. The [failure lesson](../resources/docs/lessons/L08.md) gives you a complete runnable failure exercise.

This tiny reader already has the example string in memory. For real files, use a reader that enforces the limit while consuming the content. Loading an unlimited file and then checking string.Length is too late.

**Next:** [Save and reopen a real document](FILES.md). The same document behavior will receive native file readers/writers instead of the string-variable substitutes.

Compile and test this body in the receiving host. Local tests do not prove native runtime behavior.
