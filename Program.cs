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
