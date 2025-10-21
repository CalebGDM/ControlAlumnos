namespace ControlAlumnos.Models
{
    public class EstadisticasEstudiante
    {
        public string EstudianteNombre { get; set; } = string.Empty;
        public string EstudianteMatricula { get; set; } = string.Empty;
        public int TotalCursos { get; set; }
        public decimal PromedioGeneral { get; set; }
        public int CursosAprobados { get; set; }
        public int CursosReprobados { get; set; }
        public int CursosOrdinarios { get; set; }
        public decimal MejorCalificacion { get; set; }
        public decimal PeorCalificacion { get; set; }
    }
}
