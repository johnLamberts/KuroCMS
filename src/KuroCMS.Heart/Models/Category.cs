namespace KuroCMS.Heart.Models;

public class Category : BaseEntity
{
  public string? Name { get; set; }
  public string? Slug { get; set; }
  public string? Description { get; set; }
  public int SortOrder { get; set; }

  public virtual ICollection<PostCategory>? PostCategories { get; set; }

}

public class PostCategory
{
  public Guid PostId { get; set; }
  public virtual Post? Post { get; set; }

}
