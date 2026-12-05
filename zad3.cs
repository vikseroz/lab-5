List<string> plecak = new List<string>()
{
    "Miecz",
    "Mikstura",
    "Mapa"
};
Console.WriteLine("Zawartość plecaka:");
foreach (string przedmiot in plecak)
{
    Console.WriteLine(przedmiot);
}
Console.WriteLine("Liczba przedmiotów: " + plecak.Count);
string nowyPrzedmiot;
do
{
    Console.Write("Podaj nazwę przedmiotu do dodania: ");
    nowyPrzedmiot = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nowyPrzedmiot))
    {
        Console.WriteLine("Nazwa nie może być pusta!");
    }

} while (string.IsNullOrWhiteSpace(nowyPrzedmiot));
plecak.Add(nowyPrzedmiot);
string przedmiotDoUsuniecia;
do
{
    Console.Write("Podaj nazwę przedmiotu do usunięcia: ");
    przedmiotDoUsuniecia = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(przedmiotDoUsuniecia))
    {
        Console.WriteLine("Nazwa nie może być pusta!");
    }

} while (string.IsNullOrWhiteSpace(przedmiotDoUsuniecia));
bool usunieto = plecak.Remove(przedmiotDoUsuniecia);
if (usunieto)
{
    Console.WriteLine("Przedmiot został usunięty.");
}
else
{
    Console.WriteLine("Nie znaleziono takiego przedmiotu.");
}

Console.WriteLine("\nAktualna zawartość plecaka:");

foreach (string przedmiot in plecak)
{
    Console.WriteLine(przedmiot);
}

Console.WriteLine("Aktualna liczba przedmiotów: " + plecak.Count);