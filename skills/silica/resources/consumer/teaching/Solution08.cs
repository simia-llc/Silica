var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
var createDocument = GetSilicaDocuments();
int writes = 0;
var document = createDocument(16, limit => "old", text => { writes++; throw new IOException("write failed"); });
document.Load(false);
document.Save();
if (writes != 0) throw new Exception("Clean save wrote storage.");
document.SetText("pending");
bool rejected = false;
try
{
    document.Save();
}
catch (IOException)
{
    rejected = true;
}
if (!rejected || writes != 1 || !document.GetStatus().Dirty || document.GetText() != "pending") throw new Exception("Failed-save trace failed.");
WriteLine("writes=1, text=pending, dirty=True");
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
