using Wypozyczalnia4Fgr1;
using System.Collections.Generic;

List<Pojazd> pojazdy = new List<Pojazd>();

Console.WriteLine("Podaj markę auta");
string marka = Console.ReadLine();
Console.WriteLine("Podaj rok produkcji");
ushort rokProdukcji = ushort.Parse(Console.ReadLine());
Console.WriteLine("Podaj liczbę drzwi");
int drzwi = int.Parse(Console.ReadLine());

pojazdy.Add(new Samochod(drzwi, rokProdukcji, marka));


Console.WriteLine("Podaj markę motocykla");
marka = Console.ReadLine();
Console.WriteLine("Podaj rok produkcji");
rokProdukcji = ushort.Parse(Console.ReadLine());
Console.WriteLine("Podaj informacje czy pojazd jest zabytkowy: true lub false");
bool czyZabytkowy = bool.Parse(Console.ReadLine());

pojazdy.Add(new Motocykl(czyZabytkowy, marka, rokProdukcji));

foreach(Pojazd pojazd in pojazdy)
{
    Console.WriteLine(pojazd.Opis());
    Console.WriteLine("Koszt wynajmu: " + pojazd.ObliczKosztWynajmu(5));
}