using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using Newtonsoft.Json;
using Tarea2_PAW.Models;

namespace Tarea2_PAW.Helpers
{
    public static class TareaRepository
    {
        private static readonly string rutaArchivo = HostingEnvironment.MapPath("~/App_Data/tareas.json");

        private static List<TareaModel> CargarTodas()
        {
            if (!File.Exists(rutaArchivo))
                GuardarTodas(new List<TareaModel>());

            var json = File.ReadAllText(rutaArchivo);
            return JsonConvert.DeserializeObject<List<TareaModel>>(json) ?? new List<TareaModel>();
        }

        private static void GuardarTodas(List<TareaModel> lista)
        {
            var dir = Path.GetDirectoryName(rutaArchivo);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(rutaArchivo, JsonConvert.SerializeObject(lista, Formatting.Indented));
        }

        public static IEnumerable<TareaModel> ObtenerTodas() => CargarTodas();

        public static void Agregar(TareaModel t)
        {
            var lista = CargarTodas().ToList();
            lista.Add(t);
            GuardarTodas(lista);
        }

        public static void Actualizar(TareaModel t)
        {
            var lista = CargarTodas().ToList();
            var idx = lista.FindIndex(x => x.Id == t.Id);
            if (idx >= 0)
            {
                lista[idx] = t;
                GuardarTodas(lista);
            }
        }

        public static void Eliminar(string id)
        {
            var lista = CargarTodas().ToList();
            lista.RemoveAll(x => x.Id == id);
            GuardarTodas(lista);
        }

        public static TareaModel ObtenerPorId(string id) => CargarTodas().FirstOrDefault(x => x.Id == id);
    }
}
