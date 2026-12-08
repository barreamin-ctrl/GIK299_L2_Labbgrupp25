using System;

namespace GIK299_L2_Labbgrupp25;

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

        Console.Write("\nSortera temperaturerna stigande (S) eller fallande (F)? ");
        string val = Console.ReadLine()?.Trim().ToUpper() ?? "S";
        bool stigande = val != "F";
        analys.SkrivUtSorteradeTemperaturer(stigande);

        Console.Write("\nAnge ett tröskelvärde i grader: ");
        double troskel;
        while (!double.TryParse(Console.ReadLine(), out troskel))
        {
            Console.Write("Ogiltigt tal, Försök igen (t.ex 18,5): ");
        }
        analys.FiltreraOverTroskelvarde(troskel);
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

 
 