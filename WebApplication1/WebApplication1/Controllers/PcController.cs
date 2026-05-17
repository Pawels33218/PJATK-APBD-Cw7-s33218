using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[Route("api/pcs")]
[ApiController]
public class PcController : ControllerBase
{
    private readonly IPcService _pcService;
    
    public PcController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PcDto>>> GetAllPCs()
    {
        var result = await _pcService.GetAllPCsAsync();
        return Ok(result);
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<PcByIdDto>> GetComponents([FromRoute] int id) 
    {
        var pcDetails = await _pcService.GetPCDetailsByIdAsync(id);
        
        if (pcDetails == null)
        {
            return NotFound(new { message = $"Computer with ID = {id} not found." });
        }
        return Ok(pcDetails);
    }
    
  
    [HttpPost]
    public async Task<ActionResult<PcDto>> CreatePC([FromBody] PcRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdPc = await _pcService.CreatePCAsync(request);
        
        return CreatedAtAction(nameof(GetComponents), new { id = createdPc.Id }, createdPc);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePC([FromRoute] int id, [FromBody] PcUpdateRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var updated = await _pcService.UpdatePCAsync(id, request);
            
        if (!updated)
        {
            return NotFound(new { message = $"Computer with ID = {id} not found." });
        }

        return Ok(new { message = "Computer details updated successfully." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC([FromRoute] int id) 
    {
        var deleted = await _pcService.DeletePCAsync(id);

        if (!deleted)
        {
            return NotFound(new { message = $"Computer with ID = {id} not found." });
        }

        return NoContent();
    }
}