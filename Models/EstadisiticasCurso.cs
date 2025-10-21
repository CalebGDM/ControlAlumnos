namespace ControlAlumnos.Models
{
    public class EstadisticasCurso
    {
        public string CursoNombre { get; set; } = string.Empty;
        public int TotalEstudiantes { get; set; }
        public double PromedioGeneral { get; set; }
        public int Aprobados { get; set; }
        public int Reprobados { get; set; }
        public int Ordinarios { get; set; }
        public double CalificacionMaxima { get; set; }
        public double CalificacionMinima { get; set; }
    }
}
