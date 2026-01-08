using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Listae.DTOs;
using Listae.Data;

namespace Listae.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        public AuthController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        //POST - api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = _context.Usuarios.SingleOrDefault(u => u.Email == request.Email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
            {
                return Unauthorized("Email ou senha inválidos.");
            }
            var token = await GerarToken(request.Email);
            return Ok(new { Token = token });
        }
        //POST - api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Registrar([FromBody] RegisterRequest request)
        {
            if (request.Email == "" || request.Senha == "")
            {
                return BadRequest("Email e senha são obrigatórios.");
            }
            if (_context.Usuarios.Any(u => u.Email == request.Email))
            {
                return BadRequest("Email já está em uso.");
            }
            request.Senha = BCrypt.Net.BCrypt.HashPassword(request.Senha);
            var usuario = new Models.Usuario
            {
                Email = request.Email,
                SenhaHash = request.Senha,
                Nome = request.Nome,
                Perfil = "Usuario" //Implementar perfis futuros
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok("Usuário registrado com sucesso.");
        }

        public async Task<string> GerarToken(string email)
        {
            var key = System.Text.Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Email, email)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return await Task.FromResult(tokenHandler.WriteToken(token));
        }
    }
}