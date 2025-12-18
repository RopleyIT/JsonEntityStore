using JsonEntityStore;

namespace EntityStoreMsTests;

[TestClass]
public class AssociationTests
{
    Association<TestSource, TestClass>? assoc;
    TestSource? source;
    TestClass? target;

    [TestInitialize]
    public void Setup()
    {
        assoc = new()
        {
            SourceToTargetLabel = "owns",
            TargetToSourceLabel = "is owned by",
            SourceMultiplicity = Multiplicity.One,
            TargetMultiplicity = Multiplicity.Many
        };
        source = new() { Id = 1, SrcName = "Source 1" };
        target = new() { Id = 2, AString = "Target 1" };
    }

    [TestMethod]
    public void CanCreate()
    {
        Assert.IsInstanceOfType<Association<TestSource, TestClass>>(assoc);
    }

    [TestMethod]
    public void CanAssociate()
    {
        assoc?.Add(source, target);
        Assert.AreEqual(1, assoc?.Links.Count);
    }

    [TestMethod]
    public void TargetsCanBeRetrieved()
    {
        assoc?.Add(source, target);
        Assert.AreEqual(1, assoc?.Targets(source!).Count());
        Assert.AreEqual("Target 1", assoc?.Targets(source!).First().AString);
    }

    [TestMethod]
    public void SourcesCanBeRetrieved()
    {
        assoc?.Add(source, target);
        Assert.AreEqual(1, assoc?.Sources(target!).Count());
        Assert.AreEqual("Source 1", assoc?.Sources(target!).First().SrcName);
    }

    [TestMethod]
    public void AssociationCanBeRemoved()
    {
        assoc?.Add(source!, target!);
        Assert.AreEqual(1, assoc?.Links.Count);
        Assert.AreEqual(1, assoc!.Links[0].Source.Id);
        Assert.AreEqual(2, assoc!.Links[0].Target.Id);
        assoc.Remove(source!, target!);
        Assert.IsEmpty(assoc!.Links);
    }

    [TestMethod]
    [DataRow(Multiplicity.One, Multiplicity.One, true)]
    [DataRow(Multiplicity.One, Multiplicity.ZeroToOne, true)]
    [DataRow(Multiplicity.One, Multiplicity.ZeroToMany, false)]
    [DataRow(Multiplicity.One, Multiplicity.Many, false)]
    public void MultiplicityCheckWorks(Multiplicity ms, Multiplicity mt, bool error)
    {
        TestClass target2 = new() { Id = 3, AString = "Target 3" };
        assoc = new()
        {
            SourceToTargetLabel = "owns",
            TargetToSourceLabel = "is owned by",
            SourceMultiplicity = ms,
            TargetMultiplicity = mt
        };
        assoc?.Add(source, target);
        assoc?.Add(source, target2);
        string? check = assoc?.MultiplicityError();
        Assert.AreEqual(error, check is not null);
    }
}
