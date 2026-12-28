Func<System.IO.TextReader, int, string> readText = (reader, characterLimit) =>
{
    if (reader == null) throw new ArgumentNullException(nameof(reader));
    if (characterLimit <= 0) throw new ArgumentOutOfRangeException(nameof(characterLimit));
    var output = new System.Text.StringBuilder();
    var buffer = new char[Math.Min(characterLimit, 4096)];
    while (true)
    {
        int remaining = characterLimit - output.Length;
        int read = reader.Read(buffer, 0, Math.Min(buffer.Length, remaining));
        if (read == 0)
        {
            if (remaining == 0 && reader.Read() != -1) throw new System.IO.InvalidDataException("Text exceeds the character limit.");
            return output.ToString();
        }
        output.Append(buffer, 0, read);
    }
};
Func<System.IO.Stream, System.IO.Stream, long, int, long> copy = (source, destination, byteLimit, bufferSize) =>
{
    if (byteLimit < 0) throw new ArgumentOutOfRangeException(nameof(byteLimit));
    // The caller selects the working buffer. Positive Int32 array lengths
    // and available runtime memory are the constraints; no product ceiling.
    if (bufferSize <= 0) throw new ArgumentOutOfRangeException(nameof(bufferSize));
    if (source == null) throw new ArgumentNullException(nameof(source));
    if (destination == null) throw new ArgumentNullException(nameof(destination));
    var buffer = new byte[bufferSize];
    long total = 0;
    while (total < byteLimit)
    {
        int count = source.Read(buffer, 0, (int)Math.Min(buffer.Length, byteLimit - total));
        if (count == 0) return total;
        destination.Write(buffer, 0, count);
        total += count;
    }
    if (source.ReadByte() != -1) throw new System.IO.InvalidDataException("Source exceeds the byte limit; destination may contain a prefix.");
    return total;
};
Func<System.IO.Stream, long, int, int, byte[]> readRange = (source, offset, count, maximumCount) =>
{
    if (source == null) throw new ArgumentNullException(nameof(source));
    if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
    if (maximumCount <= 0) throw new ArgumentOutOfRangeException(nameof(maximumCount));
    if (count < 0 || count > maximumCount) throw new ArgumentOutOfRangeException(nameof(count));
    if (!source.CanSeek) throw new NotSupportedException("Range reading requires a seekable stream.");
    source.Seek(offset, System.IO.SeekOrigin.Begin);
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
};
Action<Func<IDisposable>, Action<IDisposable>> useOwned = (acquire, work) =>
{
    if (acquire == null) throw new ArgumentNullException(nameof(acquire));
    if (work == null) throw new ArgumentNullException(nameof(work));
    var resource = acquire();
    if (resource == null) throw new InvalidOperationException("Acquisition returned no resource.");
    Exception primary = null;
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
};
// Function outputs are DataSets, so the delegate travels as the single object cell of a one-row table.
oHelpers = new System.Data.DataSet();
var table = oHelpers.Tables.Add("Helpers");
table.Columns.Add("BoundedIO", typeof(object));
table.Rows.Add(new object[] { (readText, copy, readRange, useOwned) });
oContractVersion = 2;
