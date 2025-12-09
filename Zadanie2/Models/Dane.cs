using System.ComponentModel.DataAnnotations;

namespace Zadanie2.Models
{
    public enum Miasta { Krakow, Warszawa, Wroclaw, Gdansk, Poznan }

    public class Dane
    {
        [Required(ErrorMessage = "Podaj imię")]
        [MinLength(2, ErrorMessage = "Imię musi mieć minimum 2 znaki")]
        public string Imie { get; set; }

        [Required(ErrorMessage = "Podaj nazwisko")]
        [MinLength(2, ErrorMessage = "Nazwisko musi mieć minimum 2 znaki")]
        public string Nazwisko { get; set; }

        [Required(ErrorMessage = "Podaj e-mail")]
        [EmailAddress(ErrorMessage = "Niepoprawny format e-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Podaj hasło")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Hasło musi mieć minimum 8 znaków")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Hasło musi zawierać co najmniej jedną małą literę, jedną dużą i jedną cyfrę")]
        public string Haslo { get; set; }

        [Required(ErrorMessage = "Potwierdź hasło")]
        [DataType(DataType.Password)]
        [Compare("Haslo", ErrorMessage = "Hasła muszą być takie same")]
        public string PotwierdzenieHasla { get; set; }

        [Phone(ErrorMessage = "Niepoprawny numer telefonu")]
        public string Telefon { get; set; }

        [Range(11, 80, ErrorMessage = "Wiek musi być między 11 a 80")]
        public int Wiek { get; set; }

        [Required(ErrorMessage = "Wybierz miasto")]
        public Miasta? Miasto { get; set; }
    }
}