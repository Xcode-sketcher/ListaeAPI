using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Listae.DTOs
{
    public class TarefaGet
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public string? descricao { get; set; }
        public string codigo { get; set; }
        public int prioridade { get; set; }
        public string? tag { get; set; }
        public string status { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime? dataConclusao { get; set; }
        public DateTime? dataAtualizacao { get; set; }
    }
}