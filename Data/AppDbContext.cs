using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Listae.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Listae.Models.Tarefa> Tarefas { get; set; }
        public DbSet<Listae.Models.Usuario> Usuarios { get; set; }
    }
}