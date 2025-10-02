using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutomovilesApi.Data;
using AutomovilesApi.Models;

namespace AutomovilesApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AutomovilController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AutomovilController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Automovil auto)
    {
        _context.Automoviles.Add(auto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = auto.Id }, auto);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var auto = await _context.Automoviles.FindAsync(id);
        if (auto == null) return NotFound();
        return Ok(auto);
    }

    [HttpGet("chasis/{numeroChasis}")]
    public async Task<IActionResult> GetByChasis(string numeroChasis)
    {
        var auto = await _context.Automoviles.FirstOrDefaultAsync(a => a.NumeroChasis == numeroChasis);
        if (auto == null) return NotFound();
        return Ok(auto);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _context.Automoviles.ToListAsync();
        return Ok(list);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Automovil auto)
    {
        var existente = await _context.Automoviles.FindAsync(id);
        if (existente == null) return NotFound();

        existente.Marca = auto.Marca;
        existente.Modelo = auto.Modelo;
        existente.Color = auto.Color;
        existente.Fabricacion = auto.Fabricacion;
        existente.NumeroMotor = auto.NumeroMotor;
        existente.NumeroChasis = auto.NumeroChasis;

        await _context.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var auto = await _context.Automoviles.FindAsync(id);
        if (auto == null) return NotFound();

        _context.Automoviles.Remove(auto);
        await _context.SaveChangesAsync();
        return Ok(new { mensaje = "Automóvil eliminado" });
    }
}
