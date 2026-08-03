using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EjemploApiNet8InMemory.Models;
using EjemploApiNet8InMemory.Context;

[Route("api/[controller]")]
[ApiController]
public class OrdensController : ControllerBase
{
    private readonly TodoContext _context;
    public OrdensController(TodoContext context)
    {
        _context = context;
    }

    // GET: api/Orden
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Orden>>> GetOrden()
    {
        return await _context.Ordenes.Include(o => o.Detalles).ToListAsync();
    }

    // GET: api/Orden/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Orden>> GetOrden(int id)
    {
        var orden = await _context.Ordenes.FindAsync(id);

        if (orden == null)
        {
            return NotFound();
        }

        return orden;
    }

    // PUT: api/Orden/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrden(int? id, Orden orden)
    {
        if (id != orden.Id)
        {
            return BadRequest();
        }

        var existingOrden = await _context.Ordenes.Include(o => o.Detalles).FirstOrDefaultAsync(o => o.Id == id);

        if (existingOrden == null)
        {
            return NotFound();
        }

        existingOrden.Cliente = orden.Cliente;
        existingOrden.Fecha = orden.Fecha;

        try
        {
            _context.OrdenDetalles.RemoveRange(existingOrden.Detalles);
            existingOrden.Detalles = orden.Detalles;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrdenExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Orden
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Orden>> PostOrden(Orden orden)
    {
        _context.Ordenes.Add(orden);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrden), new { id = orden.Id }, orden);
    }

    // DELETE: api/Orden/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrden(int? id)
    {
        var orden = await _context.Ordenes.FindAsync(id);
        if (orden == null)
        {
            return NotFound();
        }

        _context.Ordenes.Remove(orden);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool OrdenExists(int? id)
    {
        return _context.Ordenes.Any(e => e.Id == id);
    }
}
