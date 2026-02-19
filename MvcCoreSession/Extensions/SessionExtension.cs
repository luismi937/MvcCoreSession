using MvcCoreSession.Helpers;

namespace MvcCoreSession.Extensions
{
    public static class SessionExtension
    {
        //metodo para recuperar cualquier objeto de la session
        public static T GetObject<T>(this ISession session, string key)
        {
            //ahora mismo ya tenemos dentro de la variable session el 
            //objeto HttpContext.Session, y con el metodo Get de la session, recuperamos el valor asociado a la clave key, que es un array de bytes
            string json = session.GetString(key);
            //en session si algo no existe devuelve null
            if (json == null)
            {
                return default(T);
            }
            else
            {
                //recuperamos el objeto y lo convertimos con nuestro Helper
                T data = HelpersJsonSession.DeserializeObject<T>(json);
                return data;
            }
        }
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            string data = HelpersJsonSession.SerializeObject(value);
            session.SetString(key, data);
        }
    }
}
