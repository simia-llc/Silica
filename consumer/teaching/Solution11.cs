var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
bool fail = false;
var index = CreateIndex(text => fail ? throw new IOException("normalize failed") : text.ToLowerInvariant());
index.Put("a", "FIRST");
var alias = index;
alias.Put("a", "SHARED");
var independent = CreateIndex(text => text);
independent.Put("a", "separate");
fail = true;
bool rejected = false;
try
{
    index.Put("a", "LOST");
}
catch (IOException)
{
    rejected = true;
}
if (!rejected || index.Get("a") != "shared" || independent.Get("a") != "separate") throw new Exception("Index isolation failed.");
WriteLine("index=shared, independent=separate; failed normalization preserved state");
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
