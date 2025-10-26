using System;

namespace KuroCMS.Heart.Models;

public class Tag : BaseEntity
{
  public string? Name { get; set; }
  public string? Slug { get; set; }

  public virtual ICollection<PostTag>? PostTags { get; set; }
}

public class PostTag
{
  public Guid PostId { get; set; }
  public virtual Post? Post { get; set; }

  public Guid TagId { get; set; }
  public virtual Tag? Tag { get; set; }
}
