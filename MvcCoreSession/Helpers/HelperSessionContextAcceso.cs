using MvcCoreSession.Extensions;
using MvcCoreSession.Models;

namespace MvcCoreSession.Helpers
{
    public class HelperSessionContextAcceso
    {
        private IHttpContextAccessor httpContextAccessor;
        public HelperSessionContextAcceso(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }
        public List<Mascota> GetMascotas()
        {
            List<Mascota> mascotas = this.httpContextAccessor.HttpContext.
                Session.GetObject<List<Mascota>>("MASCOTAS");
            return mascotas;
        }
    }
}
