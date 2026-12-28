(Func<System.IO.TextReader, int, string> ReadText, Func<System.IO.Stream, System.IO.Stream, long, int, long> Copy, Func<System.IO.Stream, long, int, int, byte[]> ReadRange, Action<Func<IDisposable>, Action<IDisposable>> UseOwned) GetSilicaIO()
{
    var acquired = EfxLib.Silica.GetIOHelpers();
    var result = SilicaPayload<(Func<System.IO.TextReader, int, string> ReadText, Func<System.IO.Stream, System.IO.Stream, long, int, long> Copy, Func<System.IO.Stream, long, int, int, byte[]> ReadRange, Action<Func<IDisposable>, Action<IDisposable>> UseOwned)>(acquired.oHelpers, acquired.oContractVersion, "Helpers", "BoundedIO");
    if (result.ReadText == null || result.Copy == null || result.ReadRange == null || result.UseOwned == null) throw new InvalidOperationException("Silica returned a null capability.");
    return result;
}
