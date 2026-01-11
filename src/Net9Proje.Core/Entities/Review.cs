namespace Net9Proje.Core.Entities;

public class Review : BaseEntity
{
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    
    // Foreign Keys
    public int UserId { get; set; }
    public int ProductId { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
