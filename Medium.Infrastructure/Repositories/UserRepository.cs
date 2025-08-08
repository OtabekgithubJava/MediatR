using System.Globalization;
using Medium.Application.DTOs;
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

    public async Task UpdateAsync(Guid id, UserDTO model)
    {
        var mavjud_foydalanuvchi = await _db.Foydalanuvchilar.FindAsync(id);

        mavjud_foydalanuvchi.Foydalanuvchi_nomi = model.Foydalanuvchi_nomi;
        mavjud_foydalanuvchi.Fish = model.Fish;
        mavjud_foydalanuvchi.Tahrirlangan_vaqt = Convert.ToString(DateTime.UtcNow, CultureInfo.InvariantCulture);

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var mavjud_foydalanuvchi = await _db.Foydalanuvchilar.FindAsync(id);
        
        _db.Foydalanuvchilar.Remove(mavjud_foydalanuvchi);
        await _db.SaveChangesAsync();
    }

    public async Task<Foydalanuvchi> GetById(Guid id)
    {
        return await _db.Foydalanuvchilar
            .Include(f => f.Maqolalari)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<List<Foydalanuvchi>> Search(string term)
    {
        return await _db.Foydalanuvchilar
            .Where(f => f.Fish.Contains(term) || f.Foydalanuvchi_nomi.Contains(term))
            .Include(f => f.Maqolalari)
            .ToListAsync();
    }

    public async Task<List<Foydalanuvchi>> GetTop3()
    {
        return await _db.Foydalanuvchilar
            .OrderByDescending(f => f.Maqolalari.Count)
            .Take(3)
            .ToListAsync();
    }
}