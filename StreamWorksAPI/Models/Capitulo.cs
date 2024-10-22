using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Capitulo
{
    public string? IdCapitulo { get; set; } = null!;

    public string NombreCapitulo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string IdTemporada { get; set; } = null!;

    public virtual Temporadum? IdTemporadaNavigation { get; set; } = null!;
}
