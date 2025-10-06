using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Tarea2_PAW.Helpers;
using Tarea2_PAW.Models;

namespace Tarea2_PAW.Controllers
{
    public class TareaController : Controller
    {
        public ActionResult Index()
        {
            var tareas = TareaRepository.ObtenerTodas().OrderByDescending(t => t.Creado);
            return View(tareas);
        }

        public ActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public JsonResult CrearAjax(TareaModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Titulo))
                return Json(new { success = false, message = "El título es obligatorio" });
            if (string.IsNullOrWhiteSpace(model.Descripcion))
                return Json(new { success = false, message = "La descripción es obligatoria" });

            var usuario = Session["UsuarioActual"] as string ?? "anónimo";
            model.Autor = usuario;
            model.Id = Guid.NewGuid().ToString();
            model.Creado = DateTime.UtcNow;

            TareaRepository.Agregar(model);
            return Json(new { success = true });
        }

        public ActionResult Editar(string id)
        {
            var t = TareaRepository.ObtenerPorId(id);
            if (t == null) return HttpNotFound();

            var usuario = Session["UsuarioActual"] as string ?? "anónimo";
            if (t.Autor != usuario) return new HttpStatusCodeResult(403);

            return View(t);
        }

        [HttpPost]
        public ActionResult Editar(TareaModel model)
        {
            var usuario = Session["UsuarioActual"] as string ?? "anónimo";
            var existente = TareaRepository.ObtenerPorId(model.Id);
            if (existente == null) return HttpNotFound();
            if (existente.Autor != usuario) return new HttpStatusCodeResult(403);

            existente.Titulo = model.Titulo;
            existente.Descripcion = model.Descripcion;
            existente.Lenguajes = model.Lenguajes;
            existente.RepoUrl = model.RepoUrl;
            existente.Categoria = model.Categoria;

            TareaRepository.Actualizar(existente);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public JsonResult EliminarAjax(string id)
        {
            var existente = TareaRepository.ObtenerPorId(id);
            if (existente == null)
                return Json(new { success = false, message = "No encontrada" });

            var usuario = Session["UsuarioActual"] as string ?? "anónimo";
            if (existente.Autor != usuario)
                return Json(new { success = false, message = "No autorizado" });

            TareaRepository.Eliminar(id);
            return Json(new { success = true });
        }

        public ActionResult Detalle(string id)
        {
            var tarea = TareaRepository.ObtenerPorId(id);
            if (tarea == null) return HttpNotFound();

            var recientes = Session["VistasRecientes"] as List<string> ?? new List<string>();

            if (!recientes.Contains(id))
            {
                recientes.Insert(0, id);
                if (recientes.Count > 5) 
                    recientes.RemoveAt(recientes.Count - 1);
            }

            Session["VistasRecientes"] = recientes;
            return View(tarea);
        }

        [HttpPost]
        public JsonResult Calificar(string id, int puntuacion)
        {
            var tarea = TareaRepository.ObtenerPorId(id);
            if (tarea == null)
                return Json(new { success = false, message = "Tarea no encontrada" });

            if (puntuacion < 1 || puntuacion > 5)
                return Json(new { success = false, message = "La calificación debe ser de 1 a 5" });

            tarea.Calificaciones.Add(puntuacion);
            TareaRepository.Actualizar(tarea);

            return Json(new { success = true, promedio = tarea.Promedio });
        }

        [HttpPost]
        public JsonResult Comentar(string id, string texto)
        {
            var tarea = TareaRepository.ObtenerPorId(id);
            if (tarea == null)
                return Json(new { success = false, message = "Tarea no encontrada" });

            if (string.IsNullOrWhiteSpace(texto))
                return Json(new { success = false, message = "El comentario no puede estar vacío" });

            var autor = Session["UsuarioActual"] as string ?? "Anónimo";
            tarea.Comentarios.Add(new Comentario
            {
                Autor = autor,
                Texto = texto
            });
            TareaRepository.Actualizar(tarea);

            return Json(new
            {
                success = true,
                autor = autor,
                texto = texto,
                fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
            });
        }

        public ActionResult MisTareas()
        {
            var usuario = Session["UsuarioActual"] as string;
            if (string.IsNullOrEmpty(usuario))
                return RedirectToAction("Login", "Cuenta");

            var todas = TareaRepository.ObtenerTodas();
            var mias = todas.Where(t => t.Autor == usuario)
                            .OrderByDescending(t => t.Creado)
                            .ToList();

            return View(mias);
        }


    }
}