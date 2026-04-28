using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class EstadosController : Controller
    {
        public ActionResult ListadoEstados()
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                List<Estado> lista = FabricaLogica.GetLogicaEstado().ListadoEstados(empLog);

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Estado>());
            }
        }

        [HttpPost]
        public ActionResult ListadoEstados(string nombre)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                List<Estado> lista = FabricaLogica.GetLogicaEstado().ListadoEstados(empLog);
                List<Estado> filtrada = new List<Estado>();

                foreach (Estado est in lista)
                {
                    if (est.NomEstado.ToUpper().Contains(nombre.ToUpper()))
                    {
                        filtrada.Add(est);
                    }
                }

                return View(filtrada);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Estado>());
            }
        }

        [HttpGet]
        public ActionResult AltaEstado()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AltaEstado(Estado unEst)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                FabricaLogica.GetLogicaEstado().AltaEstado(unEst, empLog);

                ViewBag.Mensaje = "Estado dado de alta correctamente.";

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public ActionResult ModificarEstado(string codigo)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                Estado unEst = FabricaLogica.GetLogicaEstado().Buscar(codigo, empLog);

                return View(unEst);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public ActionResult ModificarEstado(Estado unEst)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                FabricaLogica.GetLogicaEstado().ModificarEstado(unEst, empLog);

                ViewBag.Mensaje = "Estado modificado correctamente.";

                return View(unEst);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(unEst);
            }
        }

        public ActionResult BajaEstado(string codigo)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                Estado unEst = new Estado(codigo, "", "");

                FabricaLogica.GetLogicaEstado().BajaEstado(unEst, empLog);

                return RedirectToAction("ListadoEstados");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return RedirectToAction("ListadoEstados");
            }
        }
    }
}
