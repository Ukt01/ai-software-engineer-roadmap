namespace SolidExamples.LiskovSubstitution;

// ==========================================
// ❌ BAD: Subclass breaks base class contract
// ==========================================

public class BaseFileStorage
{
    public virtual string Read(string path) => $"Content of {path}";
    public virtual void Write(string path, string content) => Console.WriteLine($"Writing to {path}");
}

public class ReadOnlyArchiveStorage : BaseFileStorage
{
    public override void Write(string path, string content)
    {
        // Violates LSP: Client expecting BaseFileStorage will crash at runtime
        throw new NotSupportedException("ReadOnlyArchiveStorage does not support writing.");
    }
}

// ==========================================
// ✅ GOOD: Segregate hierarchy so contracts hold true
// ==========================================

public interface IReadableStorage
{
    Task<string> ReadAsync(string path, CancellationToken ct = default);
}

public interface IWritableStorage : IReadableStorage
{
    Task WriteAsync(string path, string content, CancellationToken ct = default);
}

public class ReadOnlyArchive : IReadableStorage
{
    public Task<string> ReadAsync(string path, CancellationToken ct = default)
    {
        return Task.FromResult($"[ARCHIVE] Data from {path}");
    }
}

public class CloudBlobStorage : IWritableStorage
{
    public Task<string> ReadAsync(string path, CancellationToken ct = default)
    {
        return Task.FromResult($"[S3/BLOB] Data from {path}");
    }

    public Task WriteAsync(string path, string content, CancellationToken ct = default)
    {
        Console.WriteLine($"[S3/BLOB] Wrote {content.Length} chars to {path}");
        return Task.CompletedTask;
    }
}

// Consumer that only reads: Works transparently with ANY IReadableStorage (LSP compliant)
public class DocumentAuditReader
{
    private readonly IReadableStorage _storage;

    public DocumentAuditReader(IReadableStorage storage)
    {
        _storage = storage;
    }

    public async Task<string> GetSummaryAsync(string path)
    {
        var content = await _storage.ReadAsync(path);
        return $"Length: {content.Length}";
    }
}
