using JsonEntityStore;

namespace EntityStoreMsTests;

public class TestClass : IID
{
    public long Id { get; set; }
    public int AnInt { get; set; }
    public double ADouble { get; set; }
    public string? AString { get; set; }
    public DateTime ADate { get; set; }
}
