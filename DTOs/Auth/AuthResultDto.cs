using BookADoc.Api.DTOs.Auth;

namespace Bookadoc.Api.DTOs.Auth;

public record AuthResult(AuthResponseDto Response, string RefreshToken, DateTime RefreshExpiresAt);