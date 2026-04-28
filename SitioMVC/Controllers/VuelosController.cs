using System;
using System.Collections.Generic;
using System.Web.Mvc;
using EC;
using Logica;
using System.Linq;

namespace SitioMVC.Controllers
{
    public class VuelosController : Controller
    {

      
        public ActionResult ListadoVuelos()
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                List<Vuelo> lista = FabricaLogica.GetLogicaVuelo().ListadoVuelos(emp);

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Vuelo>());
            }
        }

        [HttpPost]
        public ActionResult ListadoVuelos(string codigoBuscar)
        {
            try
            {
                Empleado emp = (Empleado)Session["Logueo"];

                List<Vuelo> lista = FabricaLogica.GetLogicaVuelo().ListadoVuelos(emp);

                
                if (!String.IsNullOrEmpty(codigoBuscar))
                {
                    lista = (from v in lista
                             where v.Codigo.Contains(codigoBuscar)
                             select v).ToList();
                }

                if (lista.Count == 0)
                    ViewBag.Mensaje = "No se encontraron vuelos.";

                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Vuelo>());
            }
        }


        public ActionResult BuscarVuelo(string codigo)
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                Vuelo unV = FabricaLogica.GetLogicaVuelo().Buscar(codigo, emp);

                if (unV == null)
                    ViewBag.Mensaje = "No existe el vuelo";

                return View(unV);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        
        [HttpGet]
        public ActionResult AltaVuelo()
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                
                List<Estado> listaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(emp);
                var listaSinDuplicados = listaEstados
                                         .GroupBy(e => e.Codigo)
                                         .Select(g => g.First())
                                         .ToList();

                
                ViewBag.Estados = new SelectList(listaSinDuplicados, "Codigo", "NomEstado");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.Estados = new SelectList(new List<Estado>()); 
                return View();
            }
        }

     
        [HttpPost]
        public ActionResult AltaVuelo(Vuelo unV, string codPartida, string codLlegada)
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];


                unV.UnEstPartida = FabricaLogica.GetLogicaEstado().Buscar(codPartida, emp);
                unV.UnEstLlegada = FabricaLogica.GetLogicaEstado().Buscar(codLlegada, emp);


                unV.Validar();

                
                FabricaLogica.GetLogicaVuelo().AltaVuelo(unV, emp);

                ViewBag.Mensaje = "Vuelo agregado correctamente";

                
                var listaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(emp)
                                                .GroupBy(e => e.Codigo)
                                                .Select(g => g.First())
                                                .ToList();
                ViewBag.Estados = new SelectList(listaEstados, "Codigo", "NomEstado");

                return View();
            }
            catch (Exception ex)
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                
                var listaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(emp)
                                                .GroupBy(e => e.Codigo)
                                                .Select(g => g.First())
                                                .ToList();
                ViewBag.Estados = new SelectList(listaEstados, "Codigo", "NomEstado");

                ViewBag.Mensaje = ex.Message;

                return View(unV);
            }
        }

      
        public ActionResult BajaVuelo(string codigo)
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                Vuelo unV = new Vuelo();
                unV.Codigo = codigo;

                FabricaLogica.GetLogicaVuelo().BajaVuelo(unV, emp);

                return RedirectToAction("ListadoVuelos");
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }


        [HttpGet]
        public ActionResult ModificarVuelo(string codigo)
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                Vuelo unV = FabricaLogica.GetLogicaVuelo().Buscar(codigo, emp);

                if (unV == null)
                    throw new Exception("No se encontró el vuelo.");

               
                List<Estado> listaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(emp);

              
                var listaSinDuplicados = (from e in listaEstados
                                          group e by e.Codigo into g
                                          select g.First()).ToList();

                ViewBag.Estados = new SelectList(listaSinDuplicados, "Codigo", "NomEstado");

                return View(unV);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                ViewBag.Estados = new SelectList(new List<Estado>());
                return View();
            }
        }


        [HttpPost]
        public ActionResult ModificarVuelo(Vuelo unV, string codPartida, string codLlegada)
        {
            try
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                
                unV.UnEstPartida = FabricaLogica.GetLogicaEstado().Buscar(codPartida, emp);
                unV.UnEstLlegada = FabricaLogica.GetLogicaEstado().Buscar(codLlegada, emp);

                unV.Validar();

                FabricaLogica.GetLogicaVuelo().ModificarVuelo(unV, emp);

                return RedirectToAction("ListadoVuelos");
            }
            catch (Exception ex)
            {
                Empleado emp = (Empleado)Session["EmpleadoLo"];

                List<Estado> listaEstados = FabricaLogica.GetLogicaEstado().ListadoEstados(emp);

               
                var listaSinDuplicados = (from e in listaEstados
                                          group e by e.Codigo into g
                                          select g.First()).ToList();

                ViewBag.Estados = new SelectList(listaSinDuplicados, "Codigo", "NomEstado");

                ViewBag.Mensaje = ex.Message;

                return View(unV);
            }
        }

    }
}