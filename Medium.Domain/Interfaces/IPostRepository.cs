using Medium.Domain.Entities;

namespace Medium.Domain.Interfaces;

public interface IPostRepository
{
    Task AddAsync(Maqola maqola);
    Task<List<Maqola>> GetAllAsync();
}