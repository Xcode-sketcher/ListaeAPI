using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Listae.Models;

namespace Listae.Services
{
    public interface IUsuarioService
    {
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<bool> PossuiTarefaAsync(int usuarioId, string email);
        Task<bool> EhProprietarioAsync(int usuarioId, string email);
        Task<bool> TarefaPertenceAoUsuarioAsync(int tarefaId, int usuarioId);
    }
}