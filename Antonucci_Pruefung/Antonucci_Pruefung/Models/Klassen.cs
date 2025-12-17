using System;
using System.Collections.Generic;

namespace Antonucci_Pruefung.Models;

public partial class Klassen
{
    public int StundenplanId { get; set; }

    public string Klasse { get; set; } = null!;

    public DateOnly Datum { get; set; }

    public TimeOnly Uhrzeit { get; set; }

    public string Lehrer { get; set; } = null!;

    public string Schulzimmer { get; set; } = null!;
}
