namespace KuroCMS.Heart.Models;

public class User : BaseEntity
{
  public string? Username { get; set; }
  public string? Email { get; set; }
  public string? PasswordHash { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? Avatar { get; set; }
  public UserRole Role { get; set; } = UserRole.Author;
  public bool isActive { get; set; } = true;

  public virtual ICollection<Post>? Posts { get; set; }



  public enum UserRole
  {
    Admin,
    Editor,
    Author,
    Contributor,
  }
}
