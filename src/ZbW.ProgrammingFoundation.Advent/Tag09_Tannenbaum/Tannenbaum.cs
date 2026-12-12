namespace ZbW.ProgrammingFoundation.Advent.Tag09_Tannenbaum;

// ============================================================
// TAG 9 – Tannenbaum in der Konsole (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Zeichnet einen Baum aus Sternchen mit Stamm.
//
// Anforderungen:
//   - Höhe 3–15 mit TryParse einlesen
//   - Verschachtelte Schleifen: Leerzeichen, dann Sterne
//   - Stamm "|" mittig unter dem Baum
//   - Bonus: Mit Random wird etwa jeder fünfte * zu einem o
// ============================================================

public static class Tannenbaum
{
  /// <summary>
  ///   Zeichnet einen Tannenbaum auf der Konsole.
  /// </summary>
  /// <param name="height">Anzahl Zeilen der Krone.</param>
  public static void DrawTree(int height)
  {
    for (int row = 0; row < height; row++)
    {
      for (int space = 0; space < height - row - 1; space++)
      {
        Console.Write(" ");
      }

      for (int star = 0; star < 2 * row + 1; star++)
      {
        Console.Write("*");
      }

      Console.WriteLine();
    }

    for (int space = 0; space < height - 1; space++)
    {
      Console.Write(" ");
    }

    Console.WriteLine("|");
  }

  /// <summary>
  ///   Liest die Höhe ein und zeichnet den Baum.
  /// </summary>
  public static void Start()
  {
    Console.Write("Gebe eine Zahl zwischen 3-15 ein: ");
     if (!int.TryParse(Console.ReadLine(), out int number) || number < 3 || number > 15) { Console.WriteLine("Eingabe ist ungültig"); return; }
     DrawTree(number);
  }
}
