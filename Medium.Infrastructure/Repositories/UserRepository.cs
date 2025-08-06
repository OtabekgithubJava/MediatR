using Medium.Domain.Entities;
using Medium.Domain.Interfaces;
using Medium.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medium.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{

    private readonly ApplicationDbContext _db;

    public UserRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Foydalanuvchi foydalanuvchi)
    {
        await _db.Foydalanuvchilar.AddAsync(foydalanuvchi);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Foydalanuvchi>> GetAllAsync()
    {
        return await _db.Foydalanuvchilar.Include(f => f.Maqolalari).ToListAsync();
    }
}