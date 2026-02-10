using System;

namespace SistemaCalificaciones.Models
{
    public class Alumno
    {
        public string Nombre { get; set; }
        public double Calificacion1 { get; set; }
        public double Calificacion2 { get; set; }
        public double Calificacion3 { get; set; }

        public double Promedio
        {
            get
            {
                return (Calificacion1 + Calificacion2 + Calificacion3) / 3;
            }
        }
    }
}