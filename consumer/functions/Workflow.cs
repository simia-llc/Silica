// The caller records iLocation before execution; failed calls never hide their reconciliation address.
if (iLocation == null || !System.Text.RegularExpressions.Regex.IsMatch(iLocation, "\\ASilicaSample-[a-f0-9]{32}\\z")) throw new ArgumentException("Supply a fresh recorded synthetic location.");
var native = GetSilica();
var create = GetSilicaDocuments();
var helpers = GetSilicaIO();
oLocation = iLocation;
var folder = new Ice.Customization.Sandbox.FilePath(Ice.Customization.Sandbox.ServerFolder.CompanyData, oLocation);
if (native.Directory.Exists(folder)) throw new InvalidOperationException("Sample location already exists.");
bool created = false;
try
{
    native.Directory.CreateDirectory(folder);
    created = true;
    var path = new Ice.Customization.Sandbox.FilePath(folder, "document.txt");
    Func<int, string> read = limit =>
    {
        string result = null;
        helpers.UseOwned(() => native.File.OpenText(path), resource => result = helpers.ReadText((System.IO.TextReader)resource, limit));
        return result;
    };
    Action<string> write = text => native.File.WriteAllText(path, text, new System.Text.UTF8Encoding(false));
    var document = create(1024, read, write);
    document.SetText("Silica synthetic document");
    document.Save();
    document.Load(false);
    if (document.GetText() != "Silica synthetic document" || document.GetStatus().Dirty) throw new InvalidOperationException("Document verification failed.");
    var copyPath = new Ice.Customization.Sandbox.FilePath(folder, "copy.txt");
    helpers.UseOwned(() => native.File.OpenRead(path), input =>
    {
        helpers.UseOwned(() => native.File.Create(copyPath), output => oCopiedBytes = helpers.Copy((System.IO.Stream)input, (System.IO.Stream)output, 4096, 256));
    });
    helpers.UseOwned(() => native.File.OpenRead(copyPath), input =>
    {
        if (helpers.ReadRange((System.IO.Stream)input, 0, 6, 64).Length != 6) throw new InvalidOperationException("Range verification failed.");
    });
    oFileCount = native.Directory.GetFiles(folder).Length;
    if (oFileCount != 2) throw new InvalidOperationException("Sample listing verification failed.");
    oSuccess = true;
}
catch (Exception primary)
{
    // Exception.Data is virtual and may be read-only or throw. Diagnostics must
    // never replace the primary exception, so a failed annotation is skipped.
    List<Exception> cleanupFailures = null;
    try
    {
        var diagnostics = primary.Data;
        diagnostics["Silica.Location"] = iLocation;
        if (created)
        {
            cleanupFailures = diagnostics["Silica.CleanupFailures"] as List<Exception>;
            if (cleanupFailures == null)
            {
                cleanupFailures = new List<Exception>();
                diagnostics["Silica.CleanupFailures"] = cleanupFailures;
            }
        }
    }
    catch (Exception)
    {
        // Keep the primary failure when its diagnostic carrier is unavailable.
    }
    // Never remove a pre-existing directory or guess ownership after an ambiguous CreateDirectory failure.
    if (created)
    {
        Action<Action> attempt = cleanup =>
        {
            try
            {
                cleanup();
            }
            catch (Exception failure)
            {
                if (cleanupFailures != null) cleanupFailures.Add(failure);
            }
        };
        attempt(() => native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "document.txt")));
        attempt(() => native.File.Delete(new Ice.Customization.Sandbox.FilePath(folder, "copy.txt")));
        attempt(() => native.Directory.Delete(folder, false));
    }
    throw;
}

// Acquire typed capabilities and validate the carrier shape and contract version.
(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory) GetSilica()
{
    var acquired = EfxLib.Silica.GetFramework();
    var result = SilicaPayload<Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)>>(acquired.oFramework, acquired.oContractVersion, "Framework", "Capabilities")();
    if (result.File == null || result.Directory == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
}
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
