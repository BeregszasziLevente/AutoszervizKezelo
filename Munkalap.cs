using System;
using System.Collections.Generic;
using System.Text;

namespace AutoszervizKezelo
{
    public class Munkalap
    {
        public string Ugyfelnev { get; set; }
        public string Kategoria { get; set; }
        public int Munkaora { get; set; }
        public int AlkatreszAr { get; set; }
        public bool Garancialis { get; set; }

        public Munkalap(string sor)
        {
            string[] darabolt = sor.Split(";");
            Ugyfelnev = darabolt[0];
            Kategoria = darabolt[1];
            Munkaora = int.Parse(darabolt[2]);
            AlkatreszAr = int.Parse(darabolt[3]);
            Garancialis = bool.Parse(darabolt[4]);
        }

        public int FizetendoOsszeg()
        {
            if (Garancialis == false)
            {
                if (Kategoria=="MOTOR")
                {
                    return 15000 * Munkaora + AlkatreszAr;
                } else
                {
                    return 12000 * Munkaora + AlkatreszAr;
                }
            }
            return AlkatreszAr;
        }

        public override string ToString()
        {
            string fizet = "";
            if (Garancialis)
            {
                fizet = "Garanciális";
            } else
            {
                fizet = "Fizetős";
            }
            return $"{Ugyfelnev} ({Kategoria}): {Munkaora} óra, alkatrész: {AlkatreszAr} Ft [{fizet}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
