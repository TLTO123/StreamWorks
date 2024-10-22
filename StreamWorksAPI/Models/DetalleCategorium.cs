using System;
using System.Collections.Generic;

namespace StreamWorksAPI.Models;

public partial class DetalleCategorium
{
    public string? IdCategoria { get; set; } = null!;

    public int? IdDescripcion { get; set; }

    public virtual Categorium? IdCategoriaNavigation { get; set; } = null!;

    public virtual Descripcion? IdDescripcionNavigation { get; set; } = null!;
}
