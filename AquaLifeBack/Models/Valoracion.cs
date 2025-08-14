namespace AquaLifeBack.Models
{
    public class Valoracion
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; } // Usuario que deja la valoración
        public string Comentario { get; set; } = string.Empty;
        public int Calificacion { get; set; } // 1-5 estrellas
        public DateTime Fecha { get; set; } = DateTime.Now;
        public bool Aprobada { get; set; } = false; // false hasta que el admin apruebe

        // Relación opcional para mostrar datos del usuario
        public Usuario? Usuario { get; set; }
    }
}
