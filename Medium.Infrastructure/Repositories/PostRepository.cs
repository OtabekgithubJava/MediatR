using System.Globalization;
using Medium.Application.DTOs;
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
        maqola.Yaratilgan_vaqt = DateTime.UtcNow.ToString("o"); 
        await _db.Maqolalar.AddAsync(maqola);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Maqola>> GetAllAsync()
    {
        return await _db.Maqolalar.Include(m => m.Muallif).ToListAsync();
    }

    public async Task UpdateAsync(Guid id, PostDTO model)
    {
        var mavjud_maqola = await _db.Maqolalar.FindAsync(id);
    
        mavjud_maqola.Sarlavha = model.Sarlavha;
        mavjud_maqola.Matn = model.Matn;
        mavjud_maqola.Tahrirlangan_vaqt = DateTime.UtcNow.ToString("o");
    
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var mavjud_maqola = await _db.Maqolalar.FindAsync(id);

        _db.Maqolalar.Remove(mavjud_maqola);
        await _db.SaveChangesAsync();
    }

    public async Task<Maqola> GetById(Guid id)
    {
        return await _db.Maqolalar
            .Include(m => m.Muallif)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<Maqola>> Search(string term)
    {
        return await _db.Maqolalar
            .Where(m => m.Sarlavha.Contains(term) || m.Matn.Contains(term))
            .Include(m => m.Muallif)
            .ToListAsync();
    }

    public async Task<List<Maqola>> GetLatest()
    {
        return await _db.Maqolalar
            .OrderByDescending(m => m.Yaratilgan_vaqt)
            .Take(3)
            .Include(m => m.Muallif)
            .ToListAsync();
    }
    
    public async Task<List<Maqola>> FilterByDate(string start, string finish)
    {
        if (!DateTime.TryParse(start, out DateTime start_date) || 
            !DateTime.TryParse(finish, out DateTime finish_date))
        {
            throw new ArgumentException("Invalid date format");
        }

        return await _db.Maqolalar
            .Where(m => DateTime.Parse(m.Yaratilgan_vaqt) >= start_date.Date && 
                        DateTime.Parse(m.Yaratilgan_vaqt) <= finish_date.Date)
            .Include(m => m.Muallif)
            .ToListAsync();
    }
}