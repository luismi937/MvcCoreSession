using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Extensions;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {
        HelperSessionContextAcceso helper;
        public EjemploSessionController(HelperSessionContextAcceso helper)
        {
            this.helper = helper;
        }
        public IActionResult Index()
        {
            List<Mascota> mascotas = this.helper.GetMascotas();
            return View(mascotas);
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
        public IActionResult SessionMascotaCollection(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    List<Mascota> mascotasList = new List<Mascota>
               {
                   new Mascota{Nombre = "Nala", Raza="Leona", Edad=21},
                   new Mascota{Nombre = "Sebastian", Raza="Cangrejo", Edad=20},
                   new Mascota{Nombre = "Rafiki", Raza="Brujo", Edad=23},
                   new Mascota{Nombre = "Olaf", Raza="Freljord", Edad=30},
               };

                    byte[] data = HelperBinarySession.ObjectToByte(mascotasList);
                    HttpContext.Session.Set("MASCOTAS", data);
                    ViewData["MENSAJE"] = "Coleccion almacenada correctamente";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    byte[] data = HttpContext.Session.Get("MASCOTAS");
                    List<Mascota> mascotasList = (List<Mascota>)HelperBinarySession.ByteToObject(data);
                    return View(mascotasList);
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
        public IActionResult SessionMascotaJson(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION 
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Eva";
                    mascota.Raza = "Exploradora";
                    mascota.Edad = 18;
                    //QUEREMOS GUARDAR EL OBJETO MASCOTA COMO STRING 
                    //EN SESSION 
                    string mascotaJson = HelpersJsonSession.SerializeObject<Mascota>(mascota);
                    HttpContext.Session.SetString("MASCOTAJSON", mascotaJson);
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    string jsonMascota =
                    HttpContext.Session.GetString("MASCOTAJSON");
                    Mascota mascota = HelpersJsonSession.DeserializeObject<Mascota>(jsonMascota);
                    //PARA REPRESENTARLO DE FORMA VISUAL, LO ENVIAMOS 
                    //A VIEWDATA 
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }
        public IActionResult SessionMascotasGeneric(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    List<Mascota> mascotasList = new List<Mascota>
                {
                    new Mascota{Nombre = "Clank", Raza="Robot", Edad=15},
                    new Mascota{Nombre = "Dobby", Raza="Elfo", Edad=20},
                    new Mascota{Nombre = "Smolder", Raza="Dragon", Edad=50},
                    new Mascota{Nombre = "Donald", Raza="Pato", Edad=30},
                };
                    HttpContext.Session.SetObject("MASCOTASGENERIC", mascotasList);

                    ViewData["MENSAJE"] = "Coleccion almacenada correctamente";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    List<Mascota> mascotasList = HttpContext.Session.GetObject<List<Mascota>>("MASCOTASGENERIC");
                    return View(mascotasList);
                }
            }
            return View();
        }
    }
}
