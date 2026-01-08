using Microsoft.AspNetCore.Mvc;
using Listae.Models;
using Listae.Services;
using Listae.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace Listae.Controllers;

[ApiController]
[Route("api/tarefa")]
[Authorize]
public class TarefaController : ControllerBase
{
    private readonly ITarefaService _tarefaService;
    private readonly IUsuarioService _usuarioService;

    public TarefaController(ITarefaService tarefaService, IUsuarioService usuarioService)
    {
        _tarefaService = tarefaService;
        _usuarioService = usuarioService;
    }

    //GET - api/tarefa - Teste apenas (Remover depois)
    [HttpGet]
    public async Task<IActionResult> ListaTarefas()
    {
        var tarefas = await _tarefaService.ListarTodosAsync();
        return Ok(tarefas);
    }
    //GET - api/tarefa/usuario/{usuarioId}
    [HttpGet("usuario/{usuarioId:int}")]
    public async Task<IActionResult> ListarTarefasPorUsuario(int usuarioId)
    {
        var email = User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (email == null) return Unauthorized();

        var isOwner = await _usuarioService.EhProprietarioAsync(usuarioId, email);
        if (!isOwner) return Forbid();

        var tarefas = await _tarefaService.ListarPorUsuarioAsync(usuarioId);

        var tarefasUsuario = tarefas.Select(t => new TarefaGet
        {
            Id = t.Id,
            nome = t.nome,
            descricao = t.descricao,
            codigo = t.codigo,
            prioridade = t.prioridade,
            tag = t.tag,
            status = t.status,
            dataCriacao = t.dataCriacao,
            dataConclusao = t.dataConclusao,
            dataAtualizacao = t.dataAtualizacao
        }).ToList();

        return Ok(tarefasUsuario);
    }
    //GET - api/tarefa/usuario/{usuarioId}/{id}
    [HttpGet("usuario/{usuarioId:int}/{id:int}")]
    public async Task<IActionResult> ListarTarefa(int usuarioId, int id)
    {

        var email = User.Claims
            .SingleOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (email == null) return Unauthorized();

        var isOwner = await _usuarioService.EhProprietarioAsync(usuarioId, email);
        if (!isOwner) return Forbid();

        var tarefa = await _tarefaService.ObterPorIdAsync(id);
        if (tarefa == null) return NotFound();
        if (tarefa.UsuarioId != usuarioId) return Forbid();

        var tarefaDto = new TarefaGet
        {
            Id = tarefa.Id,
            nome = tarefa.nome,
            descricao = tarefa.descricao,
            codigo = tarefa.codigo,
            prioridade = tarefa.prioridade,
            tag = tarefa.tag,
            status = tarefa.status,
            dataCriacao = tarefa.dataCriacao,
            dataConclusao = tarefa.dataConclusao,
            dataAtualizacao = tarefa.dataAtualizacao
        };

        return Ok(tarefaDto);
    }
    //POST - api/tarefa/usuario/{usuarioId}
    [HttpPost("usuario/{usuarioId:int}")]
    public async Task<IActionResult> CriarTarefa(int usuarioId, [FromBody] TarefaCreate dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var email = User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (email == null) return Unauthorized();

        var usuario = await _usuarioService.ObterPorEmailAsync(email);
        if (usuario == null || usuario.Id != usuarioId) return Forbid();

        var tarefa = await _tarefaService.CriarAsync(usuario.Id, dto);

        var tarefaDto = new TarefaGet
        {
            Id = tarefa.Id,
            nome = tarefa.nome,
            descricao = tarefa.descricao,
            codigo = tarefa.codigo,
            prioridade = tarefa.prioridade,
            tag = tarefa.tag,
            status = tarefa.status,
            dataCriacao = tarefa.dataCriacao,
            dataConclusao = tarefa.dataConclusao,
            dataAtualizacao = tarefa.dataAtualizacao
        };

        return CreatedAtAction(nameof(ListarTarefa), new { usuarioId = usuario.Id, id = tarefa.Id }, tarefaDto);
    }

    //PUT - api/tarefa/usuario/{usuarioId}/{id}
    [HttpPut("usuario/{usuarioId:int}/{id:int}")]
    public async Task<IActionResult> AtualizarTarefa(int usuarioId, int id, [FromBody] TarefaUpdate dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var email = User.Claims
            .SingleOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (email == null) return Unauthorized();

        var isOwner = await _usuarioService.EhProprietarioAsync(usuarioId, email);
        if (!isOwner) return Forbid();

        var tarefaExistente = await _tarefaService.ObterPorIdAsync(id);
        if (tarefaExistente == null || tarefaExistente.UsuarioId != usuarioId) return Forbid();

        if (dto.nome != null) tarefaExistente.nome = dto.nome;
        if (dto.descricao != null) tarefaExistente.descricao = dto.descricao;
        if (dto.codigo != null && dto.codigo.Length >= 8 && dto.codigo.Length <= 12) tarefaExistente.codigo = dto.codigo;
        if (dto.prioridade.HasValue) tarefaExistente.prioridade = dto.prioridade.Value;
        if (dto.tag != null) tarefaExistente.tag = dto.tag;
        if (dto.status != null) tarefaExistente.status = dto.status;
        if (dto.dataConclusao.HasValue) tarefaExistente.dataConclusao = dto.dataConclusao;
        tarefaExistente.dataAtualizacao = DateTime.UtcNow;

        await _tarefaService.AtualizarAsync(tarefaExistente);
        return NoContent();
    }
    //DELETE - api/tarefa/usuario/{usuarioId}/{id}
    [HttpDelete("usuario/{usuarioId:int}/{id:int}")]
    public async Task<IActionResult> DeletarTarefa(int usuarioId, int id)
    {
        var email = User.Claims
            .SingleOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (email == null) return Unauthorized();

        var isOwner = await _usuarioService.EhProprietarioAsync(usuarioId, email);
        if (!isOwner) return Forbid();

        var tarefa = await _tarefaService.ObterPorIdAsync(id);
        if (tarefa == null) return NotFound();
        if (tarefa.UsuarioId != usuarioId)
        {
            return Forbid("Você não tem permissão para deletar esta tarefa.");
        }

        await _tarefaService.DeletarAsync(id);
        return NoContent();
    }
}
