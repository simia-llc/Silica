Action<Ice.Customization.Sandbox.FilePath, Func<Ice.Customization.Sandbox.FilePath, string>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, bool>, Action<Ice.Customization.Sandbox.FilePath>, int, int> GetSilicaTraversal()
{
    var acquired = EfxLib.Silica.GetTraversal();
    var result = SilicaPayload<Action<Ice.Customization.Sandbox.FilePath, Func<Ice.Customization.Sandbox.FilePath, string>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, Ice.Customization.Sandbox.FilePath[]>, Func<Ice.Customization.Sandbox.FilePath, bool>, Action<Ice.Customization.Sandbox.FilePath>, int, int>>(acquired.oTraversal, acquired.oContractVersion, "Traversal", "Visit");
    if (result == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
}
