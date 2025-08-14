using static AquaLifeBack.Controllers.AquaController;

namespace AquaLifeBack.Models.DTOs
{
    public class CompraConProveedorDTO
    {
        public int Id { get; set; }
        public string Fecha { get; set; }
        public decimal Total { get; set; }
        public string NombreProveedor { get; set; }
        public List<DetalleCompraConNombreDTO> DetallesCompra { get; set; }
    }
}
