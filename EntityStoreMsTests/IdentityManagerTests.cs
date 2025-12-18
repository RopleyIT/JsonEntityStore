using JsonEntityStore;

namespace EntityStoreMsTests;

[TestClass]
public class IdentityManagerTests
{
    [TestMethod]
    public void CanCreateIdentityManager()
    {
        IdentityManager idm = new();
        Assert.IsInstanceOfType<IdentityManager>(idm);
    }

    [TestMethod]
    public void CanAllocateUniqueIds()
    {
        IdentityManager idm = new();
        object o1 = new();
        object o2 = new();
        Assert.AreNotEqual
            (idm.IdForObject(o2), idm.IdForObject(o1));
    }

    [TestMethod]
    public void FindsObjectsById()
    {
        IdentityManager idm = new();
        object o1 = new();
        object t1 = new TestClass
        {
            ADate = new DateTime(2024, 12, 25),
            ADouble = 1.62e-19,
            AnInt = 42,
            AString = "hello",
            Id = 999
        };
        long o1id = idm.IdForObject(o1);
        long t1id = idm.IdForObject(t1);
        object? oa = idm.ObjectForId<object>(o1id);
        object? ob = idm.ObjectForId<TestClass>(t1id);
        Assert.IsInstanceOfType<TestClass>(ob);
        Assert.IsNotNull(oa);
        Assert.IsTrue(object.ReferenceEquals(oa, o1));
        Assert.IsTrue(object.ReferenceEquals(ob, t1));
    }

    [TestMethod]
    public void IncorrectClassFetchesNullRef()
    {
        IdentityManager idm = new();
        object o1 = new();
        object t1 = new TestClass
        {
            ADate = new DateTime(2024, 12, 25),
            ADouble = 1.62e-19,
            AnInt = 42,
            AString = "hello",
            Id = 999
        };
        long o1id = idm.IdForObject(o1);
        long t1id = idm.IdForObject(t1);
        TestClass? oa = idm.ObjectForId<TestClass>(o1id);
        TestClass? ob = idm.ObjectForId<TestClass>(t1id);
        Assert.IsInstanceOfType<TestClass>(ob);
        Assert.IsNull(oa);
        Assert.IsTrue(object.ReferenceEquals(ob, t1));
    }

    [TestMethod]
    public void CanRemoveObjectsById()
    {
        IdentityManager idm = new();
        object o1 = new();
        object t1 = new TestClass
        {
            ADate = new DateTime(2024, 12, 25),
            ADouble = 1.62e-19,
            AnInt = 42,
            AString = "hello",
            Id = 999
        };
        long o1id = idm.IdForObject(o1);
        long t1id = idm.IdForObject(t1);
        Assert.IsTrue(idm.Remove(o1id));
        Assert.IsTrue(idm.Remove(t1id));
        Assert.IsFalse(idm.Remove(o1id));
        Assert.IsFalse(idm.Remove(t1id));
    }

    [TestMethod]
    public void CanRemoveObjectsByReference()
    {
        IdentityManager idm = new();
        object o1 = new();
        object t1 = new TestClass
        {
            ADate = new DateTime(2024, 12, 25),
            ADouble = 1.62e-19,
            AnInt = 42,
            AString = "hello",
            Id = 999
        };
        _ = idm.IdForObject(o1);
        _ = idm.IdForObject(t1);
        Assert.IsTrue(idm.Remove(t1));
        Assert.IsTrue(idm.Remove(o1));
        Assert.IsFalse(idm.Remove(t1));
        Assert.IsFalse(idm.Remove(o1));
    }
}
