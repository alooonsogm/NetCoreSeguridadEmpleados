using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace NetCoreSeguridadEmpleados.Filters
{
    public class AuthorizeEmpleadosAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //Por ahora, solamente nos interesa validar si existe o no el empleado.
            var user = context.HttpContext.User;

            //Necesitamos el action y controller de donde el usuario ha pulsado.
            //Para ello tenemos RouteValues que contiene la informacion.
            string action = context.RouteData.Values["action"].ToString();
            string controller = context.RouteData.Values["controller"].ToString();
            var id = context.RouteData.Values["id"];

            ITempDataProvider provider = context.HttpContext.RequestServices.GetService<ITempDataProvider>();
            //Esta clase contiene el TempData de nuestra app.
            var tempData = provider.LoadTempData(context.HttpContext);
            tempData["action"] = action;
            tempData["controller"] = controller;
            //Debemos preguntar por el id.
            if (id != null)
            {
                tempData["id"] = id.ToString();
            }
            else
            {
                //Eliminamos la clave para que no se quede entre peticiones.
                tempData.Remove("id");
            }
                //Reasignamos el tempData para nuestra app.
                provider.SaveTempData(context.HttpContext, tempData);

            if (user.Identity.IsAuthenticated == false)
            {
                context.Result = this.GetRoute("Managed", "LogIn");
            }
        }

        //En algun momento tendremos mas redirecciones que solo a login, por lo que nos creamos un metodo para redireccionar.
        private RedirectToRouteResult GetRoute(string controller, string action)
        {
            RouteValueDictionary ruta = new RouteValueDictionary(new
            {
                controller = controller,
                action = action
            });
            RedirectToRouteResult result = new RedirectToRouteResult(ruta);
            return result;
        }
    }
}
