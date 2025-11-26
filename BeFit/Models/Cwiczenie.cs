using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Cwiczenie
    {
        public int Id { get; set; }

        [Display(Name = "Liczba serii")]
        [Range(1, 100, ErrorMessage = "Podaj realną liczbę serii (1-100)")]
        public int LiczbaSerii { get; set; }

        [Display(Name = "Powtórzeń w serii")]
        [Range(1, 1000, ErrorMessage = "Wartość musi być z przedziału 1-1000")]
        public int IloscPowtorzen { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        [Range(0, 500, ErrorMessage = "Ciężar musi być 0-500kg")]
        public double Waga { get; set; }

        [Display(Name = "Sesja treningowa")]
        public int SesjaTreningowaId { get; set; }
        public virtual SesjaTreningowa? SesjaTreningowa { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public int TypCwiczeniaId { get; set; }
        public virtual TypCwiczenia? TypCwiczenia { get; set; }
    }
}