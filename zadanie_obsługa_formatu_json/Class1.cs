using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace zadanie_obsługa_formatu_json
{
    public class Pracownik
    {
        public Pracownik(string imie, string nazwisko, string stanowisko, int wiek)
        {
            this.imie = imie;
            this.nazwisko = nazwisko;
            this.stanowisko = stanowisko;
            this.wiek = wiek;
        }

        public string imie { get; set; }
        public string nazwisko { get; set; }
        public string stanowisko { get; set; }
        public int wiek { get; set; }
    }
}
