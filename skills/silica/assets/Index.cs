using System;
using System.Collections.Generic;
// Language-only index: borrowed normalize capability; each factory owns one private dictionary.
public static class IndexFactory
{
    public static (Action<string, string> Put, Func<string, string> Get) Create(Func<string, string> normalize)
    {
        if (normalize == null) throw new ArgumentNullException(nameof(normalize));
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        bool busy = false;
        Action<string, string> put = (key, value) =>
        {
            if (busy) throw new InvalidOperationException("Reentrant index mutation is not supported.");
            busy = true;
            try
            {
                // Evaluate the fallible dependency before committing state.
                var normalized = normalize(value);
                entries[key] = normalized;
            }
            finally
            {
                busy = false;
            }
        };
        return (put, key => entries[key]);
    }
}
