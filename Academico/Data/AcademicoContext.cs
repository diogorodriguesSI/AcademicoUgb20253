using Academico.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Academico.Data
{
    public class AcademicoContext : DbContext
    {
        public AcademicoContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Aluno> Alunos { get; set; }
    }
}
