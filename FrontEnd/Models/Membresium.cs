namespace StreamWorks.Models
{
    public class Membresium
    {
        public string IdMembresia { get; set; } = null!;

        public string Membresia { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public decimal Costo { get; set; }

        public int CantidadPerfiles { get; set; }

        public string CalidadVideo { get; set; } = null!;
    }
}
