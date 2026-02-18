using System.Text.Json;

namespace MvcCoreSession.Helpers
{
    public class HelperBinarySession
    {
        //vamos a crear los metodos de tipo static 
        //porque para convertir no voy a usar nada de esta clase
        //solo la funcionalidad
        public static byte[] ObjectToByte(object obj)
        {
            string json = JsonSerializer.Serialize(obj);
            return System.Text.Encoding.UTF8.GetBytes(json);
        }
        
        //convertimos de byte a objeto (versión genérica)
        public static T ByteToObject<T>(byte[] bytes)
        {
            string json = System.Text.Encoding.UTF8.GetString(bytes);
            return JsonSerializer.Deserialize<T>(json);
        }
        
        //convertimos de byte a objeto (versión no genérica para compatibilidad)
        public static object ByteToObject(byte[] bytes)
        {
            string json = System.Text.Encoding.UTF8.GetString(bytes);
            var jsonDocument = JsonDocument.Parse(json);
            return jsonDocument.RootElement;
        }
    }
}
