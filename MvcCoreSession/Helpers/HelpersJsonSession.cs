using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MvcCoreSession.Models;
using Newtonsoft.Json;

namespace MvcCoreSession.Helpers
{
    public class HelpersJsonSession
    {
        //vamos a almacenar los datos e session
        //mediante el metogo get y set string
        public static string SerializeObject<T>(T data)
        {
            //convertimos el objeto a string mediante newton
            string json = JsonConvert.SerializeObject(data);
            return json;
        }
        //recibimos un string y devilver cualquier objeto
        public static T DeserializeObject<T>(string data)
        {
            //convertimos el string a objeto mediante newton
            T objeto = JsonConvert.DeserializeObject<T>(data);
            return objeto;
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
    }
