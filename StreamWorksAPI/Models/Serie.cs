using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Serie
{
    public string? IdSerie { get; set; } = null!;

    public string Serie1 { get; set; } = null!;

    public int IdDescripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public virtual Descripcion? IdDescripcionNavigation { get; set; } = null!;

    public virtual ICollection<Temporadum> Temporada { get; set; } = new List<Temporadum>();
}
