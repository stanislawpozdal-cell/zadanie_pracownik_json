using zadanie_obsługa_formatu_json;
using System.IO;
using System.Text.Json;


Pracownik Pracownik1 = new("Adam","Nowak","JuniorDEV",26);

try
{

    File.WriteAllText("./data.txt",$"imie : {Pracownik1.imie}\n" +
        $"nazwisko: {Pracownik1.nazwisko}\n" +
        $"stanowisko: {Pracownik1.stanowisko}\n" +
        $"wiek: {Pracownik1.wiek}");

    string json = JsonSerializer.Serialize( Pracownik1 );
    File.WriteAllText("pracownik.json",json );

}
catch (Exception ex)
{

    Console.WriteLine(ex.Message);
}


