namespace ControlAlumnos.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Codigo { get; set; }
        public required int Creditos { get; set; }
        public required string Profesor { get; set; }
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }
}
