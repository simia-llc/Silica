var transcript = new System.Text.StringBuilder();
void WriteLine(object value) { transcript.AppendLine(value == null ? "" : value.ToString()); }
var io = GetSilicaIO();
string text = "";
io.UseOwned(() => new StringReader("1234"), resource => text = io.ReadText((TextReader)resource, 4));
bool rejected = false;
var stream = new MemoryStream();
try
{
    io.UseOwned(() => stream, resource => throw new IOException("primary work"));
}
catch (IOException error)
{
    rejected = error.Message == "primary work";
}
if (text != "1234" || !rejected || stream.CanRead) throw new Exception("Ownership trace failed.");
WriteLine("text=1234; primary work retained; owned stream disposed");
oTranscript = transcript.ToString().TrimEnd();
oSuccess = true;

// Acquire typed capabilities and validate the carrier shape and contract version.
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
