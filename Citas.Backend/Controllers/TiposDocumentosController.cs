using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Backend.Data;
using Citas.Shared.Entites;

namespace Orders.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TiposDocumentosController : ControllerBase
{
    private readonly DataContext _context;

    public TiposDocumentosController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        return Ok(await _context.TiposDocumentos.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAsync(int id)
    {
        var TiposDocumentos = await _context.TiposDocumentos.FirstOrDefaultAsync(x => x.Id == id);
        if (TiposDocumentos == null)
        {
            return NotFound();
        }
        return Ok(TiposDocumentos);
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync(TiposDocumentos TiposDocumentos)
    {
        _context.Add(TiposDocumentos);
        await _context.SaveChangesAsync();
        return Ok(TiposDocumentos);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var TiposDocumentos = await _context.TiposDocumentos.FirstOrDefaultAsync(x => x.Id == id);
        if (TiposDocumentos == null)
        {
            return NotFound();
        }
        _context.Remove(TiposDocumentos);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut]
    public async Task<IActionResult> PutAsync(TiposDocumentos TiposDocumentos)
    {
        _context.Update(TiposDocumentos);
        await _context.SaveChangesAsync();
        return Ok(TiposDocumentos);
    }
}