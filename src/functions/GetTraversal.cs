Action<Ice.Customization.Sandbox.FilePath, Func<Ice.Customization.Sandbox.FilePath, string>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, bool>, Action<Ice.Customization.Sandbox.FilePath>, int, int> visit = (root, identity, directories, files, include, emit, maximumDepth, maximumEntries) =>
{
    if (maximumDepth < 0) throw new ArgumentOutOfRangeException(nameof(maximumDepth));
    if (maximumEntries <= 0) throw new ArgumentOutOfRangeException(nameof(maximumEntries));
    if (identity == null) throw new ArgumentNullException(nameof(identity));
    if (directories == null) throw new ArgumentNullException(nameof(directories));
    if (files == null) throw new ArgumentNullException(nameof(files));
    if (include == null) throw new ArgumentNullException(nameof(include));
    if (emit == null) throw new ArgumentNullException(nameof(emit));
    var visited = new HashSet<string>(StringComparer.Ordinal);
    var pending = new Stack<(Ice.Customization.Sandbox.FilePath Directory, int Depth)>();
    pending.Push((root, 0));
    int entries = 0;
    while (pending.Count > 0)
    {
        var current = pending.Pop();
        if (!visited.Add(identity(current.Directory))) continue;
        var listedFiles = files(current.Directory);
        if (listedFiles.Length > maximumEntries - entries) throw new InvalidOperationException("Traversal entry limit exceeded.");
        entries += listedFiles.Length;
        foreach (var file in listedFiles.OrderBy(identity, StringComparer.Ordinal))
        {
            if (include(file)) emit(file);
        }
        if (current.Depth == maximumDepth) continue;
        var children = directories(current.Directory);
        if (children.Length > maximumEntries - entries) throw new InvalidOperationException("Traversal entry limit exceeded.");
        entries += children.Length;
        foreach (var child in children.OrderByDescending(identity, StringComparer.Ordinal))
        {
            pending.Push((child, current.Depth + 1));
        }
    }
};
// Function outputs are DataSets, so the delegate travels as the single object cell of a one-row table.
oTraversal = new System.Data.DataSet();
var table = oTraversal.Tables.Add("Traversal");
table.Columns.Add("Visit", typeof(object));
table.Rows.Add(new object[] { visit });
oContractVersion = 2;
