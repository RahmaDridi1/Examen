using Examen.Model;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization;

namespace Examen.Data
{
    public class Connexion : DbContext
    {
        public Connexion(DbContextOptions<Connexion> options) : base(options)
        {
        }
        public DbSet<Formateur> Formateurs { get; set; }
        public DbSet<Apprenant> Aprenants { get; set; }
        public DbSet<Cours> Courses { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
    }
}
