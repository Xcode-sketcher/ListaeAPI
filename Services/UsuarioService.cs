using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Listae.Models;
using Listae.Data;
namespace Listae.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public Task<Usuario?> ObterPorEmailAsync(string email) =>
            Task.FromResult(_context.Usuarios.SingleOrDefault(u => u.Email == email));

        public Task<Usuario?> ObterPorIdAsync(int id) =>
            Task.FromResult(_context.Usuarios.SingleOrDefault(u => u.Id == id));

        public Task<bool> PossuiTarefaAsync(int usuarioId, string email) =>
            Task.FromResult(_context.Usuarios.Any(u => u.Email == email && u.Id == usuarioId));

        public Task<bool> EhProprietarioAsync(int usuarioId, string email) =>
            Task.FromResult(_context.Usuarios.Any(u => u.Id == usuarioId && u.Email == email));

        public Task<bool> TarefaPertenceAoUsuarioAsync(int tarefaId, int usuarioId) =>
            Task.FromResult(_context.Tarefas.Any(t => t.Id == tarefaId && t.UsuarioId == usuarioId));
    }
}