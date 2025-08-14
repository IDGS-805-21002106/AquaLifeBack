using static AquaLifeBack.Controllers.AquaController;

namespace AquaLifeBack.Models.DTOs
{
    public class ProductoDTO
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<ProductoInsumoDTO> Insumos { get; set; }
    }
}
