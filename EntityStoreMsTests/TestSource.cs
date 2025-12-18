using JsonEntityStore;

namespace EntityStoreMsTests;

public class TestSource : IID
{
    public long Id { get; set; }
    public string? SrcName { get; set; }
}
