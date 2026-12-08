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
    }
}

 
 