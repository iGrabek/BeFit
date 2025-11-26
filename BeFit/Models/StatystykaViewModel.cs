using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class StatystykaViewModel
    {
        [Display(Name = "Nazwa ćwiczenia")]
        public string NazwaCwiczenia { get; set; }

        [Display(Name = "Ilość treningów")]
        public int IloscWykonan { get; set; }

        [Display(Name = "Łącznie powtórzeń")]
        public int LacznaIloscPowtorzen { get; set; }

        [Display(Name = "Średni ciężar (kg)")]
        public double SredniCiezar { get; set; }

        [Display(Name = "Max ciężar (kg)")]
        public double MaxCiezar { get; set; }
    }
}