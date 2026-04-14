using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TcgStore.Api.Data;
using TcgStore.Api.Entities;

namespace TcgStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Constructor: Aquí recibimos la base de datos
        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/inventory
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetFullInventory()
        {
            // Busca todo el inventario e incluye la información de la carta asociada
            var inventory = await _context.Inventories
                                          .Include(i => i.Card)
                                          .ToListAsync();

            return Ok(inventory);
        }
    
    // ---------------------------------------------------
        // GET: api/inventory/5 (Buscar un registro por su ID)
        // ---------------------------------------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<Inventory>> GetInventoryById(int id)
        {
            var inventory = await _context.Inventories
                                          .Include(i => i.Card)
                                          .FirstOrDefaultAsync(i => i.InventoryId == id);

            if (inventory == null)
            {
                return NotFound(new { message = "Registro de inventario no encontrado." });
            }

            return Ok(inventory);
        }

        // ---------------------------------------------------
        // POST: api/inventory (Agregar nueva carta al stock)
        // ---------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<Inventory>> AddInventory(Inventory newInventory)
        {
            // Regla de negocio: La carta debe existir en el catálogo
            var cardExists = await _context.CardCatalogs.AnyAsync(c => c.CardId == newInventory.CardId);
            if (!cardExists)
            {
                return BadRequest(new { message = "Error: El CardId proporcionado no existe en el catálogo maestro." });
            }

            _context.Inventories.Add(newInventory);
            await _context.SaveChangesAsync();

            // Devuelve un código 201 (Created) y la ruta para ver el nuevo registro
            return CreatedAtAction(nameof(GetInventoryById), new { id = newInventory.InventoryId }, newInventory);
        }

        // ---------------------------------------------------
        // PUT: api/inventory/5 (Actualizar precio o stock)
        // ---------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInventory(int id, Inventory updatedInventory)
        {
            if (id != updatedInventory.InventoryId)
            {
                return BadRequest(new { message = "El ID de la URL no coincide con el ID del cuerpo." });
            }

            // Le decimos a SQL que este objeto fue modificado
            _context.Entry(updatedInventory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Inventories.Any(e => e.InventoryId == id))
                {
                    return NotFound(new { message = "El registro no existe." });
                }
                throw;
            }

            return NoContent(); // 204 No Content es el estándar cuando un PUT es exitoso
        }

        // ---------------------------------------------------
        // DELETE: api/inventory/5 (Eliminar un registro)
        // ---------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null)
            {
                return NotFound(new { message = "Registro no encontrado." });
            }

            _context.Inventories.Remove(inventory);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }
    }
}