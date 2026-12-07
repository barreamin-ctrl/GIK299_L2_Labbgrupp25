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

        double maxTemp = analys.HittMaxTemperatur();
        Console.WriteLine($"Högsta temperatur i maj: {maxTemp} grader");

        double minTemp = analys.HittaminTemperatur();
        Console.WriteLine($"Lägsta temperatur i maj: {minTemp} grader");
    }
}

 
 