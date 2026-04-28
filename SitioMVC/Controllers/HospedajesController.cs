using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;


namespace SitioMVC.Controllers
{
    public class HospedajesController : Controller
    {
        public ActionResult ListadoHospedajes()
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                List<Hospedaje> lista = FabricaLogica.GetLogicaHospedaje().ListaHospedajes(empLo);
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Hospedaje>());
            }
        }

        
        public ActionResult BuscarHospedaje(string id)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");


                Hospedaje hospedaje = FabricaLogica.GetLogicaHospedaje().Buscar(id, empLo);

                if (hospedaje == null)
                {
                    TempData["Error"] = "Hospedaje no encontrado.";
                    return RedirectToAction("ListadoHospedajes");
                }

                return View(hospedaje);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("ListadoHospedajes");
            }
        }


        public ActionResult AltaHospedaje()
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            ViewBag.ListaTipos = new List<SelectListItem>
            {
                new SelectListItem { Value = "HotelSTD",      Text = "HotelSTD" },
                new SelectListItem { Value = "Posada",        Text = "Posada" },
                new SelectListItem { Value = "All Inclusive", Text = "All Inclusive" }
            };

            
            ViewBag.ListaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(empLo).Select(e => new SelectListItem
            {
                Value = e.Codigo,
                Text = e.NomEstado
            }).ToList();

            return View(new Hospedaje());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AltaHospedaje(Hospedaje unHos, string codigoEstado)
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                
                unHos.UnEst = FabricaLogica.GetLogicaEstado().Buscar(codigoEstado, empLo);

                unHos.Validar();

                
                FabricaLogica.GetLogicaHospedaje().AltaHospedaje(unHos, empLo);

                TempData["Exito"] = "Hospedaje dado de alta correctamente.";
                return RedirectToAction("ListadoHospedajes");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                ViewBag.ListaTipos = new List<SelectListItem>
                {
                    new SelectListItem { Value = "HotelSTD",      Text = "HotelSTD",  Selected = (unHos.Tipo == "HotelSTD") },
                    new SelectListItem { Value = "Posada",        Text = "Posada",           Selected = (unHos.Tipo == "Posada") },
                    new SelectListItem { Value = "All Inclusive", Text = "All Inclusive",    Selected = (unHos.Tipo == "All Inclusive") }
                };

                ViewBag.ListaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(empLo).Select(e => new SelectListItem
                {
                    Value = e.Codigo,
                    Text = e.NomEstado
                }).ToList();


                return View(unHos);
            }
        }

       
        public ActionResult ModificarHospedaje(string id)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                
                Hospedaje hospedaje = FabricaLogica.GetLogicaHospedaje().Buscar(id, empLo);

                if (hospedaje == null)
                {
                    TempData["Error"] = "Hospedaje no encontrado.";
                    return RedirectToAction("ListadoHospedajes");
                }

                ViewBag.ListaTipos = new List<SelectListItem>
                {
                    new SelectListItem { Value = "HotelSTD",     Text = "HotelSTD",       Selected = (hospedaje.Tipo == "HotelSTD") },
                    new SelectListItem { Value = "Posada",        Text = "Posada",           Selected = (hospedaje.Tipo == "Posada") },
                    new SelectListItem { Value = "All Inclusive", Text = "All Inclusive",    Selected = (hospedaje.Tipo == "All Inclusive") }
                };

                ViewBag.ListaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(empLo).Select(e => new SelectListItem
                {
                    Value = e.Codigo,
                    Text = e.NomEstado
                }).ToList();

                return View(hospedaje);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("ListadoHospedajes");
            }
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModificarHospedaje(Hospedaje unHos, string codigoEstado)
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");
            try
            {
                

                
                unHos.UnEst = FabricaLogica.GetLogicaEstado().Buscar(codigoEstado, empLo);

                unHos.Validar();

               
                FabricaLogica.GetLogicaHospedaje().ModificarHospedaje(unHos, empLo);

                TempData["Exito"] = "Hospedaje modificado correctamente.";
                return RedirectToAction("ListadoHospedajes");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;

                ViewBag.ListaTipos = new List<SelectListItem>
                {
                    new SelectListItem { Value = "HotelSTD",     Text = "HotelSTD",       Selected = (unHos.Tipo == "HotelSTD") },
                    new SelectListItem { Value = "Posada",        Text = "Posada",           Selected = (unHos.Tipo == "Posada") },
                    new SelectListItem { Value = "All Inclusive", Text = "All Inclusive",    Selected = (unHos.Tipo == "All Inclusive") }
                };

                ViewBag.ListaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(empLo).Select(e => new SelectListItem
                {
                    Value = e.Codigo,
                    Text = e.NomEstado
                }).ToList();

                return View(unHos);
            }
        }

       
    


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BajaHospedaje(string id)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                
                Hospedaje unHos = new Hospedaje();
                unHos.CodigoInterno = id;
                FabricaLogica.GetLogicaHospedaje().BajaHospedaje(unHos, empLo);

                TempData["Exito"] = "Hospedaje dado de baja correctamente.";
                return RedirectToAction("ListadoHospedajes");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("ListadoHospedajes");
            }
        }


        public ActionResult ListaHospedajes()
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                List<Hospedaje> lista = FabricaLogica.GetLogicaHospedaje().ListaHospedajes(empLo);
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Hospedaje>());
            }
        }

        [HttpPost]
        public ActionResult ListaHospedajes(string nombreBuscar)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                List<Hospedaje> lista = FabricaLogica.GetLogicaHospedaje().ListaHospedajes(empLo);

                if (!string.IsNullOrEmpty(nombreBuscar))
                    lista = lista.Where(h => h.Nombre.Contains(nombreBuscar)).ToList();

                if (lista.Count == 0)
                    ViewBag.Error = "No se encontraron hospedajes.";

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Hospedaje>());
            }
        }

    }
}
