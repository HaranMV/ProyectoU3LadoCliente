namespace ProyectoU3LadoCliente.Models.DTOs
{
    public class EstructuraDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = null!;

        public string Subtitulo { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public string Ejemplo { get; set; } = null!;
    }
}
