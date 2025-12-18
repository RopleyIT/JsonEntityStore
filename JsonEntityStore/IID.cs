using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonEntityStore;

/// <summary>
/// All classes whose objects are to be stored into
/// a Storage of T instance must implement this
/// interface. It provides the unique ID to be
/// used as a primary key for the object.
/// </summary>

public interface IID
{
    /// <summary>
    /// A unique ID for an object, used for persistence
    /// </summary>
    
    public long Id { get; set; }

    /// <summary>
    /// Compare two IID instances for sort order
    /// </summary>
    /// <param name="x">The first item in the comparison</param>
    /// <param name="y">The second item being compared</param>
    /// <returns>Positive if x earlier than y, negative if x 
    /// later than y, 0 if same</returns>
    
    public static int Compare(IID? x, IID? y)
    {
        if (x == null)
            return y == null ? 0 : -1;
        if (y == null)
            return 1;
        if (x.Id > y.Id)
            return 1;
        return x.Id == y.Id ? 0 : -1;
    }

}
