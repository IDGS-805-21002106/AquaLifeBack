namespace AquaLifeBack.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; }

        public string Correo { get; set; }

        public string Contrasena { get; set; }

        public string? Rol { get; set; }

        public List<Venta>? Ventas { get; set; }
    }

}
