using System;

namespace KuroCMS.Heart.Models
{
  public abstract class BaseEntity
  {
  public Guid Id { get; set; } = Guid.NewGuid();

  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

  public DateTime? ModifiedDate { get; set; }
  public string? CreatedBy { get; set; }
  public string? ModifiedBy { get; set; }

  public bool isDeleted { get; set; } = false;
    
  }
}

