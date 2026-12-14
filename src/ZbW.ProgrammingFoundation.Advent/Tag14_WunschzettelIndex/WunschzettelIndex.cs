namespace ZbW.ProgrammingFoundation.Advent.Tag14_WunschzettelIndex;

// ============================================================
// TAG 14 – Der Wunschzettel-Index (🔍 Was gibt das aus? | ⭐ Einfach | ~10 Min.)
//
// Array-Index, Value Type und Reference Type als Parameter.
//
// Anforderungen:
//   - Ausgaben A bis E vorhersagen, danach starten (Menü: 14)
//   - Erklären: Warum ändert sich das eine Original und das andere nicht?
// ============================================================

public static class WunschzettelIndex
{
  /// <summary>
  ///   Verdoppelt einen Wert – oder versucht es zumindest.
  /// </summary>
  /// <param name="x">Der Wert.</param>
  public static void DoubleValue(int x)
  {
    x = x * 2;
  }

  /// <summary>
  ///   Fügt der Liste einen Wunsch hinzu.
  /// </summary>
  /// <param name="list">Die Wunschliste.</param>
  public static void AddWish(List<string> list)
  {
    list.Add("Schlitten");
  }

  /// <summary>
  ///   Gibt die Ausgaben A bis E aus.
  /// </summary>
  public static void Start()
  {
    string[] wishes = { "Velo", "Buch", "Lego", "Pulli" };

    Console.WriteLine($"A: {wishes[wishes.Length - 1]}");   // Vermutung: Pulli
    Console.WriteLine($"B: {wishes[1]}");                   // Vermutung: Buch

    int gifts = 5;
    DoubleValue(gifts);
    Console.WriteLine($"C: {gifts}");                       // Vermutung: 5

    List<string> wishList = new List<string> { "Velo" };
    AddWish(wishList);
    Console.WriteLine($"D: {wishList.Count}");              // Vermutung: 2
    Console.WriteLine($"E: {wishList[wishList.Count - 1]}"); // Vermutung: Schlitten

    // gift wird nicht verdoppelt, weil nur in der Methode der Wert ausgewertet wird, aber die Methode keinen rückwert übermittelt zu gifts man Müsste gifts = DoubleValue(gifts); schreiben und einen int & int als methode ausgabe angeben.
    // AddWish funktioniert, da die liste weitergegeben wird und in der methode mit add ein Listen element hinzugefügt wird, das funktioniert
  }
}
