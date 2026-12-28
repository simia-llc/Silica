var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
var createDocument = GetSilicaDocuments();
Func<int, string> read = limit => throw new IOException("Synthetic read failure");
var document = createDocument(64, read, text => WriteLine("write=" + text));
try
{
    document.Load(false);
    WriteLine(document.GetText());
}
catch (IOException)
{
    var status = document.GetStatus();
    if (status != (false, false)) throw new InvalidOperationException("Failed initial load changed state.");
    WriteLine($"read failed; loaded={status.Loaded}, dirty={status.Dirty}");
}
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;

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
