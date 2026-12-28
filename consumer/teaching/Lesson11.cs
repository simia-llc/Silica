var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
bool fail = false;
var index = CreateIndex(text => fail ? throw new IOException("Synthetic normalize failure") : text.ToUpperInvariant());
index.Put("a", "first");
var alias = index;
alias.Put("a", "shared");
var independent = CreateIndex(text => text);
independent.Put("a", "separate");
fail = true;
bool rejected = false;
try
{
    index.Put("a", "lost");
}
catch (IOException)
{
    rejected = true;
}
if (!rejected || index.Get("a") != "SHARED" || independent.Get("a") != "separate") throw new InvalidOperationException("Index failure or isolation contract failed.");
WriteLine("index=SHARED, independent=separate; failed normalization preserved state");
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
