using static AquaLifeBack.Controllers.AquaController;

namespace AquaLifeBack.Models.DTOs
{
    public class ProductoConInsumosDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public List<ProductoInsumoDetalleDTO> ProductoInsumos { get; set; }
    }
}
