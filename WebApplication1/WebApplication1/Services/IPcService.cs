using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllPCsAsync();
    Task<PcByIdDto?> GetPCDetailsByIdAsync(int id);
    Task<PcDto> CreatePCAsync(PcRequestDto dto);
    Task<bool> UpdatePCAsync(int id, PcUpdateRequestDto dto);
    Task<bool> DeletePCAsync(int id);
}