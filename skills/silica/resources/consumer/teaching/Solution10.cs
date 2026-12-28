var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
var io = GetSilicaIO();
string storage = "original";
Func<int, string> read = limit =>
{
    using var reader = new StringReader(storage);
    return io.ReadText(reader, limit);
};
var framework = TeachingDocumentGroup(read, text => storage = text);
var document = framework.CreateDocument(32);
document.Load(false);
document.SetText("saved");
document.Save();
var reconstructed = framework.CreateDocument(32);
reconstructed.Load(false);
if (reconstructed.GetText() != "saved") throw new Exception("Reconstruction failed.");
WriteLine("saved; local reconstruction only");
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;
(int ContractVersion, Func<int, (Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)> CreateDocument) TeachingDocumentGroup(Func<int, string> read, Action<string> write)
{
    var create = GetSilicaDocuments();
    return (1, limit => create(limit, read, write));
}

// Acquire typed capabilities and validate the carrier shape and contract version.
Func<int, Func<int, string>, Action<string>, (Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)> GetSilicaDocuments()
{
    var acquired = EfxLib.Silica.GetDocumentFactory();
    var create = SilicaPayload<Func<int, Func<int, string>, Action<string>, object>>(acquired.oFactory, acquired.oContractVersion, "Factory", "CreateDocument");
    return (limit, read, write) =>
    {
        var result = SilicaValue<(Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)>(create(limit, read, write));
        if (result.Load == null || result.GetText == null || result.SetText == null || result.Save == null || result.GetStatus == null) throw new InvalidOperationException("Silica returned a null capability.");
        return result;
    };
}
(Func<System.IO.TextReader, int, string> ReadText, Func<System.IO.Stream, System.IO.Stream, long, int, long> Copy, Func<System.IO.Stream, long, int, int, byte[]> ReadRange, Action<Func<IDisposable>, Action<IDisposable>> UseOwned) GetSilicaIO()
{
    var acquired = EfxLib.Silica.GetIOHelpers();
    var result = SilicaPayload<(Func<System.IO.TextReader, int, string> ReadText, Func<System.IO.Stream, System.IO.Stream, long, int, long> Copy, Func<System.IO.Stream, long, int, int, byte[]> ReadRange, Action<Func<IDisposable>, Action<IDisposable>> UseOwned)>(acquired.oHelpers, acquired.oContractVersion, "Helpers", "BoundedIO");
    if (result.ReadText == null || result.Copy == null || result.ReadRange == null || result.UseOwned == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
}
T SilicaPayload<T>(System.Data.DataSet carrier, int version, string tableName, string columnName)
{
    if (version != 2) throw new InvalidOperationException("Unsupported Silica contract; expected 2.");
    if (carrier == null || carrier.Tables.Count != 1) throw new InvalidOperationException("Invalid Silica carrier.");
    var table = carrier.Tables[tableName];
    if (table == null || table.Columns.Count != 1 || !table.Columns.Contains(columnName) || table.Rows.Count != 1 || table.Rows[0].RowState == System.Data.DataRowState.Deleted)
        throw new InvalidOperationException("Invalid Silica carrier shape: " + tableName + "." + columnName + ".");
    return SilicaValue<T>(table.Rows[0][columnName]);
}
T SilicaValue<T>(object value)
{
    if (!(value is T)) throw new InvalidOperationException("Invalid Silica capability type.");
    return (T)value;
}
