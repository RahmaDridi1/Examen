using System.ComponentModel.DataAnnotations;

namespace Examen.Model
{
    public class Formateur
    {
        [Key]
        public String Nom { get; set; }
        public String Prénom { get; set; }
        public String Email { get; set; }
        public String Sprcialité { get; set; }
       
    }
}
