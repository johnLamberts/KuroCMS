using KuroCMS.Heart.Models;
using Microsoft.EntityFrameworkCore;

namespace KuroCMS.Heart;

public class KuroDBContext(DbContextOptions<KuroDBContext> options) : DbContext(options)
{
  public DbSet<Post> Posts { get; set; }
  public DbSet<Category> Categories { get; set; }
  public DbSet<Tag> Tags { get; set; }
  public DbSet<User> Users { get; set; }
  public DbSet<PostCategory> PostCategories { get; set; }
  public DbSet<PostTag> PostTags { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // Configure Post
    modelBuilder.Entity<Post>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
      entity.Property(e => e.Slug).IsRequired().HasMaxLength(500);
      entity.HasIndex(e => e.Slug).IsUnique();
      entity.Property(e => e.Content).IsRequired();

      entity.HasOne(e => e.Author)
            .WithMany(u => u.Posts)
            .HasForeignKey(e => e.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    });

    // Configure Category
    modelBuilder.Entity<Category>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
      entity.Property(e => e.Slug).IsRequired().HasMaxLength(200);
      entity.HasIndex(e => e.Slug).IsUnique();
    });

    // Configure Tag
    modelBuilder.Entity<Tag>(entity =>
    {
      entity.HasKey(e => e.Id);
      entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
      entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
      entity.HasIndex(e => e.Slug).IsUnique();
    });

    // Configure User
    modelBuilder.Entity<User>(entity =>
     {
       entity.HasKey(e => e.Id);
       entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
       entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
       entity.HasIndex(e => e.Username).IsUnique();
       entity.HasIndex(e => e.Email).IsUnique();
     });

    // Configure many-to-many Post Category

  }
}
