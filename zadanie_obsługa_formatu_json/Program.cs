using zadanie_obsługa_formatu_json;
using System.IO;
using System.Text.Json;


Pracownik Pracownik1 = new("Adam", "Nowak", "JuniorDEV", 26);
Pracownik Pracownik2 = new("Adam", "Nowak", "JuniorDEV", 26);
Pracownik Pracownik3 = new("Adam", "Nowak", "JuniorDEV", 26);
Pracownik Pracownik4 = new("Adam", "Nowak", "JuniorDEV", 26);


try
{

    string json = JsonSerializer.Serialize(Pracownik1);
    File.WriteAllText("./pracownik.json", json);
    string json1 = File.ReadAllText("./pracownik.json");
    //Pracownik Pracownik2 = JsonSerializer.Deserialize<Pracownik>(json1);
    Console.WriteLine($"Imię: {Pracownik2.imie}, Nazwisko: {Pracownik2.nazwisko}, Stanowisko: {Pracownik2.stanowisko}, Wiek: {Pracownik2.wiek}");

}
catch (Exception ex)
{

    Console.WriteLine(ex.Message);
}

