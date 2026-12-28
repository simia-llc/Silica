// The DataSet carries a delegate, not the native File and Directory objects. A REST caller
// therefore never receives those objects or their server paths; server code calls it once.
Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)> capabilities = () => (Sandbox.IO.File, Sandbox.IO.Directory);
oContractVersion = 2;
oFramework = new System.Data.DataSet();
var table = oFramework.Tables.Add("Framework");
table.Columns.Add("Capabilities", typeof(object));
table.Rows.Add(new object[] { capabilities });
