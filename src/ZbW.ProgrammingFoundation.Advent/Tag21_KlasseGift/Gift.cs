namespace ZbW.ProgrammingFoundation.Advent.Tag21_KlasseGift;

// ============================================================
// HILFSKLASSE: Gift – ein Geschenk mit Name, Empfänger und Gewicht.
// Aufgabe: siehe README.md
// ============================================================

/// <summary>
///   Ein Geschenk aus der Werkstatt.
/// </summary>
public class Gift
{
  private double _weight;
  public Gift(string name, string recipient, double weight)
  {
    Name = name;
    Recipient = recipient;
    Weight = weight;
  }

  /// <summary>
  ///   Bezeichnung des Geschenks.
  /// </summary>
  public string Name { get; set; }

  /// <summary>
  ///   Name der beschenkten Person.
  /// </summary>
  public string Recipient { get; set; }

  /// <summary>
  ///   Gewicht in kg. Muss grösser als 0 sein.
  /// </summary>
  public double Weight
  {
    get { return _weight; }
    set
    {
      if (value <= 0)
      {
        throw new ArgumentException("Das Gewicht muss grösser als 0 sein.");
      }

      _weight = value;
    }
  }

  /// <summary>
  ///   Liefert eine lesbare Beschreibung des Geschenks.
  /// </summary>
  public override string ToString()
  {
    return $"{Name} für {Recipient} ({Weight:F2} kg)";
  }
}
