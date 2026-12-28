Action<string, bool> validate = (relative, allowEmpty) =>
{
    if (relative == null) throw new ArgumentNullException(nameof(relative));
    if (relative.Length == 0 && allowEmpty) return;
    if (relative.Length == 0 || relative.Contains('\\') || relative.Contains(':') || relative.Any(char.IsControl)) throw new ArgumentException("Use a relative slash-separated path.");
    if (relative.Split('/').Any(part => part.Length == 0 || part == "." || part == "..")) throw new ArgumentException("Empty and dot path segments are not accepted.");
};
Func<ServerFolder, string, IFile, IDirectory, object> createLocation = (folder, prefix, file, directory) =>
{
    if (file == null) throw new ArgumentNullException(nameof(file));
    if (directory == null) throw new ArgumentNullException(nameof(directory));
    validate(prefix, true);
    Func<string, FilePath> path = relative =>
    {
        validate(relative, true);
        string combined = prefix.Length == 0 ? relative : relative.Length == 0 ? prefix : prefix + "/" + relative;
        return new FilePath(folder, combined);
    };
    Func<string, (Func<System.IO.Stream> OpenRead, Func<bool> Exists)> createFile = relative =>
    {
        validate(relative, false);
        return (() => file.OpenRead(path(relative)), () => file.Exists(path(relative)));
    };
    Func<string, (Func<FilePath[]> Files, Func<FilePath[]> Directories)> createDirectory = relative =>
    {
        validate(relative, true);
        return (() => directory.GetFiles(path(relative)), () => directory.GetDirectories(path(relative)));
    };
    return (path, createFile, createDirectory);
};
// Function outputs are DataSets, so the delegate travels as the single object cell of a one-row table.
oFactory = new System.Data.DataSet();
var table = oFactory.Tables.Add("Factory");
table.Columns.Add("CreateLocation", typeof(object));
table.Rows.Add(new object[] { createLocation });
oContractVersion = 2;
