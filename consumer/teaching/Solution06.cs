var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
int reads = 0;
var framework = TeachingDocumentGroup(limit => { reads++; return "framework"; }, text => { });
bool rejected = false;
try
{
    if (framework.ContractVersion != 99) throw new InvalidOperationException("Contract mismatch.");
    framework.CreateDocument(16).Load(false);
}
catch (InvalidOperationException)
{
    rejected = true;
}
if (!rejected || reads != 0) throw new Exception("Version rejected too late.");
WriteLine("version rejected before read");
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
