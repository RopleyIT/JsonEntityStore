using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JsonEntityStore;

/// <summary>
/// Identify the multiplicity/cardinality of a
/// relation in one direction between two entities
/// </summary>

public enum Multiplicity { Unspecified, ZeroToOne, One, ZeroToMany, Many }

/// <summary>
/// Class to manage the association between two entities in a data model
/// </summary>
/// <typeparam name="S">The class at the source end of an association</typeparam>
/// <typeparam name="T">The class at the target end of an association</typeparam>

public class Association<S, T> : IID
    where S : IID, new() 
    where T : IID, new()
{
    /// <summary>
    /// An ID for the association so that it can also be persisted
    /// </summary>
    
    public long Id { get; set; }

    /// <summary>
    /// A documentation label describing the association in the
    /// forward direction, e.g. 'treats' in the association
    /// 'Each dentist treats zero or more patients'
    /// </summary>
    
    public string SourceToTargetLabel { get; init; } = string.Empty;

    /// <summary>
    /// A documentation label describing the association in the
    /// reverse direction, e.g. 'is treated by' in the association
    /// 'Each patient is treated by zero or one dentist'
    /// </summary>
    
    public string TargetToSourceLabel { get; init; } = string.Empty;

    /// <summary>
    /// The multiplicity of source objects per target object
    /// </summary>
    
    public Multiplicity SourceMultiplicity { get; init; }
    
    /// <summary>
    /// The multiplicity of target objects per source object
    /// </summary>
    
    public Multiplicity TargetMultiplicity { get; init; }

    /// <summary>
    /// Convert the association documentation into a readable sentence
    /// describing the association in the source to target direction
    /// </summary>
    
    public string ForwardDescription
        => typeof(S).Name + ' ' + SourceToTargetLabel
        + ' ' + MultiplicityAsString(TargetMultiplicity)
        + ' ' + typeof(T).Name;

    /// <summary>
    /// Convert the association documentation into a readable sentence
    /// describing the association in the target to source direction
    /// </summary>

    public string ReverseDescription
        => typeof(T).Name + ' ' + TargetToSourceLabel
        + ' ' + MultiplicityAsString(SourceMultiplicity)
        + ' ' + typeof(S).Name;

    /// <summary>
    /// Represent a multiplicity enum as a UML standard string
    /// </summary>
    /// <param name="ms">The enum mlutiplicity</param>
    /// <returns>The equivalent UML representation</returns>
    
    public static string MultiplicityAsString(Multiplicity ms)
        => ms switch
        {
            Multiplicity.ZeroToOne => "0..1",
            Multiplicity.One => "1",
            Multiplicity.ZeroToMany => "*",
            Multiplicity.Many => "1..*",
            _ => string.Empty
        };

    /// <summary>
    /// Represent the association as a readable string
    /// </summary>
    /// <returns>A string representation of the association</returns>

    public override string ToString() 
        => $"Each {ForwardDescription}, each {ReverseDescription}";

    private readonly List<Link> links = [];

    /// <summary>
    /// The current set of links held in this association
    /// </summary>
    
    public IReadOnlyList<Link> Links => links;

    /// <summary>
    /// Build a link between the two objects
    /// </summary>
    /// <param name="s">The source object</param>
    /// <param name="t">The target object</param>
    /// <exception cref="ArgumentException">Thrown 
    /// if the link between these two objects is 
    /// already present in the list of links for 
    /// this association</exception>

    public void Add(S? s, T? t)
    {
        if(!TryAdd(s, t))
            throw new ArgumentException
                ("Link between these two items already present");
    }

    /// <summary>
    /// Build a link between the two objects
    /// </summary>
    /// <param name="s">The source object</param>
    /// <param name="t">The target object</param>
    /// <returns>True if the link was added. False
    /// if a link was already present between this
    /// source and target.</returns>
    
    public bool TryAdd(S? s, T? t)
    {
        if (s is null || t is null)
            throw new ArgumentNullException
                (s==null?"s":"t", "Neither Source nor Target can be null");
        Link newLink = new(s, t);
        int index = links.BinarySearch(newLink);
        if (index < 0)
            links.Insert(~index, newLink);
        return index < 0;
    }

    /// <summary>
    /// Remove a link between two items that are assocated
    /// </summary>
    /// <param name="s">The source item</param>
    /// <param name="t">The target item</param>
    /// <exception cref="ArgumentException">Thrown if no
    /// link exists in this association between these
    /// two objects</exception>
    
    public void Remove(S s, T t)
    {
        if(!TryRemove(s, t))
            throw new ArgumentException
                ("Link between these two items does not exist");
    }

    /// <summary>
    /// Remove a link between these two items if
    /// a link exists between them
    /// </summary>
    /// <param name="s">The source item</param>
    /// <param name="t">The target item</param>
    /// <returns>True if successful, false if
    /// no such link exists</returns>
    
    public bool TryRemove(S s, T t)
    {
        Link newLink = new(s, t);
        int index = links.BinarySearch(newLink);
        if(index >= 0)
            links.RemoveAt(index);
        return index >= 0;
    }

    private List<T>? TargetCache = null;
    private List<S>? SourceCache = null;

    /// <summary>
    /// Find the list of objects at the other end
    /// of the association from source object 's'
    /// </summary>
    /// <param name="s">The source object</param>
    /// <returns>An iterator over the associated 
    /// list of target objects</returns>

    public IEnumerable<T> Targets(S s)
    {
        TargetCache ??= [.. links
            .Where(l => l.Source.Id == s.Id)
            .Select(l => (T)l.Target)];
        return TargetCache;
    }

    /// <summary>
    /// Find the list of objects at the other end
    /// of the association from target object 't'
    /// </summary>
    /// <param name="t">The target object</param>
    /// <returns>An iterator over the associated 
    /// list of source objects</returns>

    public IEnumerable<S> Sources(T t)
    {
        SourceCache ??= [.. links
            .Where(l => l.Target.Id == t.Id)
            .Select(l => (S)l.Source)];
        return SourceCache;
    }

    /// <summary>
    /// Check that the rules for multiplicity on the
    /// association are not currently violated
    /// </summary>
    /// <returns>An error message if in violation,
    /// or null if multiplicity in range</returns>

    public string? MultiplicityError()
    {
        StringBuilder sb = new();
        (int min, int max) = MultiplicityRange(SourceMultiplicity); 
        foreach(var g in (links.GroupBy(l => l.Target.Id))
            .Where(g => g.Count() > max || g.Count() < min))
            sb.AppendLine
                ($"Target Id {g.Key} has {g.Count()} links, " +
                $"violating range {MultiplicityAsString(SourceMultiplicity)}");
        
        (min, max) = MultiplicityRange(TargetMultiplicity);
        foreach (var g in (links.GroupBy(l => l.Source.Id))
            .Where(g => g.Count() > max || g.Count() < min))
            sb.AppendLine
                ($"Source Id {g.Key} has {g.Count()} links, " +
                $"violating range {MultiplicityAsString(TargetMultiplicity)}");
        if (sb.Length > 0)
            sb.AppendLine($"for association '{ToString}'.");
        return sb.Length == 0 ? null : sb.ToString();
    }

    private static (int min, int max) MultiplicityRange(Multiplicity m)
        => m switch
        {
            Multiplicity.ZeroToOne => (0, 1),
            Multiplicity.One => (1, 1),
            Multiplicity.Many => (1, int.MaxValue),
            _ => (0, int.MaxValue)
        };
}
