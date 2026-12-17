using System;

namespace GIK299_L2_Labbgrupp45
{
    // Den här klassen har hand om alla temperaturer i maj och räknar på dem.
    // Vi ville ha allt som handlar om temperaturerna på ett ställe,
    // så Program.cs behöver bara visa menyn och skriva ut saker.
    internal class Temperaturdata
    {
        // Maj har alltid 31 dagar så vi gjorde det till en konstant
        public const int AntalDagar = 31;

        // En temperatur per dag. Plats 0 är 1 maj och plats 30 är 31 maj.
        // Vi sorterar aldrig den här arrayen, annars vet vi inte längre
        // vilken temperatur som hör till vilken dag
        private int[] temperaturer = new int[AntalDagar];

        // När objektet skapas fylls arrayen direkt
        public Temperaturdata()
        {
            GenereraTemperaturer();
        }

        // Slumpar fram en temperatur för varje dag.
        // Vi tog slump för att det är lätt och man får nya siffror varje gång man testar.
        // 4–22 grader känns rimligt för maj. Vi kör heltal så vi slipper avrunda
        // när vi letar efter vanligaste temperaturen
        private void GenereraTemperaturer()
        {
            Random slump = new Random();
            for (int i = 0; i < AntalDagar; i++)
            {
                temperaturer[i] = slump.Next(4, 23); // 23 är inte med, så det blir 4–22
            }
        }

        // Kollar att dagen finns i maj (1–31)
        public bool ArGiltigDag(int dag)
        {
            return dag >= 1 && dag <= AntalDagar;
        }

        // Hämtar temperaturen för en dag. Dag 1 ligger på plats 0, därför dag - 1
        public int HamtaTemperatur(int dag)
        {
            return temperaturer[dag - 1];
        }

        // Lägger ihop alla temperaturer och delar med antal dagar.
        // Vi gör om till double så vi inte tappar decimalerna
        public double BeraknaMedeltemperatur()
        {
            int summa = 0;
            for (int i = 0; i < AntalDagar; i++)
            {
                summa += temperaturer[i];
            }
            return (double)summa / AntalDagar;
        }

        // Börjar med första dagen och byter om vi hittar en varmare
        public int HittaHogstaTemperatur()
        {
            int hogsta = temperaturer[0];
            for (int i = 1; i < AntalDagar; i++)
            {
                if (temperaturer[i] > hogsta)
                {
                    hogsta = temperaturer[i];
                }
            }
            return hogsta;
        }

        // Samma sak fast vi letar efter den kallaste
        public int HittaLagstaTemperatur()
        {
            int lagsta = temperaturer[0];
            for (int i = 1; i < AntalDagar; i++)
            {
                if (temperaturer[i] < lagsta)
                {
                    lagsta = temperaturer[i];
                }
            }
            return lagsta;
        }

        // Ger alla dagar som har en viss temperatur.
        // Vi behöver den för högsta och lägsta, eftersom flera dagar kan ha samma värde.
        // En array kan inte växa, så först räknar vi hur många dagar det är
        // och sen gör vi en array med rätt storlek
        public int[] HittaDagarMedTemperatur(int temperatur)
        {
            int antal = 0;
            for (int i = 0; i < AntalDagar; i++)
            {
                if (temperaturer[i] == temperatur)
                {
                    antal++;
                }
            }

            int[] dagar = new int[antal];
            int plats = 0;
            for (int i = 0; i < AntalDagar; i++)
            {
                if (temperaturer[i] == temperatur)
                {
                    dagar[plats] = i + 1; // +1 så vi får dagen och inte platsen
                    plats++;
                }
            }
            return dagar;
        }

        // Median. Vi sorterar en kopia så att den riktiga arrayen inte ändras.
        // Udda antal = talet i mitten. Jämnt antal = snittet av de två i mitten.
        // Maj har 31 dagar (udda) men vi har med båda fallen ändå
        public double BeraknaMedian()
        {
            int[] kopia = new int[AntalDagar];
            Array.Copy(temperaturer, kopia, AntalDagar);
            Array.Sort(kopia);

            int mitten = AntalDagar / 2;
            if (AntalDagar % 2 == 0)
            {
                return (kopia[mitten - 1] + kopia[mitten]) / 2.0;
            }
            return kopia[mitten];
        }

        // Sortering. Vi sorterar inte temperaturerna utan en lista med dagnummer,
        // efter hur varm dagen var. Då vet vi fortfarande vilken dag det är,
        // och temperatur-arrayen är kvar som den var.
        // Vi använder bubbelsortering: jämför två grannar och byter plats om de står fel
        public int[] SorteraDagar(bool stigande)
        {
            int[] dagar = new int[AntalDagar];
            for (int i = 0; i < AntalDagar; i++)
            {
                dagar[i] = i + 1;
            }

            for (int i = 0; i < AntalDagar - 1; i++)
            {
                for (int j = 0; j < AntalDagar - 1 - i; j++)
                {
                    int forsta = HamtaTemperatur(dagar[j]);
                    int andra = HamtaTemperatur(dagar[j + 1]);

                    // Stigande: byt om första är varmare. Fallande: byt om första är kallare
                    bool byt = stigande ? forsta > andra : forsta < andra;
                    if (byt)
                    {
                        int temp = dagar[j];
                        dagar[j] = dagar[j + 1];
                        dagar[j + 1] = temp;
                    }
                }
            }
            return dagar;
        }

        // Ger dagarna som var varmare än tröskeln.
        // Samma knep som innan: räkna först, fyll sen
        public int[] FiltreraDagarOver(int troskel)
        {
            int antal = 0;
            for (int i = 0; i < AntalDagar; i++)
            {
                if (temperaturer[i] > troskel)
                {
                    antal++;
                }
            }

            int[] dagar = new int[antal];
            int plats = 0;
            for (int i = 0; i < AntalDagar; i++)
            {
                if (temperaturer[i] > troskel)
                {
                    dagar[plats] = i + 1;
                    plats++;
                }
            }
            return dagar;
        }

        // Vanligaste temperaturen.
        // Vi gör en räknar-array där varje plats är en temperatur
        // (plats 0 = kallaste temperaturen) och räknar hur ofta varje temp kommer.
        // Om flera temperaturer kommer lika många gånger skickar vi tillbaka alla.
        // Hur många gånger det blev skickas tillbaka med out, så Program kan
        // säga till om ingen temperatur kommer mer än en gång
        public int[] HittaVanligasteTemperaturer(out int antalGanger)
        {
            int lagsta = HittaLagstaTemperatur();
            int hogsta = HittaHogstaTemperatur();
            int[] raknare = new int[hogsta - lagsta + 1];

            for (int i = 0; i < AntalDagar; i++)
            {
                raknare[temperaturer[i] - lagsta]++;
            }

            // Hitta högsta antalet
            antalGanger = 0;
            for (int i = 0; i < raknare.Length; i++)
            {
                if (raknare[i] > antalGanger)
                {
                    antalGanger = raknare[i];
                }
            }

            // Hur många temperaturer har det antalet?
            int antalVanligaste = 0;
            for (int i = 0; i < raknare.Length; i++)
            {
                if (raknare[i] == antalGanger)
                {
                    antalVanligaste++;
                }
            }

            // Lägg in dem i en array. plats + lagsta = själva temperaturen
            int[] vanligaste = new int[antalVanligaste];
            int plats = 0;
            for (int i = 0; i < raknare.Length; i++)
            {
                if (raknare[i] == antalGanger)
                {
                    vanligaste[plats] = i + lagsta;
                    plats++;
                }
            }
            return vanligaste;
        }
    }
}
