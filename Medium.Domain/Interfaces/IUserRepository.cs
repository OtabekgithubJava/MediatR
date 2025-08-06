using Medium.Domain.Entities;

namespace Medium.Domain.Interfaces;

public interface IUserRepository
{
    Task AddAsync(Foydalanuvchi foydalanuvchi);
    Task<List<Foydalanuvchi>> GetAllAsync();
}