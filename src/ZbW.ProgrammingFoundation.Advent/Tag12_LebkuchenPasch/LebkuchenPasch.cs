namespace ZbW.ProgrammingFoundation.Advent.Tag12_LebkuchenPasch;

// ============================================================
// TAG 12 – Lebkuchen-Pasch (🧩 Coden | ⭐ Einfach | ~15 Min.)
//
// Simuliert, wie viele Würfe man im Schnitt für einen Pasch braucht.
//
// Anforderungen:
//   - Zwei Würfel (1–6) werfen, bis ein Pasch fällt; Würfe zählen
//   - 1000 Spiele simulieren
//   - Durchschnitt mit :F2 ausgeben (erwartet: etwa 6)
// ============================================================

public static class LebkuchenPasch
{
  public const int Games = 1000;

  /// <summary>
  ///   Würfelt mit zwei Würfeln, bis ein Pasch fällt.
  /// </summary>
  /// <param name="random">Zufallsgenerator, der für alle Spiele verwendet wird.</param>
  /// <returns>Anzahl Würfe bis zum Pasch.</returns>
  public static int RollUntilDouble(Random random)
  {
    // TODO 1: Zähler für Würfe anlegen
    int counter = 0;
    int dice1 = 0;
    int dice2 = 0;

    // TODO 2: Schleife: zwei Würfel werfen (random.Next(1, 7)), Zähler erhöhen,
    //         bis beide Würfel gleich sind (do-while passt gut)
    do
    {
      dice1 = random.Next(1, 7);
      dice2 = random.Next(1, 7);
      counter++;
    } while (dice1 != dice2);

    // TODO 3: Anzahl Würfe zurückgeben
    return counter;
  }

  /// <summary>
  ///   Simuliert 1000 Spiele und gibt den Durchschnitt aus.
  /// </summary>
  public static void Start()
  {
    // TODO 4: Ein Random-Objekt erzeugen
    Random random = new Random();

    // TODO 5: for-Schleife über Games, Würfe aufsummieren
    int total = 0;

    for (int i = 0; i < Games; i++)
    {
      total += RollUntilDouble(random);
    }

    // TODO 6: Durchschnitt berechnen ((double)total / Games) und mit :F2 ausgeben
    Console.WriteLine($"Durchschnitt: {(double)total / Games:F2}");
  }
}
