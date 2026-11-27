using FormForge.Web.Data;
using FormForge.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FormForge.Web.Repositories;

public class FormRepository : IFormRepository
{
    private readonly AppDbContext _db;
    public FormRepository(AppDbContext db) => _db = db;

    // Sorting is done in memory because the SQLite provider cannot translate every DateTime ordering.
    public async Task<IEnumerable<Form>> GetAllAsync() =>
        (await _db.Forms.AsNoTracking().ToListAsync())
            .OrderByDescending(f => f.CreatedAt).ToList();

    public async Task<Form?> GetByIdAsync(Guid id) =>
        await _db.Forms.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);

    public async Task AddAsync(Form entity)
    {
        _db.Forms.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Form entity)
    {
        _db.Forms.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var form = await _db.Forms.FindAsync(id);
        if (form is null) return;
        _db.Forms.Remove(form);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Form>> SearchByNameAsync(string term) =>
        (await _db.Forms.AsNoTracking()
            .Where(f => EF.Functions.Like(f.Name, "%" + term + "%")).ToListAsync())
            .OrderByDescending(f => f.CreatedAt).ToList();
}
