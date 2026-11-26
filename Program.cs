using AutoszervizKezelo;
using System.IO;

List<Munkalap> munkalapok = new List<Munkalap>();

foreach (var sor in File.ReadAllLines("munkalapok.txt").Skip(1))
{
    Munkalap peldany = new Munkalap(sor);
    munkalapok.Add(peldany);
}