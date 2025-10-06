using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tarea2_PAW.Models
{
    public class TareaModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public List<string> Lenguajes { get; set; } = new List<string>();
        public string RepoUrl { get; set; }
        public string Categoria { get; set; }
        public string Autor { get; set; }
        public DateTime Creado { get; set; } = DateTime.UtcNow;

        public List<int> Calificaciones { get; set; } = new List<int>();
        public double Promedio => Calificaciones.Count == 0 ? 0 : Math.Round(Calificaciones.Average(), 2);

        public List<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }

    public class Comentario
    {
        public string Autor { get; set; }
        public string Texto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}