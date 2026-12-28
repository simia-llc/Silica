Func<int, Func<int, string>, Action<string>, object> createDocument = (characterLimit, read, write) =>
{
    if (characterLimit <= 0) throw new ArgumentOutOfRangeException(nameof(characterLimit));
    if (read == null) throw new ArgumentNullException(nameof(read));
    if (write == null) throw new ArgumentNullException(nameof(write));
    string text = "";
    bool loaded = false;
    bool dirty = false;
    bool busy = false;
    Action rejectReentry = () =>
    {
        if (busy) throw new InvalidOperationException("Document mutation during a storage callback is not supported.");
    };
    Action<bool> load = discard =>
    {
        rejectReentry();
        if (dirty && !discard) throw new InvalidOperationException("Reload requires explicit discard of pending edits.");
        busy = true;
        try
        {
            var replacement = read(characterLimit);
            if (replacement == null || replacement.Length > characterLimit) throw new System.IO.InvalidDataException("Reader returned invalid or oversized content.");
            text = replacement;
            loaded = true;
            dirty = false;
        }
        finally
        {
            busy = false;
        }
    };
    Func<string> getText = () =>
    {
        if (!loaded) throw new InvalidOperationException("Load or set document content first.");
        return text;
    };
    Action<string> setText = value =>
    {
        rejectReentry();
        if (value == null) throw new ArgumentNullException(nameof(value));
        if (value.Length > characterLimit) throw new ArgumentOutOfRangeException(nameof(value));
        if (!loaded || !String.Equals(text, value, StringComparison.Ordinal)) dirty = true;
        text = value;
        loaded = true;
    };
    Action save = () =>
    {
        rejectReentry();
        if (!loaded) throw new InvalidOperationException("Load or set document content first.");
        if (!dirty) return;
        busy = true;
        try
        {
            write(text);
            dirty = false;
        }
        finally
        {
            busy = false;
        }
    };
    Func<(bool Loaded, bool Dirty)> getStatus = () => (loaded, dirty);
    return (load, getText, setText, save, getStatus);
};
// Function outputs are DataSets, so the delegate travels as the single object cell of a one-row table.
oFactory = new System.Data.DataSet();
var table = oFactory.Tables.Add("Factory");
table.Columns.Add("CreateDocument", typeof(object));
table.Rows.Add(new object[] { createDocument });
oContractVersion = 2;
