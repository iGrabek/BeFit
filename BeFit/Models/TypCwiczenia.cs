using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TypCwiczenia
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa ćwiczenia")]
        [Required(ErrorMessage = "Proszę podać nazwę ćwiczenia.")]
        public string Nazwa { get; set; }

        [Display(Name = "Opis techniki")]
        public string? Opis { get; set; }

        public virtual ICollection<Cwiczenie>? Cwiczenia { get; set; }
    }
}