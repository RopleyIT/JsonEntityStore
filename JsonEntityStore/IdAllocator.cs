using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace JsonEntityStore;

/// <summary>
/// Manage the thread-safe allocation of
/// IDs of  varying types and lengths.
/// </summary>

public class IdAllocator
{
    const ulong primitivePoly64 = 0xD6C9_E91A_CA64_9ADCUL; // Poly is 0x1_AD93_D235_94C9_35A9
    const long primitivePoly63 = 0x4000_0000_0000_877A; // Poly is 0x8000_0000_0001_0EF5
    const uint primitivePoly32 = 0xC402_3E25U; // Poly is 0x1_8804_7C4B
    const int primitivePoly31 = 0x4000_1071; // Poly is 0x8000_20E3
    // const ulong seed64 = 0x5CA3_9681_0F7E_DB24UL;
    const ulong seed = 0x0F7E_DB24U;

    private readonly Lock lockObject = new();
    private ulong nextId = 0;

    /// <summary>
    /// Shared implementation of incremental counter ID
    /// </summary>
    /// <param name="mask">The bit pattern for the maximum
    /// permitted ID before overflow</param>
    /// <returns>The next unique ID</returns>
    /// <exception cref="InvalidOperationException">Overflow
    /// of the allocated ID has occurred</exception>
    
    private ulong NextSequentialId(ulong mask)
    {
        lock (lockObject)
        {
            if (nextId == mask)
                throw new InvalidOperationException("Overflow of ID");
            return ++nextId;
        }
    }

    /// <summary>
    /// Shared implementation of pseudo-random
    /// sequence generated ID
    /// </summary>
    /// <param name="primPoly">The minimal
    /// binary polynomial used for feedback
    /// taps when generating the maximal
    /// length sequence of pseudo-random
    /// values</param>
    /// <returns>The next value in the pseudo-
    /// random sequence of IDs</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the sequence wraps around to its
    /// initial value thereby no longer generating
    /// unique values</exception>
    
    private ulong NextScrambledId(ulong primPoly)
    {
        lock (lockObject)
        {
            if (nextId == 0)
                nextId = seed;
            if ((nextId & 1UL) != 0)
                nextId = (nextId >> 1) ^ primPoly;
            else
                nextId >>= 1;
            if(nextId == seed)
                throw new InvalidOperationException
                    ("Overflow of scrambled ID");
            return nextId;
        }
    }

    /// <summary>
    /// 64 bit unsigned ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public ulong NextUlongId()
        => NextSequentialId(ulong.MaxValue);

    /// <summary>
    /// 64 bit scrambled unsigned ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public ulong NextScrambledUlongId()
        => NextScrambledId(primitivePoly64);

    /// <summary>
    /// 63 bit ID allocator
    /// </summary>
    /// <returns>A new ID as a positive long integer
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public long NextLongId()
        => (long)NextSequentialId(long.MaxValue);

    /// <summary>
    /// 63 bit scrambled ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public long NextScrambledLongId()
        => (long)NextScrambledId(primitivePoly63);

    /// <summary>
    /// 32 bit unsigned ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public uint NextUintId()
        => (uint)NextSequentialId(uint.MaxValue);

    /// <summary>
    /// 32 bit scrambled unsigned ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public uint NextScrambledUintId()
        => (uint)NextScrambledId(primitivePoly32);

    /// <summary>
    /// 31 bit ID allocator
    /// </summary>
    /// <returns>A new ID as a positive long integer
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public int NextIntId()
       => (int)NextSequentialId(int.MaxValue);

    /// <summary>
    /// 31 bit scrambled ID allocator
    /// </summary>
    /// <returns>A new ID</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown on overflow of ID value</exception>

    public int NextScrambledIntId()
        => (int)NextScrambledId(primitivePoly31);

    /// <summary>
    /// Generate a unique ID based on the current UTC time
    /// in ticks. If multiple IDs are requested within the
    /// granularity of one clock cycle (which will be multiple
    /// ticks of a DateTime object), the ID is incremented
    /// to become unique.
    /// </summary>
    /// <returns>A unique ID (until the end of year 9999)</returns>
    /// <exception cref="InvalidOperationException">Thrown if the
    /// allocated ID overflows a long int</exception>

    public long TickBasedId()
    {
        ulong ticks = (ulong)DateTime.UtcNow.Ticks;
        lock (lockObject)
        {
            nextId = Math.Max(nextId + 1, ticks);
            if (nextId > long.MaxValue)
                throw new InvalidOperationException
                    ("Overflow of tick-based ID");
            return (long)nextId;
        }
    }
}