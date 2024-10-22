using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Temporadum
{
    public string? IdTemporada { get; set; } = null!;

    public string NombreTemporada { get; set; } = null!;

    public string IdSerie { get; set; } = null!;

    public virtual ICollection<Capitulo> Capitulos { get; set; } = new List<Capitulo>();

    public virtual Serie? IdSerieNavigation { get; set; } = null!;
}
