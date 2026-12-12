namespace ZbW.ProgrammingFoundation.Advent.Tag07_Countdown;

// ============================================================
// TAG 7 – Countdown bis Heiligabend (🧩 Coden | ⭐ Einfach | ~10 Min.)
//
// Gibt die Tage 1 bis 24 aus und markiert Sonntage und Heiligabend.
//
// Anforderungen:
//   - for-Schleife von 1 bis 24
//   - Sonntage (6, 13, 20) mit % erkennen und mit 🕯️ markieren
//   - Tag 24 mit 🎄 markieren
// ============================================================

public static class Countdown
{
  /// <summary>
  ///   Gibt den Countdown bis Heiligabend aus.
  /// </summary>
  public static void Start()
  {
    // TODO 1: for-Schleife von 1 bis 24 (inklusive!)
    for (int day = 1; day <= 24; day++)
    {
      if(day == 24){ Console.WriteLine($"Tag {day} 🎄"); }
      else if (day % 7 == 6)
      {
        Console.WriteLine($"Tag {day} 🕯️");
      }
      else
      {
        Console.WriteLine($"Tag {day}"); }
    }
  }
}
