using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    internal class Muste_l2_12_2 : Muste_l2_12
    {
        new string inhalt = "Schluessel";
        private int basis = 16;

        // ruft den Konstruktor Muste_l2_12() auf
        public Muste_l2_12_2()
        {
        }

        public Muste_l2_12_2(Muste_l2_12_2 h) : base(h)
        {
            basis = h.basis;
            Console.WriteLine("Kopierungskonstruktor Basis + abgeleitet");
        }

        public Muste_l2_12_2(int[,] tafel, string inhalt) : base(tafel, inhalt)
        {
            Console.WriteLine("Konstruktor Basis + abgeleitet");
        }

        //neue methode, ruft die public methode

        public void Level1()
        {
            Console.WriteLine("Level 1: ");
            KodeSuche();
        }

        //uberschrieben
        public override void Belohnung()
        {
            Console.WriteLine("Korrekt! Level 2 geschafft! Belohnung: " + inhalt);
        }

        //private methode

        private string Umrechnung()
        {
            string ziffern = "0123456789ABCDEF";
            int zahl = code;
            string ergebnis = "";

            if (zahl == 0) return "0";
            while(zahl>0)
            {
                ergebnis = ziffern[zahl % basis] + ergebnis;
                zahl = zahl / basis;

            }
            return ergebnis;
        }

        public void Level2()
        {
            base.Belohnung();
            Console.WriteLine("Level 2: ");
            Console.WriteLine("Rechne deinen Code aus Level 1 ins Zahlensystem zur Basis " + basis + " um.");
            string loesung = Umrechnung();
            bool offen = false;
            while(!offen)
            {
                Console.WriteLine("Losung:  ");
                string eingabe = Console.ReadLine().Trim().ToUpper(); // "1809e" zählt auch
                if (eingabe == loesung)
                {
                    Belohnung(); // überschriebene Methode der abgeleiteten Klasse
                    offen = true;
                }
                else
                {
                    Console.WriteLine("Falsch! Versuch es nochmal");
                }
            }


        }

        }
    }


