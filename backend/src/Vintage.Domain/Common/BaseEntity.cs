namespace Vintage.Domain.Common;

/// <summary>Base type for persisted entities with audit timestamps (set automatically by the DbContext).</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public enum PublishStatus { Draft = 0, Published = 1 }
