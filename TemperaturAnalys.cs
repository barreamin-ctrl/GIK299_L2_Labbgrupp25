



using System.Security.Cryptography.X509Certificates;

namespace GIK299_L2_Labbgrupp25;


// Ansvarar för att lagra och analysera maj månads 31 temperaturer utan LINQ
public class TemperaturAnalys
{
    // Fast array med 31 platser (index 0-30 motsvarar 1-31 maj)
    private double[] temperaturer = new double[31];

    public TemperaturAnalys()
    {
        FyllArrayMedData();
    }
    
    // Fyller arrayen med slumpade temperaturer avrundade till en decimal
    private void FyllArrayMedData()
    {
        Random slump = new Random();
        for (int i = 0; i < temperaturer.Length; i++)
        {
            temperaturer[i] = Math.Round(slump.NextDouble() * 15 + 10, 1);
        }
    }
    
    // Skriver ut samtliga dagar i maj med tillhörande temperatur
    public void SkrivUtAlladagar()
    {
        Console.WriteLine("--- Temperatur i maj ---");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            
            // i + 1 gör om index 0-30 till dagnummer 1-31
            int dag = i + 1;
            Console.WriteLine($"Dag {dag}: {temperaturer[i]} grader");
        }
    }
    
    // Beräknar och returnerar medeltemperaturen för hela månaden
    public double BeraknaMedeltemperatur()
    {
        double summa = 0;
        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa += temperaturer[i];
        }
        double medel = summa / temperaturer.Length;
        return medel;
    }
    
    // Letar upp den högsta temperaturen i arrayen manuellt
    private double HittaMaxTemperatur()
    {
        double max = temperaturer[0];
        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > max)
            {
                max = temperaturer[i];
            }
        }
        return max;
    }
    
    // Letar upp den lägsta temperaturen i arrayen manuellt
    private double HittaMinTemperatur()
    {
        double min = temperaturer[0];
        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] < min)
            {
                min = temperaturer[i];
            }
        }
        return min;
    }
    
    // Skriver ut högsta temperatur och alla dagar då den inträffar
    public void SkrivUtMaxTemperatur()
    {
        double maxTemp = HittaMaxTemperatur();
        Console.Write($"Högsta temperatur i maj: {maxTemp} grader (Dag: ");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == maxTemp)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine(")");
    }
    
    // Skriver ut lägsta temperatur och alla dagar då den inträffar
    public void SkrivUtMinTemperatur()
    {
        double minTemp = HittaMinTemperatur();
        Console.Write($"Lägsta temperatur i maj: {minTemp} grader (Dag: ");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == minTemp)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine(")");
    }   
    
    // Beräknar mediantemperaturen på en sorterad kopia av arrayen
    public double BeraknaMediantemperatur()
    {
        
        // Kopierar arrayen så att originalordningen för dagarna inte ändras
        double[] kopia = new double[temperaturer.Length];
        Array.Copy(temperaturer, kopia, temperaturer.Length);
        Array.Sort(kopia);

        int mitten = kopia.Length / 2;
        // Vid udda antal (31) är medianen det mittersta elementet; vid jämnt tas 
        if (kopia.Length % 2 != 0)
        {
            return kopia[mitten];
        }
        else
        {
            return (kopia[mitten - 1] + kopia[mitten]) / 2.0;
        }
    }
    
    // Sorterar temperaturerna stigande eller fallande och behåller kopplingen till dagnummer
    public void SkrivUtSorteradeTemperaturer(bool stigande)
    {
        double[] kopia = new double[temperaturer.Length];
        Array.Copy(temperaturer, kopia, temperaturer.Length);
        
        // Skapar en seperat array med dagnummer 1-31 som sorteras parallelt med kopia 
        int[] dagar = new int[temperaturer.Length];
        for (int i = 0; i < dagar.Length; i++)
        {
            dagar[i] = i + 1;
        }
        Array.Sort(kopia,dagar);
        
        // Vänder båda arrayerna om användaren valt fallande ordning
        if (!stigande)
        {
            Array.Reverse(kopia);
            Array.Reverse(dagar);
        }

        string ordning = stigande ? "stigande" : "fallande";
        Console.WriteLine($"\n--- Temperatur i {ordning} ordning ---");
        for (int i = 0; i < kopia.Length; i++)
        {
            Console.WriteLine($"Dag {dagar[i]}: {kopia[i]} grader");
        }
    }
    
    // Skriver ut alla dagar som har högre temperatur än angivet tröskelvärde
    public void FiltreraOverTroskelvarde(double troskel)
    {
        Console.WriteLine($"\n--- Dagar varmare än {troskel} grader ---");
        bool hittad = false;
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > troskel)
            {
                Console.WriteLine($"Dag {i + 1}: {temperaturer[i]} grader");
                hittad = true;
            }
        }
        if (!hittad)
        {
            Console.WriteLine("Inga dagar översteg tröskelvärdet.");
        }
    }
    
    // Visar vald dag samt dagen före och efter (med hänsyn till 1 maj och 31 maj)
    public void VisaDagInfo(int dag)
    {
        int index = dag - 1;
        Console.WriteLine($"\n--- Info för {dag} maj ---");
        Console.WriteLine($"Vald dag ({dag} maj): {temperaturer[index]} grader");

        // Första dagen i maj (index 0) har ingen föregående dag i månaden
        if (index > 0)
        {
            Console.WriteLine($"Dagen före ({dag - 1} maj): {temperaturer[index - 1]} grader");
        }
        else
        {
            Console.WriteLine("Dagen före: Ingen (det är 1 maj).");
        }

        // Sista dagen i maj (index 30) har ingen efterföljande dag i månaden
        if (index < temperaturer.Length - 1)
        {
            Console.WriteLine($"Dagen efter ({dag + 1} maj): {temperaturer[index + 1]} grader");
        }
        else
        {
            Console.WriteLine("Dagen efter: Ingen (det är 31 maj).");
        }
    }
    
        // Räknar manuellt hur många gånger varje temperatur förekommer och skriver ut
       public void SkrivUtVanligasteTemperaturer()
    {
        int maxAntal = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            int antal = 0;
            for (int j = 0; j < temperaturer.Length; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    antal++;
                }
            }
            if (antal > maxAntal)
            {
                maxAntal = antal;
            }
        }

        if (maxAntal <= 1)
        {
            // Kontrollerar om temperaturen redan skrivits ut så den inte upprepas
            Console.WriteLine("\nVanligaste temperaturer: Alla temperaturer i maj är unika.");
            return;
        }

        Console.Write($"\nVanligaste temperatur ({maxAntal} dagar): ");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            bool redanUtskriven = false;
            for (int k = 0; k < i; k++)
            {
                if (temperaturer[k] == temperaturer[i])
                {
                    redanUtskriven = true;
                    break;
                }
            }
            if (!redanUtskriven)
            {
                int antal = 0;
                for (int j = 0; j < temperaturer.Length; j++)
                {
                    if (temperaturer[j] == temperaturer[i])
                    {
                        antal++;
                    }
                }
                if (antal == maxAntal)
                {
                    Console.Write($"{temperaturer[i]} grader ");
                }
            }
        }
        Console.WriteLine();
    }
}

    


