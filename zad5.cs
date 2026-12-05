int[] artefakty = { 104, 208, 315, 421, 512, 630, 745, 890, 950 };

int szukany;

do
{
    Console.Write("Podaj identyfikator artefaktu: ");

    if (!int.TryParse(Console.ReadLine(), out szukany))
    {
        Console.WriteLine("Nieprawidłowy identyfikator!");
        szukany = int.MinValue;
    }

} while (szukany == int.MinValue);

int lewy = 0;
int prawy = artefakty.Length - 1;
int indeks = -1;

while (lewy <= prawy)
{
    int srodek = lewy + (prawy - lewy) / 2;

    if (artefakty[srodek] == szukany)
    {
        indeks = srodek;
        break;
    }
    else if (artefakty[srodek] < szukany)
    {
        lewy = srodek + 1;
    }
    else
    {
        prawy = srodek - 1;
    }
}

if (indeks != -1)
{
    Console.WriteLine("Artefakt znaleziony!");
    Console.WriteLine("Indeks: " + indeks);
}
else
{
    Console.WriteLine("Nie znaleziono artefaktu.");
}