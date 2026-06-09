using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces;

public interface IAppUserRepository : IRepository<AppUser>
{
    Task<AppUser?> GetByUsernameAsync(string username);
}

