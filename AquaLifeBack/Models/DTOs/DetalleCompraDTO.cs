namespace AquaLifeBack.Models.DTOs
{
    public class DetalleCompraDTO
    {
        public int? InsumoId { get; set; }         
        public string? NombreInsumo { get; set; }  
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

    }
}
