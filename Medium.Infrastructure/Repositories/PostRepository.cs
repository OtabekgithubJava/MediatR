using Medium.Domain.Entities;
using Medium.Domain.Interfaces;
using Medium.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medium.Infrastructure.Repositories;

public class PostRepository : IPostRepository
{
    private readonly ApplicationDbContext _db;

    public PostRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Maqola maqola)
    {
        await _db.Maqolalar.AddAsync(maqola);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Maqola>> GetAllAsync()
    {
        return await _db.Maqolalar.Include(m => m.Muallif).ToListAsync();
    }
}