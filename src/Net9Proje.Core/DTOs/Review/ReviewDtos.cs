namespace Net9Proje.Core.DTOs.Review;

public class ReviewCreateDto
{
    public int Rating { get; set; } // 1-5
    public string Comment { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int ProductId { get; set; }
}

public class ReviewUpdateDto
{
    public int? Rating { get; set; }
    public string? Comment { get; set; }
}

public class ReviewResponseDto
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
