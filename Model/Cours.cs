using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.Model
{
    public class Cours
    {
        [Key]
        public int Id { get; set; }
        public String Nom { get; set; }
        public String Description { get; set; }
        [ForeignKey(nameof(FormateurId))]
        public int FormateurId { get; set; }
        
    }
}
