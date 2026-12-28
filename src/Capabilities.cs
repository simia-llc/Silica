namespace Silica;

/// <summary>Creates sequential, non-reentrant document behaviors; owns no persistent resource.</summary>
public static class Documents
{
    public const int ContractVersion = 2;

    /// <summary>The reader enforces the supplied character limit during reading. Writes may partially change storage on failure.</summary>
    public static (Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus) Create(int characterLimit, Func<int, string> read, Action<string> write)
    {
        if (characterLimit <= 0) throw new ArgumentOutOfRangeException(nameof(characterLimit));
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(write);
        string text = "";
        bool loaded = false;
        bool dirty = false;
        bool busy = false;
        Action rejectReentry = () =>
        {
            if (busy) throw new InvalidOperationException("Document mutation during a storage callback is not supported.");
        };
        Action<bool> load = discard =>
        {
            rejectReentry();
            if (dirty && !discard) throw new InvalidOperationException("Reload requires explicit discard of pending edits.");
            busy = true;
            try
            {
                var replacement = read(characterLimit);
                if (replacement == null || replacement.Length > characterLimit) throw new InvalidDataException("Reader returned invalid or oversized content.");
                text = replacement;
                loaded = true;
                dirty = false;
            }
            finally
            {
                busy = false;
            }
        };
        Func<string> getText = () =>
        {
            if (!loaded) throw new InvalidOperationException("Load or set document content first.");
            return text;
        };
        Action<string> setText = value =>
        {
            rejectReentry();
            ArgumentNullException.ThrowIfNull(value);
            if (value.Length > characterLimit) throw new ArgumentOutOfRangeException(nameof(value));
            if (!loaded || !String.Equals(text, value, StringComparison.Ordinal)) dirty = true;
            text = value;
            loaded = true;
        };
        Action save = () =>
        {
            rejectReentry();
            if (!loaded) throw new InvalidOperationException("Load or set document content first.");
            if (!dirty) return;
            busy = true;
            try
            {
                write(text);
                dirty = false;
            }
            finally
            {
                busy = false;
            }
        };
        Func<(bool Loaded, bool Dirty)> getStatus = () => (loaded, dirty);
        return (load, getText, setText, save, getStatus);
    }
}

