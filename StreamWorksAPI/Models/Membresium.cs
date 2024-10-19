using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Membresium
{
    public string IdMembresia { get; set; } = null!;

    public string Membresia { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal Costo { get; set; }

    public int CantidadPerfiles { get; set; }

    public string CalidadVideo { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
