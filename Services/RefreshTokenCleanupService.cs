using BookADoc.Api.Data;
using Microsoft.EntityFrameworkCore;

public class RefreshTokenCleanupService : BackgroundService
{
  private readonly IServiceScopeFactory _scopes;
  public RefreshTokenCleanupService(IServiceScopeFactory scopes) => _scopes = scopes;

  protected override async Task ExecuteAsync(CancellationToken ct)
  {
    while (!ct.IsCancellationRequested)
    {
      try
      {
        using var scope = _scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cutoff = DateTime.UtcNow.AddDays(-7);
        await db.RefreshTokens
          .Where(t => t.ExpiresAt < cutoff)
          .ExecuteDeleteAsync(ct);
      }
      catch (Exception ex) when (ex is not OperationCanceledException)
      {
        Console.WriteLine($"Refresh token cleanup failed: {ex.Message}");
      }

      await Task.Delay(TimeSpan.FromHours(24), ct);
    }
  }
}