namespace SolidExamples.InterfaceSegregation;

// ==========================================
// ❌ BAD: Fat Interface forces dummy implementations
// ==========================================

public record Document(string Title, byte[] Content);

public interface IMultiFunctionDevice
{
    void Print(Document doc);
    void Scan(Document doc);
    void Fax(Document doc);
    void Staple(Document doc);
}

public class SimpleDeskPrinter : IMultiFunctionDevice
{
    public void Print(Document doc) => Console.WriteLine($"Printing: {doc.Title}");

    // Forced to implement methods it cannot perform:
    public void Scan(Document doc) => throw new NotSupportedException();
    public void Fax(Document doc) => throw new NotSupportedException();
    public void Staple(Document doc) => throw new NotSupportedException();
}

// ==========================================
// ✅ GOOD: Lean, segregated interfaces
// ==========================================

public interface IPrinter
{
    void Print(Document doc);
}

public interface IScanner
{
    void Scan(Document doc);
}

public interface IFax
{
    void Fax(Document doc);
}

// Simple printer only implements what it supports
public class EcoDeskPrinter : IPrinter
{
    public void Print(Document doc) => Console.WriteLine($"[ECO-PRINT] {doc.Title}");
}

// All-in-one printer implements multiple targeted interfaces
public class EnterpriseOfficeStation : IPrinter, IScanner, IFax
{
    public void Print(Document doc) => Console.WriteLine($"[LASER-PRINT] {doc.Title}");
    public void Scan(Document doc) => Console.WriteLine($"[OPTICAL-SCAN] {doc.Title}");
    public void Fax(Document doc) => Console.WriteLine($"[SECURE-FAX] {doc.Title}");
}

// Client only depends on the exact interface needed
public class PrintJobManager
{
    private readonly IPrinter _printer;

    public PrintJobManager(IPrinter printer)
    {
        _printer = printer;
    }

    public void RunPrint(Document doc)
    {
        _printer.Print(doc);
    }
}
