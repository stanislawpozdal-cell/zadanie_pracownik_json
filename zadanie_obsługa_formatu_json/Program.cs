using zadanie_obsługa_formatu_json;
using System.Text.Json;


Pracownik Pracownik1 = new("Adam", "Nowak", "JuniorDEV", 26);
Pracownik Pracownik2 = new("Jan", "Kowalski", "Klepacz kodu", 30);
Pracownik Pracownik3 = new("Krzysztof", "Nowak", "SeniorDEV", 45);
Pracownik Pracownik4 = new("Jakub", "Nowak", "Starszy klepacz kodu", 50);
List<Pracownik> pracownicy = [Pracownik1, Pracownik2, Pracownik3, Pracownik4];

try
{
    string json = JsonSerializer.Serialize(pracownicy);
    File.WriteAllText("./pracownicy.json", json);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}


void WypiszPracownikow()
{
    string json1 = File.ReadAllText("./pracownicy.json");
    List<Pracownik> pracownicy_fn = JsonSerializer.Deserialize<List<Pracownik>>(json1);
    int id = 1;
    foreach (Pracownik item in pracownicy_fn)
    {
        Console.WriteLine($"\nID: {id}," +
            $" Imię: {item.imie}," +
            $" Nazwisko: {item.nazwisko}," +
            $" Stanowisko: {item.stanowisko}," +
            $" Wiek: {item.wiek}\n");
        id++;
    }
}
try
{
    while (true)
    {
        Console.WriteLine("Wybierz opcję:");
        Console.WriteLine("1. Dodaj pracownika");
        Console.WriteLine("2. Wyświetl pracowników");
        Console.WriteLine("3. Usuń pracownika");
        Console.WriteLine("4. Zakończ program");
        string opcja = Console.ReadLine();
        switch (opcja)
        {
            case "1":
                Console.Write("\nPodaj imię pracownika: ");
                string imie = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(imie))
                {
                    Console.WriteLine("\nImię nie może być puste. Spróbuj ponownie.\n");
                    break;
                }
                Console.Write("Podaj nazwisko pracownika: ");
                string nazwisko = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nazwisko))
                {
                    Console.WriteLine("\nNazwisko nie może być puste. Spróbuj ponownie.\n");
                    break;
                }
                Console.Write("Podaj stanowisko pracownika: ");
                string stanowisko = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(stanowisko))
                {
                    Console.WriteLine("\nStanowisko nie może być puste. Spróbuj ponownie.\n");
                    break;
                }
                Console.Write("Podaj wiek pracownika: ");
                int wiek = int.Parse(Console.ReadLine());
                if (16 >= wiek || wiek > 100)
                {
                    Console.WriteLine("\nWiek musi być większy bądź równy 16 i mniejszy od 100. Spróbuj ponownie.\n");
                    break;
                }
                Console.Write("\n");
                Pracownik nowyPracownik = new Pracownik(imie, nazwisko, stanowisko, wiek);
                pracownicy.Add(nowyPracownik);
                string json = JsonSerializer.Serialize(pracownicy);
                File.WriteAllText("./pracownicy.json", json);
                break;
            case "2":
                WypiszPracownikow();
                break;
            case "3":
                WypiszPracownikow();
                Console.Write("\nPodaj ID pracownika do usunięcia: ");
                if (int.TryParse(Console.ReadLine(), out int idDoUsuniecia))
                {
                    try
                    {
                        pracownicy.RemoveAt(idDoUsuniecia - 1);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Nieprawidłowe ID. Spróbuj ponownie.");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Nieprawidłowe ID. Spróbuj ponownie.");
                    break;
                }
                string json2 = JsonSerializer.Serialize(pracownicy);
                File.WriteAllText("./pracownicy.json", json2);
                break;
            case "4":
                return;
            default:
                Console.WriteLine("\nNieprawidłowa opcja. Spróbuj ponownie.\n");
                break;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

