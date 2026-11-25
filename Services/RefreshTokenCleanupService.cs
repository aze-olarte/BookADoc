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
      using (var scope = _scopes.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cutoff = DateTime.UtcNow.AddDays(-7);
        await db.RefreshTokens
          .Where(t => t.ExpiresAt < cutoff)
          .ExecuteDeleteAsync(ct);
      }
      await Task.Delay(TimeSpan.FromHours(24), ct);
    }
  }
}