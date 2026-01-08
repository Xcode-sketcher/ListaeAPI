using Listae.Models;
using Listae.Data;
using Microsoft.EntityFrameworkCore;
using Listae.DTOs;

namespace Listae.Services;

public class TarefaService : ITarefaService
{
    private readonly AppDbContext _context;

    public TarefaService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Tarefa>> ListarTodosAsync()
    {
        return await _context.Tarefas.ToListAsync();
    }
    public async Task<IEnumerable<Tarefa>> ListarPorUsuarioAsync(int usuarioId)
    {
        return await _context.Tarefas.Where(t => t.UsuarioId == usuarioId).ToListAsync();
    }

    public async Task<Tarefa?> ObterPorIdAsync(int id)
    {
        return await _context.Tarefas.FindAsync(id);
    }

    public async Task<Tarefa> CriarAsync(int usuarioId, TarefaCreate dto)
    {
        var tarefa = new Tarefa
        {
            nome = dto.nome,
            descricao = dto.descricao,
            codigo = dto.codigo,
            prioridade = dto.prioridade,
            tag = dto.tag,
            status = dto.status,
            dataConclusao = dto.dataConclusao,
            UsuarioId = usuarioId
        };

        _context.Add(tarefa);
        await _context.SaveChangesAsync();
        return tarefa;
    }

    public async Task AdicionarAsync(Tarefa tarefa)
    {
        _context.Add(tarefa);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Tarefa tarefa)
    {
        var existing = await _context.Tarefas.FindAsync(tarefa.Id);
        if (existing != null)
        {
            existing.nome = tarefa.nome;
            existing.descricao = tarefa.descricao;
            existing.codigo = tarefa.codigo;
            existing.prioridade = tarefa.prioridade;
            existing.tag = tarefa.tag;
            existing.status = tarefa.status;
            existing.dataAtualizacao = DateTime.UtcNow;
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeletarAsync(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa != null)
        {
            _context.Tarefas.Remove(tarefa);
        }
        await _context.SaveChangesAsync();
    }
}