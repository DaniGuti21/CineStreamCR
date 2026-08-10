using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CineStreamCR.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SesionRequeridaAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            int? usuarioId = context.HttpContext.Session.GetInt32(SesionClaves.UsuarioId);

            if (usuarioId is null)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
        }
    }
}
