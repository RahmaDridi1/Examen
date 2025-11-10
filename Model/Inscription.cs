using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.Model
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }
        public DateTime Date { get; set; }
       
        [ForeignKey(nameof(Apprenant.Id))]
        public int ApprenantId { get; set; }
        [ForeignKey(nameof(Cours.Id))]
        public int CoursId { get; set; }

    }
}
