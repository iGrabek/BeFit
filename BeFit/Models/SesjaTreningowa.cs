using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class SesjaTreningowa
    {
        public int Id { get; set; }

        [Display(Name = "Rozpoczęcie treningu")]
        [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
        public DateTime Data { get; set; }

        [Display(Name = "Zakończenie treningu")]
        [Required(ErrorMessage = "Data zakończenia jest wymagana.")]
        public DateTime DataZakonczenia { get; set; }

        [Display(Name = "Notatki / Cel")]
        public string? Opis { get; set; }

        public string? UzytkownikId { get; set; }
        public virtual IdentityUser? Uzytkownik { get; set; }
        public virtual ICollection<Cwiczenie>? Cwiczenia { get; set; }
    }
}