if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply the exact sample location.");
var native = GetSilica();
oExists = native.Directory.Exists(new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, iLocation));

// Acquire typed capabilities and validate the carrier shape and contract version.
(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory) GetSilica()
{
    var acquired = EfxLib.Silica.GetFramework();
    var result = SilicaPayload<Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)>>(acquired.oFramework, acquired.oContractVersion, "Framework", "Capabilities")();
    if (result.File == null || result.Directory == null) throw new InvalidOperationException("Silica returned a null capability.");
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
