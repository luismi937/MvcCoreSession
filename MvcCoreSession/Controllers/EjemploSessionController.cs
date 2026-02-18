using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SessionSimple(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //guardamos los datos en la session
                    HttpContext.Session.SetString("nombre", "Juan");
                    HttpContext.Session.SetString("Hora", DateTime.Now.ToString());
                    ViewData["Mensaje"] = "Datos almacenados en la session";


                }
                else if (accion.ToLower() == "mostrar")
                {
                    //recuperamos los datos de la session
                    ViewData["NOMBRE"] = HttpContext.Session.GetString("nombre");
                    ViewData["HORA"] = HttpContext.Session.GetString("Hora");


                }
            }
            return View();
        }
        public IActionResult SessionMascotaBytes(string accion)
        {

            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //guardamos los datos en la session
                    Mascota mascota = new Mascota()
                    {
                        Nombre = "Luna",
                        Raza = "Labrador",
                        Edad = 3
                    };

                    byte[] datosMascota = HelperBinarySession.ObjectToByte(mascota);
                    HttpContext.Session.Set("mascota", datosMascota);
                    ViewData["Mensaje"] = "Datos de la mascota almacenados en la session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //recuperamos los datos de la session
                    byte[] datosMascota = HttpContext.Session.Get("mascota");
                    if (datosMascota != null)
                    {
                        Mascota mascota = HelperBinarySession.ByteToObject<Mascota>(datosMascota);
                        ViewData["NOMBRE"] = mascota.Nombre;
                        ViewData["RAZA"] = mascota.Raza;
                        ViewData["EDAD"] = mascota.Edad;
                    }
                }
            }
            return View();
        }
        public IActionResult SessionMascotaCollectionBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //guardamos los datos en la session
                    List<Mascota> mascotas = new List<Mascota>()
                    {
                        new Mascota(){ Nombre = "Luna", Raza = "Labrador", Edad = 3 },
                        new Mascota(){ Nombre = "Max", Raza = "Bulldog", Edad = 5 },
                        new Mascota(){ Nombre = "Bella", Raza = "Poodle", Edad = 2 },
                        new Mascota(){ Nombre = "Charlie", Raza = "Beagle", Edad = 4 }
                    };
                    byte[] datosMascotas = HelperBinarySession.ObjectToByte(mascotas);
                    HttpContext.Session.Set("mascotas", datosMascotas);
                    ViewData["Mensaje"] = "Datos de las mascotas almacenados en la session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //recuperamos los datos de la session
                    byte[] datosMascotas = HttpContext.Session.Get("mascotas");
                    if (datosMascotas != null)
                    {
                        List<Mascota> mascotas = (List<Mascota>)HelperBinarySession.ByteToObject(datosMascotas);
                        return View(mascotas);
                    }
                }
            }
            return View();
        }
    }
}
