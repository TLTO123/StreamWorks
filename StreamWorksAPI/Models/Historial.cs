using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Historial
{
    public int IdHistorial { get; set; }

    public string IdPerfil { get; set; } = null!;

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
