using Silica;
string lesson = args.Length == 0 ? "all" : args[0];
void Run(string name, Action example)
{
    if (lesson != "all" && lesson != name) return;
    Console.WriteLine(name);
    example();
}
Run("L01", () =>
{
    int calls = 0;
    Func<string> operation = () => { calls++; return "data"; };
    Console.WriteLine($"{operation()}, calls={calls}; this invocation is a local delegate call");
});
Run("L02", () =>
{
    using var reader = new StringReader("native surface != local substitute");
    Console.WriteLine(BoundedIO.ReadText(reader, 64));
    Console.WriteLine("Native file operations use the receiving host Sandbox capabilities.");
});
Run("L03", () =>
{
    Func<int, string> read = limit => args.Contains("--fail-read") ? throw new IOException("Synthetic read failure") : "substitute";
    var document = Documents.Create(64, read, text => Console.WriteLine("write=" + text));
    try
    {
        document.Load(false);
        Console.WriteLine(document.GetText());
    }
    catch (IOException)
    {
        var status = document.GetStatus();
        if (status != (false, false)) throw new InvalidOperationException("Failed initial load changed state.");
        Console.WriteLine($"read failed; loaded={status.Loaded}, dirty={status.Dirty}");
    }
});
Run("L04", () =>
{
    string firstStorage = "A";
    string secondStorage = "B";
    var first = Documents.Create(8, limit => firstStorage, text => firstStorage = text);
    var second = Documents.Create(8, limit => secondStorage, text => secondStorage = text);
    first.Load(false);
    second.Load(false);
    Console.WriteLine(first.GetText() + "," + second.GetText());
});
Run("L05", () =>
{
    var document = Documents.Create(8, limit => "stored", text => { });
    var alias = document;
    alias.SetText("shared");
    var independent = Documents.Create(8, limit => "stored", text => { });
    independent.Load(false);
    Console.WriteLine(document.GetText() + "," + independent.GetText());
});
Run("L06", () =>
{
    var framework = DocumentGroup.Create(limit => "framework", text => { });
    if (framework.ContractVersion != 2) throw new InvalidOperationException("Contract mismatch.");
    var document = framework.CreateDocument(16);
    document.Load(false);
    Console.WriteLine(document.GetText());
});
Run("L07", () =>
{
    Func<int> behavior = () => 7;
    object boxed = (behavior, "1");
    var exact = ((Func<int> Get, string Version))boxed;
    var projection = new { Value = exact.Get(), exact.Version };
    Console.WriteLine(projection);
    try
    {
        var wrong = ((string Version, Func<int> Get))boxed;
    }
    catch (InvalidCastException)
    {
        Console.WriteLine("Reordered boxed tuple rejected.");
    }
});
Run("L08", () =>
{
    var document = Documents.Create(16, limit => "old", text => throw new IOException("Synthetic failure"));
    document.SetText("pending");
    try
    {
        document.Save();
    }
    catch (IOException)
    {
        Console.WriteLine($"text={document.GetText()}, dirty={document.GetStatus().Dirty}");
    }
});
Run("L09", () =>
{
    using var reader = new StringReader("12345");
    try
    {
        BoundedIO.ReadText(reader, 4);
    }
    catch (InvalidDataException)
    {
        Console.WriteLine("Limit rejected during reading; borrowed reader remains usable.");
    }
});
Run("L10", () =>
{
    string storage = "original";
    Func<int, string> read = limit =>
    {
        using var reader = new StringReader(storage);
        return BoundedIO.ReadText(reader, limit);
    };
    var framework = DocumentGroup.Create(read, text => storage = text);
    var document = framework.CreateDocument(32);
    document.Load(false);
    document.SetText("saved");
    document.Save();
    var reconstructed = framework.CreateDocument(32);
    reconstructed.Load(false);
    Console.WriteLine(reconstructed.GetText());
});
Run("L11", () =>
{
    bool fail = false;
    var index = IndexFactory.Create(text => fail ? throw new IOException("Synthetic normalize failure") : text.ToUpperInvariant());
    index.Put("a", "first");
    var alias = index;
    alias.Put("a", "shared");
    var independent = IndexFactory.Create(text => text);
    independent.Put("a", "separate");
    fail = true;
    bool rejected = false;
    try
    {
        index.Put("a", "lost");
    }
    catch (IOException)
    {
        rejected = true;
    }
    if (!rejected || index.Get("a") != "SHARED" || independent.Get("a") != "separate") throw new InvalidOperationException("Index failure or isolation contract failed.");
    Console.WriteLine("index=SHARED, independent=separate; failed normalization preserved state");
});
