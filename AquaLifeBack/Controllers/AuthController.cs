using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AquaLifeBack.Models;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly BdaquaContext _context;
    private readonly IConfiguration _config;

    public AuthController(BdaquaContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        var user = await _context.Usuarios.FirstOrDefaultAsync(u =>
            u.Correo == dto.Correo && u.Contrasena == dto.Contrasena);

        if (user == null)
            return Unauthorized("Credenciales inválidas");

        var claims = new[]
        {
        new Claim(ClaimTypes.Name, user.NombreCompleto),
        new Claim(ClaimTypes.Email, user.Correo),
        new Claim(ClaimTypes.Role, user.Rol)
    };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            token = tokenStr,
            usuario = new
            {
                id = user.Id,
                nombreCompleto = user.NombreCompleto,
                correo = user.Correo,
                rol = user.Rol
            }
        });
    }


    //registro
    [HttpPost("Registrar")]
    public async Task<IActionResult> Registrar([FromBody] Usuario nuevoUsuario)
    {
        if (await _context.Usuarios.AnyAsync(u => u.Correo == nuevoUsuario.Correo))
        {
            return BadRequest("Este correo ya está registrado.");
        }

        nuevoUsuario.Rol = "Cliente";
        _context.Usuarios.Add(nuevoUsuario);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario registrado con éxito" });
    }




}
