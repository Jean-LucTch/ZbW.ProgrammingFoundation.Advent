namespace ZbW.ProgrammingFoundation.Advent.Tag15_WunschzettelStatistik;

// ============================================================
// TAG 15 – Wunschzettel-Statistik (🧩 Coden | ⭐⭐ Mittel | ~15 Min.)
//
// Summe, Maximum und Durchschnitt von Geschenkpreisen, ohne LINQ.
//
// Anforderungen:
//   - Sum, Max, Average für decimal[]
//   - Überladung Average(int[]) für die Kinderalter
//   - Ausgabe als kleine Tabelle
// ============================================================

public static class WunschzettelStatistik
{
  /// <summary>
  ///   Summiert alle Werte.
  /// </summary>
  public static decimal Sum(decimal[] values)
  {
    return values.Sum();
  }

  /// <summary>
  ///   Liefert den grössten Wert.
  /// </summary>
  public static decimal Max(decimal[] values)
  {
    return values.Max();
  }

  /// <summary>
  ///   Liefert den Durchschnitt von decimal-Werten.
  /// </summary>
  public static decimal Average(decimal[] values)
  {
    decimal sum = Sum(values);
    return sum / values.Length;
  }

  /// <summary>
  ///   Liefert den Durchschnitt von int-Werten (Überladung).
  /// </summary>
  public static double Average(int[] values)
  {
    double avg = 0.00;
    foreach (var value in values)
    {
      avg +=  (double)value;
    }
    return avg / values.Length;
  }

  /// <summary>
  ///   Gibt die Statistik aus.
  /// </summary>
  public static void Start()
  {
    decimal[] prices = { 24.90m, 189.00m, 12.50m, 79.90m, 45.00m, 61.00m };
    int[] ages = { 6, 9, 11, 4, 12 };

    // Hinweis: Methoden aufrufen und als Tabelle ausgeben, siehe README.md.
    Console.WriteLine($"Anzahl Wünsche      : {prices.Length}");
    Console.WriteLine($"Summe               : {Sum(prices):F2} CHF");
    Console.WriteLine($"Teuerster           : {Max(prices):F2} CHF");
    Console.WriteLine($"Durchschnitt        : {Average(prices):F2} CHF");
    Console.WriteLine($"Durchschnitt Alter  : {Average(ages):F2} Jahre");
  }
}
