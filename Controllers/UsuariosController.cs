using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using apicsharp.Data;
using apicsharp.DTOs;
using apicsharp.Models;

namespace apicsharp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuariosController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        return Ok(ParaDto(usuario));
    }

    [HttpPost]
    public async Task<IActionResult> Criar(UsuarioRequestDto dto)
    {
        var email = NormalizarEmail(dto.Email);
        if (await EmailEmUsoAsync(email))
            return Conflict(new { erro = "E-mail já cadastrado." });

        var usuario = new Usuario { Nome = dto.Nome, Email = email };
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, ParaDto(usuario));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, UsuarioRequestDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        var email = NormalizarEmail(dto.Email);
        if (await EmailEmUsoAsync(email, ignorarId: id))
            return Conflict(new { erro = "E-mail já cadastrado." });

        usuario.Nome = dto.Nome;
        usuario.Email = email;
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);
        await _context.SaveChangesAsync();

        return Ok(ParaDto(usuario));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Evita contas duplicadas como Ana@x.com e ana@x.com
    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    private Task<bool> EmailEmUsoAsync(string email, int? ignorarId = null) =>
        _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != ignorarId);

    private static UsuarioResponseDto ParaDto(Usuario u) => new(u.Id, u.Nome, u.Email);
}
