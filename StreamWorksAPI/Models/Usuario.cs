using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class Usuario
{
    public string? IdUsuario { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public int? Edad { get; set; }

    public string Clave { get; set; } = null!;

    public string IdMembresia { get; set; } = null!;

    public int? IdTipoUsuario { get; set; }

    public int? IdEstadoUsuario { get; set; }

    public virtual EstadoUsuario? oEstadoUsuario { get; set; } = null!;

    public virtual Membresium? oMembresia { get; set; } = null!;

    public virtual TipoUsuario? oTipoUsuario { get; set; } = null!;

    public virtual ICollection<Perfil> Perfils { get; set; } = new List<Perfil>();
}
