using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Descripcion
{
    public int? IdDescripcion { get; set; }

    public string DescripcionT { get; set; } = null!;

    public int? Año { get; set; }

    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();

    public virtual ICollection<Serie> Series { get; set; } = new List<Serie>();
}
