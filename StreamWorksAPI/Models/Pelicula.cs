using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Pelicula
{
    public string? IdPelicula { get; set; } = null!;

    public string Pelicula1 { get; set; } = null!;

    public string Duracion { get; set; } = null!;

    public int? IdDescripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public virtual Descripcion? IdDescripcionNavigation { get; set; } = null!;
}
