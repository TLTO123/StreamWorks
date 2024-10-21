using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Perfil
{
    public string IdPerfil { get; set; } = null!;

    public string NombrePerfil { get; set; } = null!;

    public string Foto { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public int Estado { get; set; }

    public virtual ICollection<Historial> Historials { get; set; } = new List<Historial>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
