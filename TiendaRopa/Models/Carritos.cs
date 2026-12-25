namespace TiendaRopa.Models
{
    public class Carritos
    {

        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int CamisetaId { get; set; }

        public int Cantidad { get; set; }

        public Camisetas Camiseta { get; set; }

    }
}
