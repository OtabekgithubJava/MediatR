using Medium.Application.DTOs;
using Medium.Domain.Entities;

namespace Medium.Domain.Interfaces;

public interface IPostRepository
{
    Task AddAsync(Maqola maqola);
    Task<List<Maqola>> GetAllAsync();
    Task UpdateAsync(Guid id, PostDTO model);
    Task DeleteAsync(Guid id);
    Task<Maqola> GetById(Guid id);
    Task<List<Maqola>> Search(string term);
    Task<List<Maqola>> GetLatest();
    Task<List<Maqola>> FilterByDate(string start, string finish);
}