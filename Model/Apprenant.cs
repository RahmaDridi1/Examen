using System.ComponentModel.DataAnnotations;

namespace Examen.Model
{
    public class Apprenant
    {
        [Key]
        public int Id { get; set; }
        public String Nom {  get; set; }
        public String Prénom { get; set; }
        public String Email { get; set; }
        public DateTime DateInscri { get; set; }


    }
}
