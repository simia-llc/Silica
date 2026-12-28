// Read only the exact synthetic location returned by Workflow; do not infer another resource root.
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply the exact sample location.");
var native = GetSilica();
var helpers = GetSilicaIO();
var path = new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, iLocation + "/document.txt");
helpers.UseOwned(() => native.File.OpenText(path), resource => oText = helpers.ReadText((System.IO.TextReader)resource, 1024));

// Acquire typed capabilities and validate the carrier shape and contract version.
(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory) GetSilica()
{
    var acquired = EfxLib.Silica.GetFramework();
    var result = SilicaPayload<Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)>>(acquired.oFramework, acquired.oContractVersion, "Framework", "Capabilities")();
    if (result.File == null || result.Directory == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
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
