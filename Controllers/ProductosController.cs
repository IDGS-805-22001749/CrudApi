// Controllers/ProductosController.cs
using Microsoft.AspNetCore.Mvc;
using DarioApi.Data;
using DarioApi.Models;

[Route("api/[controller]")]
[ApiController]
public class ProductosController : ControllerBase
{
    private readonly ProductoRepository _repository;

    public ProductosController(ProductoRepository repository)
    {
        _repository = repository;
    }

    // [POST] api/Productos
    [HttpPost] 
    public IActionResult Post([FromBody] Producto producto)
    {
        try
        {
            int newId = _repository.CrearProducto(producto);
            producto.ProductoId = newId;

            // Retorna 201 Created y la ubicación del nuevo recurso
            return CreatedAtAction(nameof(Get), new { id = newId }, producto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error al crear producto: {ex.Message}");
        }
    }

    // [GET] api/Productos
    [HttpGet] 
    public IActionResult Get()
    {
        var productos = _repository.ObtenerTodos();
        return Ok(productos);
    }

    // [GET] api/Productos/5
    [HttpGet("{id}")] 
    public IActionResult Get(int id)
    {
        var producto = _repository.ObtenerProductoPorId(id);
        if (producto == null)
        {
            return NotFound($"Producto con ID {id} no encontrado.");
        }
        return Ok(producto);
    }

    // [PUT] api/Productos/5
    [HttpPut("{id}")] 
    public IActionResult Put(int id, [FromBody] Producto producto)
    {
        if (id != producto.ProductoId)
        {
            return BadRequest("El ID de la ruta no coincide con el ID del producto.");
        }
        
        try
        {
            _repository.ActualizarProducto(producto);
            return NoContent(); // Retorna 204 No Content
        }
        catch (Exception ex)
        {
            // Podrías refinar esto para manejar casos de "No encontrado"
            return StatusCode(500, $"Error al actualizar: {ex.Message}");
        }
    }

    // [DELETE] api/Productos/5
    [HttpDelete("{id}")] 
    public IActionResult Delete(int id)
    {
        bool wasDeleted = _repository.EliminarProducto(id);
        
        if (!wasDeleted)
        {
            return NotFound($"Producto con ID {id} no encontrado.");
        }
        
        return NoContent(); // Retorna 204 No Content
    }
}