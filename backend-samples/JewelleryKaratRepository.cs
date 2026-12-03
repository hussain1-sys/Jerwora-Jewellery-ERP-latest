using CarRent.Api.Data;
using CarRent.Api.Models.Jewellery;
using Microsoft.EntityFrameworkCore;

namespace CarRent.Api.Repositories.Jewellery;

public class JewelleryKaratRepository
    : IJewelleryKaratRepository
{
    private readonly JewelleryDbContext _context;

    public JewelleryKaratRepository(
        JewelleryDbContext context)
    {
        _context = context;
    }

    public async Task<List<JewelleryKarat>> GetAllAsync()
    {
        return await _context.JewelleryKarats
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenByDescending(x => x.KaratValue)
            .ToListAsync();
    }

    public async Task<JewelleryKarat?> GetByIdAsync(
        decimal karatId)
    {
        return await _context.JewelleryKarats
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.KaratId == karatId);
    }
}