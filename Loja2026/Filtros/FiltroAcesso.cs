using System.Web.Mvc;
using System.Web.Routing;

namespace Loja2026.Filtros
{
    public class FiltroAcesso : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["UsuarioLogado"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Admin", action = "Login" })
                );
            }
            base.OnActionExecuting(filterContext);
        }
    }
}