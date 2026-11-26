using AutoszervizKezelo;
using System.IO;

List<Munkalap> munkalapok = new List<Munkalap>();
Console.WriteLine("Rögzített munkalapok:");
foreach (var sor in File.ReadAllLines("munkalapok.txt").Skip(1))
{
    Munkalap peldany = new Munkalap(sor);
    munkalapok.Add(peldany);
    Console.WriteLine(peldany);
}

Console.WriteLine("\nAlapvető statisztikák:");
Console.WriteLine($"Szerviz teljes bevétele: {munkalapok.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb javítás: {munkalapok.Min(x=>x.Munkaora)} óra, leghosszabb javítás: {munkalapok.Max(x=>x.Munkaora)} óra");
Console.WriteLine($"Átlagos munkaidő: {Math.Round(munkalapok.Average(x=>x.Munkaora))} óra");
Console.WriteLine($"Legtöbbet fizető ügyfél: {munkalapok.MaxBy(x=>x.FizetendoOsszeg()).Ugyfelnev} ({munkalapok.Max(x => x.FizetendoOsszeg())} Ft)");
Console.WriteLine($"Fizetős munkalapok száma: {munkalapok.Count(x=>x.Garancialis==false)} db");

Console.WriteLine("\nMOTOR kategóriájú munkalapok:");
List<Munkalap> motor = munkalapok.Where(x => x.Kategoria == "MOTOR").ToList();
foreach (var sor in motor)
{
    Console.WriteLine($"{sor.Ugyfelnev} ({sor.Munkaora} óra)");
}

//bool vanIlyen = lista.Any(x = &gt; x.Ertek & gt; 50000);
Console.WriteLine("\nDöntések");
if(munkalapok.Any(x => x.FizetendoOsszeg() > 150000))
{
    Console.WriteLine($"Volt 150 000 Ft feletti javítás: Igen");
} else
{
    Console.WriteLine($"Volt 150 000 Ft feletti javítás: Nem");
}

if (munkalapok.All(x=>x.AlkatreszAr>=10000))
{
    Console.WriteLine($"Minden munkalapon legalább 10 000 Ft az alkatrészár: Igen");
} else
{
    Console.WriteLine($"Minden munkalapon legalább 10 000 Ft az alkatrészár: Nem");
}

Console.WriteLine("\nTop 3 legmagasabb végösszegű munkalap:");
var top3 = munkalapok.OrderByDescending(x => x.FizetendoOsszeg()).Take(3).ToList();
int hely = 0;
foreach (var sor in top3)
{
    hely += 1;
    Console.WriteLine($"{hely}. {sor.Ugyfelnev} - {sor.FizetendoOsszeg()} Ft");
}