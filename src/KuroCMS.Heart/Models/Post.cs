namespace KuroCMS.Heart.Models;

public class Post : BaseEntity
{
  public string? Title { get; set; }
  public string? Slug { get; set; }
  public string? Content { get; set; }

  public string? Excerpt { get; set; }

  public string? FeaturedImage { get; set; }


  public PostStatus Status { get; set; } = PostStatus.Draft;
  public DateTime? PublishedDate { get; set; }
  public string? AuthorId { get; set; }

  // Navigation Props
  public virtual User? Author { get; set; }
  public virtual ICollection<PostCategory>? PostCategories { get; set; }
  public virtual ICollection<PostTag>? PostTags { get; set; }


  public enum PostStatus
  {
    Draft,
    Published,
    Archived
  }
}
