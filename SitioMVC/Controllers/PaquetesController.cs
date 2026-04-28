using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;
namespace SitioMVC.Controllers
{
    public class PaquetesController : Controller
    {
        
            public ActionResult ListadoPaquete()
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                List<Paquete> lista = (from unPa in FabricaLogica.GetLogicaPaquete().ListarPaquetes(empLog)
                                       where unPa is Paquete
                                       select (Paquete)unPa).ToList();
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Paquete>());
            }
        }

        [HttpPost]
        public ActionResult ListadoPaquete(string estadoBuscar)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;

                List<Paquete> lista = (from unPa in FabricaLogica.GetLogicaPaquete().ListarPaquetes(empLog)
                                       where string.IsNullOrEmpty(estadoBuscar) || unPa.UnEst.NomEstado.Contains(estadoBuscar)
                                       select unPa).ToList();

                if (lista.Count == 0)
                    ViewBag.Mensaje = "No se encontraron paquetes.";

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Paquete>());
            }
        }
 
        public ActionResult PaquetesXHospedaje(string id)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                Hospedaje unHos = new Hospedaje();
                unHos.CodigoInterno = id;

                List<Paquete> lista = FabricaLogica.GetLogicaPaquete().ListarPaXHospe(unHos, empLo);

                ViewBag.CodigoHospedaje = id;
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<Paquete>());
            }
        }

        public ActionResult DetallePaquete(int id)
        {
            try
            {
                Empleado empLo = (Empleado)Session["EmpleadoLo"];
                if (empLo == null)
                    return RedirectToAction("Empleados", "Logueo");

                Paquete unPaq = FabricaLogica.GetLogicaPaquete().BuscarPaquete(id, empLo);

                if (unPaq == null)
                {
                    ViewBag.Mensaje = "Paquete no encontrado.";
                    return RedirectToAction("ListadoPaquete");
                }

                return View(unPaq);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return RedirectToAction("ListadoPaquete");
            }
        }

        [HttpGet]
        public ActionResult AltaPaquete()
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            ViewBag.ListaEstados = new SelectList(
                FabricaLogica.GetLogicaEstado().ListadoEstados(empLo)
                .GroupBy(e => e.Codigo).Select(g => g.First()).ToList(),
                "Codigo", "NomEstado");

            return View();
        }

        [HttpPost]
        public ActionResult AltaPaquete(string titulo, string descripcion, string codigoEstado)
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Estado unEst = FabricaLogica.GetLogicaEstado().Buscar(codigoEstado, empLo);

                Paquete unPaq = new Paquete();
                unPaq.Titulo = titulo;
                unPaq.Descripcion = descripcion;
                unPaq.UnEst = unEst;
                unPaq.UnEmp = empLo;
                unPaq.ListaAlojamientos = new List<Alojamiento>();

                Session["Paquete"] = unPaq;

                return RedirectToAction("SeleccionarVuelos", "Paquetes");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.ListaEstados = new SelectList(
                    FabricaLogica.GetLogicaEstado().ListadoEstados(empLo)
                    .GroupBy(e => e.Codigo).Select(g => g.First()).ToList(),
                    "Codigo", "NomEstado");
                return View();
            }
        }

        [HttpGet]
        public ActionResult SeleccionarVuelos()
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Paquete unPaq = Session["Paquete"] as Paquete;
                string codigoEstado = unPaq.UnEst.Codigo;


                List<Vuelo> vuelosIda = (from v in FabricaLogica.GetLogicaVuelo().ListadoVuelos(empLo)
                                         where v.UnEstLlegada.Codigo == codigoEstado
                                         select v).ToList();

                List<Vuelo> vuelosVuelta = (from v in FabricaLogica.GetLogicaVuelo().ListadoVuelos(empLo)
                                            where v.UnEstPartida.Codigo == codigoEstado
                                            select v).ToList();

                ViewBag.VuelosIda = new SelectList(vuelosIda, "Codigo", "FyHPar");
                ViewBag.VuelosVuelta = new SelectList(vuelosVuelta, "Codigo", "FyHPar");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.VuelosIda = new SelectList(new List<Vuelo>());
                ViewBag.VuelosVuelta = new SelectList(new List<Vuelo>());
                return View();
            }
        }

        [HttpPost]
        public ActionResult SeleccionarVuelos(string codigoVueloIda, string codigoVueloVuelta)
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Paquete unPaq = Session["Paquete"] as Paquete;

                unPaq.UnVueloIda = FabricaLogica.GetLogicaVuelo().Buscar(codigoVueloIda, empLo);
                unPaq.UnVueloVuelta = FabricaLogica.GetLogicaVuelo().Buscar(codigoVueloVuelta, empLo);

                Session["Paquete"] = unPaq;

                return RedirectToAction("AgregarHospedaje", "Paquetes");
            }
            catch (Exception ex)
            {
                Paquete unPaq = Session["Paquete"] as Paquete;
                string codigoEstado = unPaq.UnEst.Codigo;

                List<Vuelo> vuelosIda = (from v in FabricaLogica.GetLogicaVuelo().ListadoVuelos(empLo)
                                         where v.UnEstLlegada.Codigo == codigoEstado
                                         select v).ToList();

                List<Vuelo> vuelosVuelta = (from v in FabricaLogica.GetLogicaVuelo().ListadoVuelos(empLo)
                                            where v.UnEstPartida.Codigo == codigoEstado
                                            select v).ToList();

                ViewBag.VuelosIda = new SelectList(vuelosIda, "Codigo", "FyHPar");
                ViewBag.VuelosVuelta = new SelectList(vuelosVuelta, "Codigo", "FyHPar");
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public ActionResult AgregarHospedaje()
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Paquete unPaq = Session["Paquete"] as Paquete;

                List<Hospedaje> hospedajes = (from h in FabricaLogica.GetLogicaHospedaje().ListaHospedajes(empLo)
                                              where h.UnEst.Codigo == unPaq.UnEst.Codigo
                                              select h).ToList();

                ViewBag.ListaHospedajes = new SelectList(hospedajes, "CodigoInterno", "Nombre");
                ViewBag.ListaAlojamientos = unPaq.ListaAlojamientos;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ListaHospedajes = new SelectList(new List<Hospedaje>());
                ViewBag.ListaAlojamientos = new List<Alojamiento>();
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpPost]
        public ActionResult AgregarHospedaje(string codigoHospedaje, int nroNoches)
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Paquete unPaq = Session["Paquete"] as Paquete;

                Hospedaje unHos = FabricaLogica.GetLogicaHospedaje().Buscar(codigoHospedaje, empLo);
                Alojamiento unAloj = new Alojamiento(nroNoches, unHos);
                unAloj.Validar();

                unPaq.ListaAlojamientos.Add(unAloj);
                Session["Paquete"] = unPaq;

                return RedirectToAction("AgregarHospedaje", "Paquetes");
            }
            catch (Exception ex)
            {
                Paquete unPaq = Session["Paquete"] as Paquete;

                List<Hospedaje> hospedajes = (from h in FabricaLogica.GetLogicaHospedaje().ListaHospedajes(empLo)
                                              where h.UnEst.Codigo == unPaq.UnEst.Codigo
                                              select h).ToList();

                ViewBag.ListaHospedajes = new SelectList(hospedajes, "CodigoInterno", "Nombre");
                ViewBag.ListaAlojamientos = unPaq.ListaAlojamientos;
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public ActionResult GuardarPaquete()
        {
            Empleado empLo = (Empleado)Session["EmpleadoLo"];
            if (empLo == null)
                return RedirectToAction("Empleados", "Logueo");

            try
            {
                Paquete unPaq = Session["Paquete"] as Paquete;

                unPaq.CantDias = (int)(unPaq.UnVueloVuelta.FyhPar - unPaq.UnVueloIda.FyhLleg).TotalDays;

                decimal precioBase = (decimal)unPaq.UnVueloIda.PrecioIndi + (decimal)unPaq.UnVueloVuelta.PrecioIndi;
                precioBase += unPaq.ListaAlojamientos.Sum(a => a.NroNoches * (decimal)a.UnHospe.Precio);

                unPaq.Precio1 = (int)(precioBase * 1.35m);
                unPaq.Precio2 = (int)(precioBase * 2 * 1.10m);
                unPaq.Precio3 = (int)(precioBase * 3 * 1.10m);

                unPaq.Validar();

                FabricaLogica.GetLogicaPaquete().AltaPaquete(unPaq, empLo);

                Session["Paquete"] = null;
                return RedirectToAction("AltaExito", "Paquetes");
            }
            catch (Exception ex)
            {
                Session["ErrorPaquete"] = ex.Message;
                return RedirectToAction("AltaError", "Paquetes");
            }
        }

        public ActionResult AltaExito()
        {
            return View();
        }

        public ActionResult AltaError()
        {
            ViewBag.Mensaje = Session["ErrorPaquete"] as string;
            return View();
        }

    }
}
