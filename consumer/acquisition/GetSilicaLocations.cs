Func<Ice.Customization.Sandbox.ServerFolder, string, Ice.Customization.Sandbox.IFile, Ice.Customization.Sandbox.IDirectory, (Func<string, Ice.Customization.Sandbox.FilePath> Path, Func<string, (Func<System.IO.Stream> OpenRead, Func<bool> Exists)> File, Func<string, (Func<Ice.Customization.Sandbox.FilePath[]> Files, Func<Ice.Customization.Sandbox.FilePath[]> Directories)> Directory)> GetSilicaLocations()
{
    var acquired = EfxLib.Silica.GetLocationFactory();
    var create = SilicaPayload<Func<Ice.Customization.Sandbox.ServerFolder, string, Ice.Customization.Sandbox.IFile, Ice.Customization.Sandbox.IDirectory, object>>(acquired.oFactory, acquired.oContractVersion, "Factory", "CreateLocation");
    return (folder, prefix, file, directory) =>
    {
        var result = SilicaValue<(Func<string, Ice.Customization.Sandbox.FilePath> Path, Func<string, (Func<System.IO.Stream> OpenRead, Func<bool> Exists)> File, Func<string, (Func<Ice.Customization.Sandbox.FilePath[]> Files, Func<Ice.Customization.Sandbox.FilePath[]> Directories)> Directory)>(create(folder, prefix, file, directory));
        if (result.Path == null || result.File == null || result.Directory == null) throw new InvalidOperationException("Silica returned a null capability.");
        return result;
    };
}
