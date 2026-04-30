using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarsApi.Data;
using CarsApi.DTOs;
using CarsApi.Models;

namespace CarsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CarsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<CarResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] CarFilterDto filter)
    {
        var query = _context.Cars.Where(c => c.Activo).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Marca))
            query = query.Where(c => c.Marca.Contains(filter.Marca));

        if (!string.IsNullOrWhiteSpace(filter.TipoAuto))
            query = query.Where(c => c.TipoAuto == filter.TipoAuto);

        if (filter.AñoDesde.HasValue)
            query = query.Where(c => c.Año >= filter.AñoDesde.Value);

        if (filter.AñoHasta.HasValue)
            query = query.Where(c => c.Año <= filter.AñoHasta.Value);

        if (!string.IsNullOrWhiteSpace(filter.Combustible))
            query = query.Where(c => c.Combustible == filter.Combustible);

        var total = await query.CountAsync();

        var cars = await query
            .OrderByDescending(c => c.FechaRegistro)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => MapToDto(c))
            .ToListAsync();

        return Ok(new PagedResult<CarResponseDto>
        {
            Data = cars,
            TotalRecords = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CarResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car is null || !car.Activo)
            return NotFound(new { message = $"Auto con ID {id} no encontrado." });

        return Ok(MapToDto(car));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CarResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CarCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!string.IsNullOrWhiteSpace(dto.Placa))
        {
            var exists = await _context.Cars.AnyAsync(c => c.Placa == dto.Placa && c.Activo);
            if (exists)
                return BadRequest(new { message = $"Ya existe un auto registrado con la placa '{dto.Placa}'." });
        }

        var car = new Car
        {
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Año = dto.Año,
            TipoAuto = dto.TipoAuto,
            CantidadAsientos = dto.CantidadAsientos,
            Color = dto.Color,
            Transmision = dto.Transmision,
            Combustible = dto.Combustible,
            Precio = dto.Precio,
            Placa = dto.Placa
        };

        _context.Cars.Add(car);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = car.Id }, MapToDto(car));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CarResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] CarUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var car = await _context.Cars.FindAsync(id);
        if (car is null || !car.Activo)
            return NotFound(new { message = $"Auto con ID {id} no encontrado." });

        if (!string.IsNullOrWhiteSpace(dto.Placa))
        {
            var exists = await _context.Cars.AnyAsync(c => c.Placa == dto.Placa && c.Id != id && c.Activo);
            if (exists)
                return BadRequest(new { message = $"Ya existe otro auto registrado con la placa '{dto.Placa}'." });
        }

        car.Marca = dto.Marca;
        car.Modelo = dto.Modelo;
        car.Año = dto.Año;
        car.TipoAuto = dto.TipoAuto;
        car.CantidadAsientos = dto.CantidadAsientos;
        car.Color = dto.Color;
        car.Transmision = dto.Transmision;
        car.Combustible = dto.Combustible;
        car.Precio = dto.Precio;
        car.Placa = dto.Placa;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(car));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car is null || !car.Activo)
            return NotFound(new { message = $"Auto con ID {id} no encontrado." });

        car.Activo = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("marcas")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMarcas()
    {
        var marcas = await _context.Cars
            .Where(c => c.Activo)
            .Select(c => c.Marca)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
        return Ok(marcas);
    }

    [HttpGet("tipos")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTipos()
    {
        var tipos = await _context.Cars
            .Where(c => c.Activo)
            .Select(c => c.TipoAuto)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();
        return Ok(tipos);
    }

    private static CarResponseDto MapToDto(Car c) => new()
    {
        Id = c.Id,
        Marca = c.Marca,
        Modelo = c.Modelo,
        Año = c.Año,
        TipoAuto = c.TipoAuto,
        CantidadAsientos = c.CantidadAsientos,
        Color = c.Color,
        Transmision = c.Transmision,
        Combustible = c.Combustible,
        Precio = c.Precio,
        Placa = c.Placa,
        FechaRegistro = c.FechaRegistro,
        Activo = c.Activo
    };
}
