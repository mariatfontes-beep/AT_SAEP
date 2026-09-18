using System;
using System.Collections.Generic;

namespace AT_SAEP2.Models;

public partial class Departamento
{
    public int Codigo { get; set; }

    public string Descricao { get; set; } = null!;

    public ulong? Ativo { get; set; }
}
