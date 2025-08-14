namespace AquaLifeBack.Models
{
    public class Cotizacion
    {
        public int Id { get; set; }

        public string Nombre { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }

        public string Correo { get; set; }
        public string Telefono { get; set; }

        public string Estado { get; set; }
        public string Ciudad { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string ProductoNombre { get; set; }
        public int ProductoId { get; set; }

        public decimal PrecioFinal { get; set; }

        public string EstadoCotizacion { get; set; }

        public int? UsuarioId { get; set; } 

        public Usuario? Usuario { get; set; }

    }


}
