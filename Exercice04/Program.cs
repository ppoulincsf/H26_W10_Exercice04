namespace Exercice04
{
  public class Program
  {
    public static void Main(string[] args)
    {
      PrintNumbers();                   // Question 1.2
      ComputeSum();                     // Question 1.3
      AddUntilThreshold();              // Question 1.4
      ComputeSumOfDigits();             // Question 1.5
    }

    public static void PrintNumbers()
    {
      // Entrées
      int numberMin = 3;
      int numberMax = 9;

      // A compléter
    }

    public static void ComputeSum()
    {
      //Entrées
      int limitNumber = 5;

      // A compléter
    }

    public static void AddUntilThreshold()
    {
      int threshold = 28;

      // A compléter
    }
    public static void ComputeSumOfDigits()
    {
      // Entrées
      int number = 123;

      // A compléter
    }


























    public static void GreatestCommonDivisor()
    {
      // Entrées
      int a = 12;
      int b = 21;

      // Traitements
      int pgcd = a;
      while (b != 0)
      {
        int remaining = a % b;
        a = b;
        b = remaining;
      }

      // Sorties
      pgcd = a;
    }
  }
}
