using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Tarea2_PAW.Controllers
{
    public class CuentaController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
            {
                ViewBag.Error = "Debe ingresar un nombre de usuario.";
                return View();
            }

            Session["UsuarioActual"] = usuario;
            return RedirectToAction("Index", "Tarea");
        }

        public ActionResult Logout()
        {
            Session.Remove("UsuarioActual");
            return RedirectToAction("Login", "Cuenta");
        }
    }
}
