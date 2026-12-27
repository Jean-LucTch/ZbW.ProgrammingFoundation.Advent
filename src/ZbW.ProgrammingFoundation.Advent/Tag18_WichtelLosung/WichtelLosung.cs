namespace ZbW.ProgrammingFoundation.Advent.Tag18_WichtelLosung;

// ============================================================
// TAG 18 – Wichtel-Losung (🧩 Coden | ⭐⭐ Mittel | ~20 Min.)
//
// Lost aus, wer wen beschenkt. Niemand zieht sich selbst.
//
// Anforderungen:
//   - List<string> mit 6 Namen
//   - Zufällige Zuteilung, jede Person genau einmal als Schenker und Beschenkte
//   - Niemand beschenkt sich selbst
//   - Ergebnis in Dictionary<string, string> (Schenker → Beschenkter)
// ============================================================


public static class WichtelLosung
{

  /// <summary>
  ///   Lost aus, wer wen beschenkt.
  /// </summary>
  /// <param name="names">Alle Teilnehmenden.</param>
  /// <param name="random">Zufallsgenerator.</param>
  /// <returns>Zuteilung Schenker → Beschenkter.</returns>

  public static Dictionary<string, string> Draw(List<string> names, Random random)
  {
    List<string> receivers = new List<string>(names);

    do
    {
      Shuffle(receivers, random);
    } while (HasSelfAssignment(names, receivers));

    Dictionary<string, string> pairs = new Dictionary<string, string>();
    for (int i = 0; i < names.Count; i++)
    {
      pairs[names[i]] = receivers[i];
    }

    return pairs;
  }

  /// <summary>
  ///   Mischt eine Liste mit dem Tausch-Verfahren (Fisher-Yates).
  /// </summary>
  private static void Shuffle(List<string> list, Random random)
  {
    for (int i = list.Count - 1; i > 0; i--)
    {
      int j = random.Next(i + 1);
      string temp = list[i];
      list[i] = list[j];
      list[j] = temp;
    }
  }

  /// <summary>
  ///   Prüft, ob jemand sich selbst gezogen hat.
  /// </summary>
  private static bool HasSelfAssignment(List<string> givers, List<string> receivers)
  {
    for (int i = 0; i < givers.Count; i++)
    {
      if (givers[i] == receivers[i])
      {
        return true;
      }
    }

    return false;
  }

  /// <summary>
  ///   Führt die Losung durch und gibt das Ergebnis aus.
  /// </summary>
  public static void Start()
  {
    List<string> names = new List<string> { "Anna", "Fritz", "Lumi", "Pips", "Tinka", "Bo" };
    Dictionary<string, string> pairs = Draw(names, new Random());

    foreach (KeyValuePair<string, string> pair in pairs)
    {
      Console.WriteLine($"{pair.Key,-6} → {pair.Value}");
    }
  }
}
