int[,] mapa =
{
    { 5,  0, 12,  3 },
    { 8, 15,  2,  0 },
    { 4,  7, 20,  6 }
};

int wiersze = mapa.GetLength(0);
int kolumny = mapa.GetLength(1);

int sumaZlota = 0;
int maksimum = mapa[0, 0];

int najlepszyWiersz = 0;
int najlepszaKolumna = 0;

Console.WriteLine("Mapa:");

for (int i = 0; i < wiersze; i++)
{
    for (int j = 0; j < kolumny; j++)
    {
        Console.Write(mapa[i, j] + "\t");
    }

    Console.WriteLine();
}
Console.WriteLine("Liczba wierszy: " + wiersze);
Console.WriteLine("Liczba kolumn: " + kolumny);
for (int i = 0; i < wiersze; i++)
{
    for (int j = 0; j < kolumny; j++)
    {
        sumaZlota += mapa[i, j];

        if (mapa[i, j] > maksimum)
        {
            maksimum = mapa[i, j];

            najlepszyWiersz = i;
            najlepszaKolumna = j;
        }
    }
}

Console.WriteLine("Łączna ilość złota: " + sumaZlota);
Console.WriteLine("Największa wartość: " + maksimum);
Console.WriteLine("Wiersz: " + najlepszyWiersz);
Console.WriteLine("Kolumna: " + najlepszaKolumna);