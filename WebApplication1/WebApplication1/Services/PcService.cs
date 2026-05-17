using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PcService : IPcService
{
    private readonly DatabaseContext _context;

    public PcService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcDto>> GetAllPCsAsync()
    {
        return await _context.PCs
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcByIdDto?> GetPCDetailsByIdAsync(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponent)
                .ThenInclude(pcc => pcc.Components)
                    .ThenInclude(c => c.ComponentManufacturers)
            .Include(p => p.PCComponent)
                .ThenInclude(pcc => pcc.Components)
                    .ThenInclude(c => c.ComponentTypes)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null) return null;

        return new PcByIdDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponent.Select(pcc => new PcComponentDto
            {
                Amount = pcc.Amount,
                Component = new ComponentDto
                {
                    Code = pcc.Components.Code,
                    Name = pcc.Components.Name,
                    Description = pcc.Components.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcc.Components.ComponentManufacturers.Id,
                        Abbreviation = pcc.Components.ComponentManufacturers.Abbreviation,
                        FullName = pcc.Components.ComponentManufacturers.FullName,
                        FoundationDate = pcc.Components.ComponentManufacturers.FoundationDate.ToString("yyyy-MM-dd")
                    },
                    Type = new TypeDto
                    {
                        Id = pcc.Components.ComponentTypes.Id,
                        Abbreviation = pcc.Components.ComponentTypes.Abbreviation,
                        Name = pcc.Components.ComponentTypes.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcDto> CreatePCAsync(PcRequestDto dto)
    {
        var pc = new PCs
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdatePCAsync(int id, PcUpdateRequestDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePCAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}