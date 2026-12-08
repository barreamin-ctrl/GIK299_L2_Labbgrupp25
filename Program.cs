using System;

namespace GIK299_L2_Labbgrupp25;

// Startpunkt som skapar analysklassen och kör programmets menyer/utskrifter
class Program
{
    static void Main(string[] args)
    {
        TemperaturAnalys analys = new TemperaturAnalys();
        analys.SkrivUtAlladagar();

        double medelTemp = analys.BeraknaMedeltemperatur();
        Console.WriteLine($"\nMedeltemperatur i maj: {medelTemp:F1} grader");

        analys.SkrivUtMaxTemperatur();
        analys.SkrivUtMinTemperatur();

        double medianTemp = analys.BeraknaMediantemperatur();
        Console.WriteLine($"Mediantemperatur i maj: {medianTemp:F1} grader");

        // Allt annat än "F" (t.ex. "S" eller tom tryckning) ger stigande ordning
        Console.Write("\nSortera temperaturerna stigande (S) eller fallande (F)? ");
        string val = Console.ReadLine()?.Trim().ToUpper() ?? "S";
        bool stigande = val != "F";
        analys.SkrivUtSorteradeTemperaturer(stigande);

        // TryParse förhindrar krasch om användaren skriver text i stället för ett tal
        Console.Write("\nAnge ett tröskelvärde i grader: ");
        double troskel;
        while (!double.TryParse(Console.ReadLine(), out troskel))
        {
            Console.Write("Ogiltigt tal. Försök igen (t.ex 18,5): ");
        }
        analys.FiltreraOverTroskelvarde(troskel);
        
        // Validerar både att inmatningen är ett heltal och att dagen finns i maj (1-31)
        Console.Write("\nAnge en dag i maj (1-31): ");
        int dag;
        while (!int.TryParse(Console.ReadLine(), out dag) || dag < 1 || dag > 31)
        {
            Console.Write("Felaktig dag. Ange ett heltal mellan 1 och 31: ");
        }
        analys.VisaDagInfo(dag);

        analys.SkrivUtVanligasteTemperaturer();
    
    }
}

 
 