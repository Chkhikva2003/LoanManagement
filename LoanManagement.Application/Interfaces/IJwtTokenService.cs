using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(AppUser user);
}
