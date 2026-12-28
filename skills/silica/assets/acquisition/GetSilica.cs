(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory) GetSilica()
{
    var acquired = EfxLib.Silica.GetFramework();
    var result = SilicaPayload<Func<(Ice.Customization.Sandbox.IFile File, Ice.Customization.Sandbox.IDirectory Directory)>>(acquired.oFramework, acquired.oContractVersion, "Framework", "Capabilities")();
    if (result.File == null || result.Directory == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
}
