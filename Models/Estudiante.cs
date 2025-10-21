namespace ControlAlumnos.Models
{
    public class Estudiante
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string NumCuenta { get; set; }
        public required string Email { get; set; }
        public DateTime FechaIngreso { get; set; }
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();

    }
}
