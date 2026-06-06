using Microsoft.EntityFrameworkCore;
using Projeto_mvc.Models;

namespace Projeto_mvc.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {  
        }

        public DbSet<Contato> Contatos { get; set; }
    }
}