using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Listae.Models;

public class Tarefa
{
    public int Id { get; set; }

    public string nome { get; set; }

    public string? descricao { get; set; }

    [Required(ErrorMessage = "O código é obrigatório.")]
    [MinLength(8), MaxLength(12)]
    public string codigo { get; set; }

    public int prioridade { get; set; }
    public string? tag { get; set; }

    public string status { get; set; } = "Pendente";
    public DateTime dataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? dataConclusao { get; set; }

    public DateTime? dataAtualizacao { get; set; }

    // Relação com Usuario
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }
}
