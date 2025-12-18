using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JsonEntityStore
{
    /// <summary>
    /// Describe one instance of a link between objects
    /// of two classes. Links are members of an association.
    /// </summary>
    /// <param name="src">The source object</param>
    /// <param name="tgt">The target object</param>

    public class Link(IID src, IID tgt) : IComparable<Link>
    {
        public IID Source { get; init; } = src;
        public IID Target { get; init; } = tgt;

        /// <summary>
        /// Ordering comparison for two Links.
        /// Two null items are considered equal.
        /// A null item is considered to be less
        /// than a non-null item.
        /// </summary>
        /// <param name="other">The item this
        /// object is being compared to</param>
        /// <returns>Positive value if other is
        /// greater than this, negative if less,
        /// zero if considered equal</returns>

        public int CompareTo(Link? other)
        {
            int result = IID.Compare(Source, other?.Source);
            if( result == 0)
                result = IID.Compare(Target, other?.Target);
            return result;
        }
    }
}
