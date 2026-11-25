using BookADoc.Api.Models;

public class RefreshToken
{
  public int Id { get; set; }
  public int UserId { get; set; }
  public User User { get; set; } = default!;
  public string TokenHash { get; set; } = default!;
  public DateTime CreatedAt { get; set; }
  public DateTime ExpiresAt { get; set; }
  public DateTime? RevokedAt { get; set; }
  public string? ReplacedByTokenHash { get; set; }
}