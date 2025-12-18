using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace JsonEntityStore;

/// <summary>
/// Storage manager for the class T. Note that the
/// class must implement the IID interface, and must
/// contain simple data type properties compatible
/// with System.Text.Json serialization.
/// </summary>
/// <typeparam name="T">The property-rich data type
/// to be serialized</typeparam>

public class Storage<T> : IComparer<T>, 
    IEnumerable<T> where T : IID, new()
{
    readonly string storageFolder;
    readonly bool useZip;
    
    /// <summary>
    /// The identity provider, made public so that it can
    /// be shared between storages. Each storage can have its
    /// own separate allocator though, as IDs need only be
    /// unique within their own class
    /// </summary>
    
    public IdAllocator IdAllocator { get; init; }

    /// <summary>
    /// Constructor. Must associate a storage
    /// with a folder into which the objects
    /// are persisted as JSON files.
    /// </summary>
    /// <param name="folder">The folder where the
    /// objects are stored</param>
    /// <param name="zipped">True to store the data in a
    /// zip file, false for a pure JSON file</param>

    public Storage(string folder, bool zipped, IdAllocator? idSource = null)
    {
        if (idSource is not null)
            IdAllocator = idSource;
        else
            IdAllocator = new();

        useZip = zipped;
        if (!Directory.Exists(folder))
            throw new ArgumentException
                ($"Folder {folder} does not exist");
        storageFolder = folder;
        All = Read();
    }

    /// <summary>
    /// Get the entire table of objects
    /// </summary>
    /// <returns>The sorted list of all
    /// entities of type T in the collection
    /// </returns>

    public List<T> All { get; init; }
    
    /// <summary>
    /// Compare two nullable objects of type T. Accommodates
    /// null reference comparisons using the specified rules
    /// from the .NET core documentation, i.e. null objects
    /// are less than any non-null object, and two nulls
    /// are considered equal, thus returning 0 from the
    /// comparison function. This code is written so that
    /// it can be used for both signed and unsigned types
    /// for the Id property of T.
    /// </summary>
    /// <param name="x">Leftmost T& to be compared</param>
    /// <param name="y">Rightmost T& to be compared</param>
    /// <returns> Greater than zero if x > y, < 0 if y > x,
    /// 0 if considered equal.</returns>

    public int Compare(T? x, T? y) => IID.Compare(x, y);

    private List<T> Read()
    {
        if (useZip)
            return ReadZip();
        else if (File.Exists(ClassStoragePath))
        {
            using var tr = new FileStream(ClassStoragePath,
                FileMode.Open, FileAccess.Read, FileShare.None);
            return ReadJson(tr);
        }
        return [];
    }

    private List<T> ReadZip()
    {
        string classZipPath = ClassStoragePath + ".zip";
        if (File.Exists(classZipPath))
        {
            using ZipArchive zf = ZipFile
                .OpenRead(classZipPath);
            ZipArchiveEntry? ze = zf.Entries.FirstOrDefault();
            if (ze != null)
            {
                using Stream s = ze.Open();
                return ReadJson(s);
            }
        }
        return [];
    }

    private static readonly JsonSerializerOptions options = new()
    {
        // Ensure that reflection-based deserialization is used

        TypeInfoResolver = new DefaultJsonTypeInfoResolver()
    };

    private List<T> ReadJson(Stream reader)
    {
        var tList = JsonSerializer.Deserialize<List<T>>(reader, options);
        if (tList != null)
            tList.Sort(this);
        else
            tList = [];
        return tList;
    }

    /// <summary>
    /// Search for the entity that has the supplied ID.
    /// This function uses a binary search, so is very
    /// efficient for looking up an object from the list.
    /// </summary>
    /// <param name="id">The ID for the entity we seek
    /// </param>
    /// <returns>The object that has the supplied unique
    /// ID, or null if the ID is not found in the
    /// collection</returns>

    public T? Find(long id)
    {
        int index = All.BinarySearch
            (new T { Id = id }, this);
        if (index >= 0)
            return All[index];
        else return default;
    }

    /// <summary>
    /// Flush all changes out to the folder where
    /// these entities are persisted
    /// </summary>

    public void Save()
    {
        if (useZip)
            SaveZip();
        else
        {
            using var writer = new FileStream(ClassStoragePath,
                FileMode.Create, FileAccess.Write, FileShare.None);
            SaveJson(writer);
        }
    }

    private string ClassStoragePath =>
        Path.Combine(storageFolder, $"{typeof(T).FullName}.json");

    private void SaveZip()
    {
        using FileStream zipFile = new(ClassStoragePath + ".zip", FileMode.Create);
        using ZipArchive archive = new(zipFile, ZipArchiveMode.Update);
        ZipArchiveEntry zipEntry = archive.CreateEntry(ClassStoragePath);
        using var writer = zipEntry.Open();
        SaveJson(writer);
    }

    private static readonly JsonSerializerOptions JsonWriteIndented 
        = new() { WriteIndented = true };
    
    private void SaveJson(Stream writer) 
        => JsonSerializer.Serialize<List<T>>
            (writer, All, JsonWriteIndented);

    /// <summary>
    /// Add an object to the persisted collection
    /// if it was not already in the collection
    /// </summary>
    /// <param name="t">The object to be added</param>
    /// <returns>True if added, false if already
    /// present in the collection</returns>
    
    public T New()
    {
        T t = new() { Id = IdAllocator.TickBasedId() };
        All.Add(t);
        return t;
    }

    /// <summary>
    /// Delete the object from the collection. If the
    /// object is not in the collection, we silently
    /// return without error.
    /// </summary>
    /// <param name="t">The object to be deleted.
    /// Note that it must be the actual object
    /// in the collection, not just an object
    /// with the same ID.</param>

    public void Delete(T t) => All.Remove(t);

    /// <summary>
    /// Delete an object from the collection
    /// by its ID. 
    /// </summary>
    /// <param name="i"></param>

    public void Delete(long i)
    {
        T? t = All.FirstOrDefault(ti => ti.Id == i);
        if (t != null)
            Delete(t);
    }

    /// <summary>
    /// Enumerating the storage object enumerates
    /// the list of items of the storage's class
    /// </summary>
    /// <returns>AN enumerable of the items in this
    /// storage's class</returns>
    
    public IEnumerator<T> GetEnumerator() => All.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => All.GetEnumerator();
}
