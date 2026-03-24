using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using _03_identity.Models.Validators;

namespace _03_identity.Models
{
    public class Carreras
    {
        public int ID { get; set; }
        [DisplayName("Carreras")]
        [Required(ErrorMessage = "La carrera es obligatoria", AllowEmptyStrings = false)]
        [NotNull, VocalConsonante]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Logitud de la carrera....")]
        [RegularExpression(@"^[a-zA-ZÁ-ÿ\u00f1\u00d1]+(\s*[a-zA-ZÁ-ÿ\u00f1\u00d1]*)*[a-zA-ZÁ-ÿ\u00f1\u00d1]+$", ErrorMessage = "La carrera solo puede contener letras")]
        public string? Nombre { get; set; }


        //No se hacen borrados físicos 
        [ScaffoldColumn(false), ConcurrencyCheck]
        [DefaultValue(false)]

        public bool Borrado { get; set; }

        //Relación 1-N
        public List<Alumnos> Alumnos { get; set; } = new();
        public string getAbreviada()
        {
            return new string(Nombre.Where(char.IsUpper).ToArray());
        }
    }
}
