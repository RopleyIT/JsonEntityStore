using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JsonEntityStore;

/// <summary>
/// Manage the relationship/allocation of unique
/// IDs to objects for use when storing and
/// restoring an object graph
/// </summary>

public class IdentityManager
{
    private readonly IdAllocator idAllocator = new();

    public long UniqueId 
        => idAllocator.TickBasedId();

    readonly Dictionary<long, object> idMap = [];
    readonly Dictionary<object, long> objectMap = [];

    /// <summary>
    /// Given an object instance, look up its
    /// unique object ID. Allocates a unique
    /// object ID if it has not been referenced
    /// already.
    /// </summary>
    /// <param name="o">The object for which we 
    /// need the ID</param>
    /// <returns>The unique ID for the object
    /// </returns>
    
    public long IdForObject(object o)
    {
        if (objectMap.TryGetValue(o, out long key))
            return key;
        else
        {
            long newId = UniqueId;
            lock (objectMap)
            {
                idMap.Add(newId, o);
                objectMap.Add(o, newId);
            }
            return newId;
        }
    }

    /// <summary>
    /// Find the object associated with an ID
    /// </summary>
    /// <typeparam name="T">The type of the object
    /// </typeparam>
    /// <param name="idVal">The ID for the object
    /// being looked up</param>
    /// <returns>The object, cast to the correct type.
    /// If the object does not have the class specified,
    /// null is returned.
    /// </returns>
    
    public T? ObjectForId<T>(long idVal) where T : class
    {
        if (idMap.TryGetValue(idVal, out object? t))
            return t as T;
        else
            return default;
    }

    /// <summary>
    /// Remove an object and its ID 
    /// from the identity manager
    /// </summary>
    /// <param name="idVal">The ID of the object
    /// to remove</param>
    /// <returns>True if removed, false
    /// if not found</returns>
    
    public bool Remove(long idVal)
    {
        object? o = ObjectForId<object>(idVal);
        if(o != null)
        {
            lock (objectMap)
            {
                objectMap.Remove(o);
                idMap.Remove(idVal);
            }
            return true;
        }
        return false;
    }

    /// <summary>
    /// Remove an object from
    /// the identity manager
    /// </summary>
    /// <param name="t">A reference to
    /// the object to be removed</param>
    /// <returns>True if successful, false
    /// if not found</returns>
    
    public bool Remove(object t)
    {
        lock (objectMap)
        {
            if (objectMap.TryGetValue(t, out long idVal))
            {
                objectMap.Remove(t);
                idMap.Remove(idVal);
                return true;
            }
        }
        return false;
    }
}
