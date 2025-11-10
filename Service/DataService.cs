using Examen.Model;
namespace Examen.Service
{
    public class DataService
    {
        public List<Apprenant> Apprenants { get; set; } = new();
        public List<Formateur> Formateurs { get; set; } = new();
        public List<Inscription> Inscriptions { get; set; } = new();
        public List<Cours> Courses { get; set; }= new();

    }
}
