//Hello Word
using System;
using System.Collections.Generic;

namespace AT_SAEP2.Models;

public partial class Centraldecusto
{
    public int Codigo { get; set; }

    public string NomeCentral { get; set; } = null!;

    public decimal? ValorMetaAnual { get; set; }
}
