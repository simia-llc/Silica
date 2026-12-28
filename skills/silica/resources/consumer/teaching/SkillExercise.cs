var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
int checks = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new Exception(description);
    checks++;
}
bool fail = false;
var index = CreateIndex(text => fail ? throw new InvalidOperationException("Synthetic dependency failure") : text.ToUpperInvariant());
index.Put("a", "first");
var alias = index;
alias.Put("a", "shared");
var independent = CreateIndex(text => text);
independent.Put("a", "separate");
Check(index.Get("a") == "SHARED" && independent.Get("a") == "separate", "Alias and instance isolation");
fail = true;
bool rejected = false;
try
{
    index.Put("a", "lost");
}
catch (InvalidOperationException)
{
    rejected = true;
}
Check(rejected && index.Get("a") == "SHARED", "Failed normalization preserves state and propagates");
fail = false;
index.Put("a", "recovered");
Check(index.Get("a") == "RECOVERED", "Guard releases after dependency failure");
Action reenter = null;
var guarded = CreateIndex(text =>
{
    reenter?.Invoke();
    return text;
});
guarded.Put("a", "old");
reenter = () => guarded.Put("a", "nested");
rejected = false;
try
{
    guarded.Put("a", "outer");
}
catch (InvalidOperationException)
{
    rejected = true;
}
Check(rejected && guarded.Get("a") == "old", "Reentrant mutation cannot commit");
reenter = null;
guarded.Put("a", "after");
Check(guarded.Get("a") == "after", "Guard releases after reentrant failure");
independent.Put("A", "uppercase key");
Check(independent.Get("a") == "separate" && independent.Get("A") == "uppercase key", "Ordinal keys remain distinct");
rejected = false;
try
{
    independent.Get("missing");
}
catch (KeyNotFoundException)
{
    rejected = true;
}
Check(rejected, "Absent-key failure propagates");
WriteLine($"PASS: {checks} skill asset checks; injection, failure preservation, aliases, isolation, reentry, recovery and key semantics.");

oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
(Action<string, string> Put, Func<string, string> Get) CreateIndex(Func<string, string> normalize)
{
    if (normalize == null) throw new ArgumentNullException(nameof(normalize));
    var entries = new Dictionary<string, string>(StringComparer.Ordinal);
    bool busy = false;
    Action<string, string> put = (key, value) =>
    {
        if (busy) throw new InvalidOperationException("Reentrant index mutation is not supported.");
        busy = true;
        try
        {
            // Evaluate the fallible dependency before committing state.
            var normalized = normalize(value);
            entries[key] = normalized;
        }
        finally
        {
            busy = false;
        }
    };
    return (put, key => entries[key]);
}
