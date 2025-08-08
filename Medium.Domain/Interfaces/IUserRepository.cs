using Medium.Application.DTOs;
using Medium.Domain.Entities;

namespace Medium.Domain.Interfaces;

public interface IUserRepository
{
    Task AddAsync(Foydalanuvchi foydalanuvchi);
    Task<List<Foydalanuvchi>> GetAllAsync();
    Task UpdateAsync(Guid id, UserDTO model);
    Task DeleteAsync(Guid id);
    Task<Foydalanuvchi> GetById(Guid id);
    Task<List<Foydalanuvchi>> Search(string term);
    Task<List<Foydalanuvchi>> GetTop3();
}