/// <summary>Bounded compositions accept capabilities, never ambient paths or a service locator.</summary>
public static class BoundedIO
{
    /// <summary>Reads at most the limit plus one character. Borrows and leaves the reader open. Counts UTF-16 code units.</summary>
    public static string ReadText(TextReader reader, int characterLimit)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (characterLimit <= 0) throw new ArgumentOutOfRangeException(nameof(characterLimit));
        var output = new System.Text.StringBuilder();
        var buffer = new char[Math.Min(characterLimit, 4096)];
        while (true)
        {
            int remaining = characterLimit - output.Length;
            int read = reader.Read(buffer, 0, Math.Min(buffer.Length, remaining));
            if (read == 0)
            {
                if (remaining == 0 && reader.Read() != -1) throw new InvalidDataException("Text exceeds the character limit.");
                return output.ToString();
            }
            output.Append(buffer, 0, read);
        }
    }

    /// <summary>Copies borrowed streams with fixed buffer memory. A limit failure may leave partial destination data.</summary>
    public static long Copy(Stream source, Stream destination, long byteLimit, int bufferSize = 65536)
    {
        if (byteLimit < 0) throw new ArgumentOutOfRangeException(nameof(byteLimit));
        // The caller selects the working buffer. Positive Int32 array lengths
        // and available runtime memory are the constraints; no product ceiling.
        if (bufferSize <= 0) throw new ArgumentOutOfRangeException(nameof(bufferSize));
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        var buffer = new byte[bufferSize];
        long total = 0;
        while (total < byteLimit)
        {
            int count = source.Read(buffer, 0, (int)Math.Min(buffer.Length, byteLimit - total));
            if (count == 0) return total;
            destination.Write(buffer, 0, count);
            total += count;
        }
        if (source.ReadByte() != -1) throw new InvalidDataException("Source exceeds the byte limit; destination may contain a prefix.");
        return total;
    }

    /// <summary>Reads a bounded range from a borrowed seekable stream, respecting short reads and end of stream.</summary>
    public static byte[] ReadRange(Stream source, long offset, int count, int maximumCount)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (maximumCount <= 0) throw new ArgumentOutOfRangeException(nameof(maximumCount));
        if (count < 0 || count > maximumCount) throw new ArgumentOutOfRangeException(nameof(count));
        if (!source.CanSeek) throw new NotSupportedException("Range reading requires a seekable stream.");
        source.Seek(offset, SeekOrigin.Begin);
        var result = new byte[count];
        int total = 0;
        while (total < count)
        {
            int read = source.Read(result, total, count - total);
            if (read == 0) break;
            total += read;
        }
        Array.Resize(ref result, total);
        return result;
    }

    /// <summary>Acquires and disposes one owned resource; preserves work failure alongside cleanup failure.</summary>
    public static T WithOwned<TResource, T>(Func<TResource> acquire, Func<TResource, T> work) where TResource : IDisposable
    {
        ArgumentNullException.ThrowIfNull(acquire);
        ArgumentNullException.ThrowIfNull(work);
        T result = default!;
        UseOwned(() => acquire(), resource => result = work((TResource)resource));
        return result;
    }

    /// <summary>Native-friendly owned scope. Nested scopes retain every cleanup failure on the primary exception.</summary>
    public static void UseOwned(Func<IDisposable> acquire, Action<IDisposable> work)
    {
        ArgumentNullException.ThrowIfNull(acquire);
        ArgumentNullException.ThrowIfNull(work);
        var resource = acquire();
        if (resource == null) throw new InvalidOperationException("Acquisition returned no resource.");
        Exception? primary = null;
        try
        {
            work(resource);
        }
        catch (Exception error)
        {
            primary = error;
            throw;
        }
        finally
        {
            try
            {
                resource.Dispose();
            }
            catch (Exception cleanup)
            {
                if (primary == null) throw;
                // Exception.Data is virtual and may be read-only or throw. Secondary
                // diagnostics must never replace the work exception already propagating.
                try
                {
                    var diagnostics = primary.Data;
                    var failures = diagnostics["Silica.CleanupFailures"] as List<Exception>;
                    if (failures == null)
                    {
                        failures = new List<Exception>();
                        diagnostics["Silica.CleanupFailures"] = failures;
                    }
                    failures.Add(cleanup);
                }
                catch (Exception)
                {
                    // Preserve the primary failure when its diagnostic carrier is unavailable.
                }
            }
        }
    }
}

/// <summary>Language-only document factory with a contract version and injected read/write capabilities.</summary>
public static class DocumentGroup
{
    public static (int ContractVersion, Func<int, (Action<bool> Load, Func<string> GetText, Action<string> SetText, Action Save, Func<(bool Loaded, bool Dirty)> GetStatus)> CreateDocument) Create(Func<int, string> read, Action<string> write)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(write);
        return (Documents.ContractVersion, limit => Documents.Create(limit, read, write));
    }
}

/// <summary>Traversal with explicit order and work limits; backend listing allocation is outside its memory guarantee.</summary>
public static class Traversal
{
    public static void Visit<T>(T root, Func<T, string> identity, Func<T, T[]> directories, Func<T, T[]> files, Func<T, bool> include, Action<T> emit, int maximumDepth, int maximumEntries)
    {
        if (maximumDepth < 0) throw new ArgumentOutOfRangeException(nameof(maximumDepth));
        if (maximumEntries <= 0) throw new ArgumentOutOfRangeException(nameof(maximumEntries));
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(directories);
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(include);
        ArgumentNullException.ThrowIfNull(emit);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<(T Directory, int Depth)>();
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
    }
}
