using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using _03_identity.Models.Validators;
using Microsoft.EntityFrameworkCore;

namespace _03_identity.Models
{
    [Index(nameof(NC), IsUnique = true, Name = "id_(NC)")]
    public class Alumnos : IValidatableObject
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "EL numero de control es obligatorio", AllowEmptyStrings = false)]
        [NotNull]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Longitud invalida")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El numero de control debe tener 8 numeros")]
        [Display(Name = "# Control")]
        [DisplayFormat(NullDisplayText = "Sin numero de control")]
        public string? NC { get; set; }

        [NotNull]
        [Required(ErrorMessage = "El correo es obligatorio", AllowEmptyStrings = false)]
        [StringLength(100, ErrorMessage = "Longitud del correo")]
        [DataType(DataType.EmailAddress, ErrorMessage = "El correo es invalido")]
        [Display(Name = "@Mail")]

        //nombre
        public string? Correo { get; set; }

        [NotNull]
        [Required(ErrorMessage = "El telefono es obligatorio", AllowEmptyStrings = false)]
        [DataType(DataType.PhoneNumber, ErrorMessage = "El telefono es invalido")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "Longitud del telefono invalido")]
        [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "El telefono debe ser XXX-XXX-XXXX")]
        [DisplayFormat(DataFormatString = "{0:###-###-####}", ApplyFormatInEditMode = true)]
        [Display(Prompt = "Formato: XXX-XXX-XXXX")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "La deuda es obligatoria")]
        [DefaultValue(0.0f)]
        [Display(Prompt = "$0.0")]
        [DataType(DataType.Currency, ErrorMessage = "Formato de moneda invalido")]
        public float Deuda { get; set; }

        [Required(ErrorMessage = "El promedio es obligaotio", AllowEmptyStrings = false)]
        [DefaultValue(0.0f)]
        [Display(Prompt = "[0-100]")]
        [Range(0.0f, 100.0f, ErrorMessage = "El promedio debe estar entre 0 y 100")]
        public float Promedio { get; set; }

        public enum Estados
        {
            Aspirante,
            Inscrito,
            Baja_Temporal,
            Baja_Definitiva,
            Egresado,
            Titulado
        }

        public Estados? Estado { get; set; }

        // Campos propietarios
        public string? OwnerID { get; set; }

        public int CarrerasID { get; set; }
        public Carreras? Carreras { get; set; }

        // No se hacen borrados fisicos
        [ScaffoldColumn(false), ConcurrencyCheck]
        [DefaultValue(false)]
        public bool Borrado { get; set; }

        [DisplayName("Nombre(s)")]
        [Required(ErrorMessage = "El nombre es obligatorio", AllowEmptyStrings = false)]
        [NotNull, VocalConsonante]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Logitud del nombre....")]
        [RegularExpression(@"^[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]+(\s*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]*)*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]+$", ErrorMessage = "El nombre solo puede contener letras")]
        public string? Nombre { get; set; }

        [DisplayName("Primer Apellido")]
        [NotNull, VocalConsonante]
        [StringLength(50, ErrorMessage = "Logitud del ap1....")]
        [RegularExpression(@"^[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]+(\s*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]*)*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1 ]+$", ErrorMessage = "El ap1 solo puede contener letras")]
        public string? Ap1 { get; set; }

        [DisplayName("Segundo Apellido")]
        [NotNull, VocalConsonante]
        [StringLength(50, ErrorMessage = "Logitud del ap2....")]
        [RegularExpression(@"^[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]+(\s*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1]*)*[a-zA-Z\u00c1-\u00ff\u00f1\u00d1 ]+$", ErrorMessage = "El ap2 solo puede contener letras")]
        public string? Ap2 { get; set; } = default!;

        [DisplayName("F. Nacimiento")]
        [NotNull]
        [DataType(DataType.Date, ErrorMessage = "Formato invalido en la fecha")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El g\u00e9nero es obligatorio")]
        [NotNull]
        [DisplayName("G\u00e9nero")]
        [DefaultValue(Generos.Femenino)]
        public Generos Genero { get; set; }

        public enum Generos
        {
            Masculino,
            Femenino,
            Indefinido
        }

        public string getGenero(Generos g)
        {
            switch (g)
            {
                case Generos.Masculino: return "H";
                case Generos.Femenino: return "M";
                default: return "X";
            }
        }
        [StringLength(2, ErrorMessage = "Longitud del estado")]
        [NotNull]
        [Required(ErrorMessage = "El estado es obligarorio", AllowEmptyStrings = false)]
        public string? EstadosR { get; set; }

        public static readonly Dictionary<string, string> EstadosCatalogo = new Dictionary<string, string>() {
            {"AS", "Aguascalientes"},
            {"BC", "Baja California"},
            {"BS", "Baja California Sur"},
            {"CC", "Campeche"},
            {"CS", "Chiapas"},
            {"CH", "Chihuahua"},
            {"DF", "Ciudad de M\u00e9xico"},
            {"CL", "Coahuila"},
            {"CM", "Colima"},
            {"DG", "Durango"},
            {"GT", "Guanajuato"},
            {"GR", "Guerrero"},
            {"HG", "Hidalgo"},
            {"JC", "Jalisco"},
            {"MC", "M\u00e9xico"},
            {"MN", "Michoac\u00e1n"},
            {"MS", "Morelos"},
            {"NT", "Nayarit"},
            {"NL", "Nuevo Le\u00f3n"},
            {"OC", "Oaxaca"},
            {"PL", "Puebla"},
            {"QO", "Quer\u00e9taro"},
            {"QR", "Quintana Roo"},
            {"SP", "San Luis Potos\u00ed"},
            {"SL", "Sinaloa"},
            {"SR", "Sonora"},
            {"TC", "Tabasco"},
            {"TS", "Tamaulipas"},
            {"TL", "Tlaxcala"},
            {"VZ", "Veracruz"},
            {"YN", "Yucat\u00e1n"},
            {"ZS", "Zacatecas"}
        };







        [StringLength(10, ErrorMessage = "Error desconocido")]
        [ScaffoldColumn(false)]
        public string RFC10 { get; set; } = string.Empty;
        [StringLength(3, ErrorMessage = "Error desconocido H")]
        [ScaffoldColumn(false)]
        public string RFCHomoClave { get; set; } = string.Empty;

        [StringLength(18, ErrorMessage = "ErrorDesconocido C")]
        [ScaffoldColumn(false)]
        public string CURP { get; set; } = string.Empty;


        public string RFC()
        {
            return RFC10 + RFCHomoClave;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Ap1) && string.IsNullOrWhiteSpace(Ap2))
            {
                yield return new ValidationResult(
                    "Debe proporcionar al menos un apellido",
                    new[] { nameof(Ap1), nameof(Ap2) }
                );
            }

            if (FechaNacimiento >= DateTime.Today || FechaNacimiento < new DateTime(2000, 1, 1))
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento debe ser menor a hoy y mayor o igual a 01/01/2000",
                    new[] { nameof(FechaNacimiento) }
                );
            }
        }
    }
}
