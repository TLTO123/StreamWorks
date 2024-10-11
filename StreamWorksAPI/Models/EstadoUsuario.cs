using System;
using System.Collections.Generic;

namespace StreamWorks.Models;

public partial class EstadoUsuario
{
    public int IdEstadoUsuario { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
