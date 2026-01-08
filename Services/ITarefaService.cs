using Listae.Models;
using Listae.DTOs;

namespace Listae.Services;

public interface ITarefaService
{
    Task<IEnumerable<Tarefa>> ListarTodosAsync();

    Task<IEnumerable<Tarefa>> ListarPorUsuarioAsync(int usuarioId);
    Task<Tarefa?> ObterPorIdAsync(int id);
    Task<Tarefa> CriarAsync(int usuarioId, TarefaCreate dto);
    Task AdicionarAsync(Tarefa tarefa);
    Task AtualizarAsync(Tarefa tarefa);
    Task DeletarAsync(int id);
}