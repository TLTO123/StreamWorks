using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StreamWorksAPI.Models;

public partial class DetalleHistorial
{
    [Key]
    public int IdHistorial { get; set; }

    public int IdDescripcion { get; set; }

    public virtual Descripcion IdDescripcionNavigation { get; set; } = null!;

    public virtual Historial IdHistorialNavigation { get; set; } = null!;
}
