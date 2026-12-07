namespace GIK299_L2_Labbgrupp25;

public class TemperaturAnalys
{
 private double[] temperaturer = new double[31];

 public TemperaturAnalys()
 {
  FyllArrayMedData();
 }

private void FyllArrayMedData()
 {
  Random slump = new Random();
  for (int i = 0; i < temperaturer.Length; i++)
  {
   temperaturer[i] = Math.Round(slump.NextDouble() * 15 + 10, 1);
  }
 }
public void SkrivUtAlladagar()
{
  Console.WriteLine("--- Temperatur i maj ---");
  for (int i = 0; i < temperaturer.Length; i++)
  {
   int dag = i + 1;
   Console.WriteLine($"Dag {dag}: {temperaturer[i]} grader");
  }
}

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

public double HittMaxTemperatur()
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

public double HittaminTemperatur()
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
}

