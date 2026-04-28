using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EC;
using Logica;

namespace SitioMVC.Controllers
{
    public class EmpleadosController : Controller
    {

        [HttpGet]
       public ActionResult AltaEmpleado()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AltaEmpleado(Empleado unEmp)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;
                FabricaLogica.GetLogicaEmpleado().AltaEmpleado(unEmp, empLog);
                ViewBag.Mensaje = "Empleado dado de alta correctamente.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public ActionResult ModificarEmpleado(string usu)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;
                Empleado unEmp = FabricaLogica.GetLogicaEmpleado().Buscar(usu, empLog);
                return View(unEmp);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

       
        [HttpPost]
        public ActionResult ModificarEmpleado(Empleado unEmp)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;
                FabricaLogica.GetLogicaEmpleado().ModificarEmpleado(unEmp, empLog);
                ViewBag.Mensaje = "Empleado modificado correctamente.";
                return View(unEmp);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(unEmp);
            }
        }

        [HttpGet]
        public ActionResult BuscarEmpleado()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BuscarEmpleado(string usu)
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;
                Empleado unEmp = FabricaLogica.GetLogicaEmpleado().Buscar(usu, empLog);

                List<Empleado> lista = new List<Empleado>();

                if (unEmp != null)
                    lista.Add(unEmp);
                else
                    ViewBag.Mensaje = "Empleado no encontrado.";

                return View("ListadoEmpleados", lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View();
            }
        }

        public ActionResult ListadoEmpleados()
        {
            try
            {
                EC.Empleado empLog = Session["EmpleadoLo"] as EC.Empleado;
                List<Empleado> lista = FabricaLogica.GetLogicaEmpleado().ListadoEmpleados(empLog);
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
                return View(new List<Empleado>());
            }
        }

        [HttpGet]
        public ActionResult Logueo()
        {
            return View(); 
        }

        [HttpPost]
        
        public ActionResult Logueo(Empleado unEmp)
        {
            try
            {
               
                if (ModelState.IsValid)  
                {

                    Empleado empLog = FabricaLogica.GetLogicaEmpleado().Logueo(unEmp.Usuario, unEmp.Pass);

                    if (empLog == null)
                    {
                        ViewBag.Mensaje = "Usuario o contraseña inválidos.";
                        return View();
                    }

                    Session["EmpleadoLo"] = empLog;

                  
                    return RedirectToAction("AltaPaquete", "Paquetes"); 
                }
                else 
                    return View(); 
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;  
                return View(); 
            }
        }
    }
}
