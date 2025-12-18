using JsonEntityStore;

namespace EntityStoreMsTests;

[TestClass]
public class StorageTests
{
    string tmpFolder = string.Empty;

    [TestInitialize]
    public void Setup()
    {
        DeleteTmpFiles();
    }

    [TestCleanup]
    public void TearDown()
    {
        DeleteTmpFiles();
    }

    private void DeleteTmpFiles()
    {
        tmpFolder = Path.GetTempPath();
        string tmpPath = Path.Combine(tmpFolder,
            "EntityStoreMsTests.TestClass.json");
        if (File.Exists(tmpPath))
            File.Delete(tmpPath);
        tmpPath += ".zip";
        if (File.Exists(tmpPath))
            File.Delete(tmpPath);
    }

    [TestMethod]
    public void CanConstruct()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        Assert.IsNotNull(storage);
    }

    [TestMethod]
    public void CanConstructZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        Assert.IsNotNull(storage);
    }

    [TestMethod]
    public void CanCreateNew()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        var tc2 = storage.New();
        Assert.IsNotNull(tc);
        Assert.IsNotNull(tc2);
        Assert.IsLessThan(tc2.Id, tc.Id);
    }

    [TestMethod]
    public void CanAddNew()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        IdAllocator idAlloc = storage.IdAllocator;
        long lowerId = idAlloc.TickBasedId();
        TestClass tc = storage.New();
        TestClass tc2 = storage.New();
        long upperId = idAlloc.TickBasedId();
        Assert.Contains(tc, storage.All);
        Assert.IsTrue(Object.ReferenceEquals(storage.Find(tc2.Id), tc2));
        Assert.IsTrue(tc.Id > lowerId && tc.Id < tc2.Id);
        Assert.IsLessThan(upperId, tc2.Id);
    }

    [TestMethod]
    public void CanCreateNewZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        IdAllocator idAlloc = storage.IdAllocator;
        long lowerId = idAlloc.TickBasedId();
        var tc = storage.New();
        var tc2 = storage.New();
        long upperId = idAlloc.TickBasedId();
        Assert.IsNotNull(tc);
        Assert.IsTrue(tc.Id > lowerId && tc.Id < tc2.Id);
        Assert.IsLessThan(upperId, tc2.Id);
    }

    [TestMethod]
    public void CanSave()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        Assert.IsTrue(File.Exists(Path.Combine
            (tmpFolder, "EntityStoreMsTests.TestClass.json")));
    }

    [TestMethod]
    public void CanSaveZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        Assert.IsTrue(File.Exists(Path.Combine
            (tmpFolder, "EntityStoreMsTests.TestClass.json.zip")));
    }

    [TestMethod]
    public void CanRead()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, false);
        Assert.AreEqual(2, storage.Count());
        Assert.HasCount(2, storage.All);
        Assert.AreEqual(42, storage.All[0].AnInt);
        Assert.AreEqual(new DateTime(2000, 4, 9, 13, 59, 59),
            storage.Last().ADate);
    }

    [TestMethod]
    public void CanFind()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, false);
        var foundT = storage.Find(tc2.Id);
        Assert.IsNotNull(foundT);
        Assert.AreEqual(1.62e-19, foundT.ADouble);
    }

    [TestMethod]
    public void CanReadZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, true);
        Assert.AreEqual(2, storage.Count());
        Assert.HasCount(2, storage.All);
        Assert.AreEqual(42, storage.All[0].AnInt);
        Assert.AreEqual(new DateTime(2000, 4, 9, 13, 59, 59),
            storage.Last().ADate);
    }

    [TestMethod]
    public void CanFindZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, true);
        var foundT = storage.Find(tc2.Id);
        Assert.IsNotNull(foundT);
        Assert.AreEqual(1.62e-19, foundT.ADouble);
    }

    [TestMethod]
    public void CanDelete()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, false);
        var foundT = storage.Find(tc2.Id);
        Assert.IsNotNull(storage.Find(tc2.Id));
        storage.Delete(foundT!);
        Assert.HasCount(1, storage.All);
        Assert.IsNotNull(storage.Find(tc.Id));
        Assert.IsNull(storage.Find(tc2.Id));
    }

    [TestMethod]
    public void CanAccessAsEnumerable()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, false);
        var foundT = storage.Where(t => t.Id == tc2.Id).FirstOrDefault();
        Assert.IsNotNull(foundT);
        storage.Delete(foundT!);
        Assert.AreEqual(1, storage.Count());
        Assert.IsNotNull(storage.Find(tc.Id));
        Assert.IsNull(storage.Where(t => t.Id == tc2.Id).FirstOrDefault());
    }

    [TestMethod]
    public void CanDeleteZip()
    {
        var storage = new Storage<TestClass>(tmpFolder, true);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, true);
        var foundT = storage.Find(tc2.Id);
        Assert.IsNotNull(foundT);
        storage.Delete(foundT!);
        Assert.HasCount(1, storage.All);
        Assert.IsNotNull(storage.Find(tc.Id));
        Assert.IsNull(storage.Find(tc2.Id));
    }

    [TestMethod]
    public void CanDeleteById()
    {
        var storage = new Storage<TestClass>(tmpFolder, false);
        var tc = storage.New();
        tc.AnInt = 42;
        tc.ADate = DateTime.Today;
        tc.ADouble = 3.1415926535;
        tc.AString = "Quick brown fox";
        var tc2 = storage.New();
        tc2.AnInt = 21;
        tc2.ADate = new DateTime(2000, 4, 9, 13, 59, 59);
        tc2.ADouble = 1.62e-19;
        tc2.AString = "Cat in the hat";
        storage.Save();
        storage = new Storage<TestClass>(tmpFolder, false);
        storage.Delete(tc.Id);
        Assert.HasCount(1, storage.All);
        Assert.IsNull(storage.Find(tc.Id));
        Assert.IsNotNull(storage.Find(tc2.Id));
    }
}