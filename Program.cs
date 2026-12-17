using System;

namespace GIK299_L2_Labbgrupp45
{
    // Här är menyn och utskrifterna. Uträkningarna görs i Temperaturdata
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar objektet, då fylls temperaturerna direkt
            Temperaturdata maj = new Temperaturdata();

            bool kor = true;
            while (kor)
            {
                SkrivUtMeny();
                int val = LasHeltal("Välj: ");
                Console.WriteLine();

                switch (val)
                {
                    case 1: VisaAllaDagar(maj); break;
                    case 2: VisaMedeltemperatur(maj); break;
                    case 3: VisaHogstaTemperatur(maj); break;
                    case 4: VisaLagstaTemperatur(maj); break;
                    case 5: VisaMedian(maj); break;
                    case 6: VisaSorterat(maj); break;
                    case 7: VisaFiltrerat(maj); break;
                    case 8: VisaDagMedGrannar(maj); break;
                    case 9: VisaVanligasteTemperatur(maj); break;
                    case 0: kor = false; break;
                    default: Console.WriteLine("Det valet finns inte, försök igen."); break;
                }
                Console.WriteLine();
            }
            Console.WriteLine("Hej då Disa!");
        }

        static void SkrivUtMeny()
        {
            Console.WriteLine("=== Disas temperaturanalys – maj ===");
            Console.WriteLine("1. Visa temperaturen för alla dagar");
            Console.WriteLine("2. Medeltemperatur");
            Console.WriteLine("3. Högsta temperaturen");
            Console.WriteLine("4. Lägsta temperaturen");
            Console.WriteLine("5. Mediantemperatur");
            Console.WriteLine("6. Sortera temperaturerna");
            Console.WriteLine("7. Visa dagar över ett tröskelvärde");
            Console.WriteLine("8. Visa en dag och dagarna runt den");
            Console.WriteLine("9. Vanligaste temperaturen");
            Console.WriteLine("0. Avsluta");
        }

        // Frågar tills man skriver ett heltal. TryParse gör att det inte kraschar
        static int LasHeltal(string fraga)
        {
            int tal;
            Console.Write(fraga);
            while (!int.TryParse(Console.ReadLine(), out tal))
            {
                Console.Write("Det var inte ett heltal, försök igen: ");
            }
            return tal;
        }

        // Skriver ut en dag och dess temperatur
        static void SkrivUtDag(Temperaturdata data, int dag)
        {
            Console.WriteLine($"{dag,2} maj: {data.HamtaTemperatur(dag),3} °C");
        }

        // Skriver ut flera dagar
        static void SkrivUtDagar(Temperaturdata data, int[] dagar)
        {
            for (int i = 0; i < dagar.Length; i++)
            {
                SkrivUtDag(data, dagar[i]);
            }
        }

        // Visar alla dagar i maj
        static void VisaAllaDagar(Temperaturdata data)
        {
            Console.WriteLine("Temperaturer i maj:");
            for (int dag = 1; dag <= Temperaturdata.AntalDagar; dag++)
            {
                SkrivUtDag(data, dag);
            }
        }

        // Visar medeltemperaturen
        static void VisaMedeltemperatur(Temperaturdata data)
        {
            Console.WriteLine($"Medeltemperaturen i maj var {data.BeraknaMedeltemperatur():F1} °C.");
        }

        // Visar högsta temp och alla dagar som hade den
        static void VisaHogstaTemperatur(Temperaturdata data)
        {
            int hogsta = data.HittaHogstaTemperatur();
            Console.WriteLine($"Högsta temperaturen var {hogsta} °C, den här/de här dagarna:");
            SkrivUtDagar(data, data.HittaDagarMedTemperatur(hogsta));
        }

        // Visar lägsta temp och alla dagar som hade den
        static void VisaLagstaTemperatur(Temperaturdata data)
        {
            int lagsta = data.HittaLagstaTemperatur();
            Console.WriteLine($"Lägsta temperaturen var {lagsta} °C, den här/de här dagarna:");
            SkrivUtDagar(data, data.HittaDagarMedTemperatur(lagsta));
        }

        // Visar medianen
        static void VisaMedian(Temperaturdata data)
        {
            Console.WriteLine($"Mediantemperaturen i maj var {data.BeraknaMedian():F1} °C.");
        }

        // Frågar stigande eller fallande och visar listan
        static void VisaSorterat(Temperaturdata data)
        {
            Console.WriteLine("1. Stigande (kallast först)");
            Console.WriteLine("2. Fallande (varmast först)");
            int val = LasHeltal("Välj: ");
            while (val != 1 && val != 2)
            {
                val = LasHeltal("Skriv 1 eller 2: ");
            }

            bool stigande = val == 1;
            Console.WriteLine(stigande ? "Sorterat stigande:" : "Sorterat fallande:");
            SkrivUtDagar(data, data.SorteraDagar(stigande));
        }

        // Visar dagar som var varmare än det man skriver in
        static void VisaFiltrerat(Temperaturdata data)
        {
            int troskel = LasHeltal("Visa dagar varmare än (°C): ");
            int[] dagar = data.FiltreraDagarOver(troskel);

            if (dagar.Length == 0)
            {
                Console.WriteLine($"Ingen dag i maj var varmare än {troskel} °C.");
            }
            else
            {
                Console.WriteLine($"Dagar varmare än {troskel} °C:");
                SkrivUtDagar(data, dagar);
            }
        }

        // Visar en dag plus dagen före och efter.
        // 1 maj har ingen dag före och 31 maj ingen dag efter, då skriver vi det
        static void VisaDagMedGrannar(Temperaturdata data)
        {
            int dag = LasHeltal("Vilken dag i maj (1–31)? ");
            while (!data.ArGiltigDag(dag))
            {
                dag = LasHeltal("Den dagen finns inte i maj. Skriv en dag mellan 1 och 31: ");
            }

            if (data.ArGiltigDag(dag - 1))
                SkrivUtDag(data, dag - 1);
            else
                Console.WriteLine("Dagen före: finns inte (30 april är inte med i datan).");

            Console.Write("Vald dag -> ");
            SkrivUtDag(data, dag);

            if (data.ArGiltigDag(dag + 1))
                SkrivUtDag(data, dag + 1);
            else
                Console.WriteLine("Dagen efter: finns inte (1 juni är inte med i datan).");
        }

        // Visar vanligaste temperaturen
        static void VisaVanligasteTemperatur(Temperaturdata data)
        {
            int antalGanger;
            int[] vanligaste = data.HittaVanligasteTemperaturer(out antalGanger);

            if (antalGanger == 1)
            {
                Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
                return;
            }

            Console.WriteLine($"Vanligaste temperaturen (förekommer {antalGanger} gånger):");
            for (int i = 0; i < vanligaste.Length; i++)
            {
                Console.WriteLine($"{vanligaste[i]} °C");
            }
        }
    }
}
