using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using NetCoreSeguridadEmpleados.Repository;
using System.Security.Claims;

namespace NetCoreSeguridadEmpleados.Policies
{
    public class SinSubordinadosRequirement : AuthorizationHandler<SinSubordinadosRequirement>, IAuthorizationRequirement
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SinSubordinadosRequirement requirement)
        {
            HttpContext httpContext = null;
            if (context.Resource is HttpContext hc)
            {
                httpContext = hc;
            }
            else if (context.Resource is AuthorizationFilterContext mvcContext)
            {
                httpContext = mvcContext.HttpContext;
            }

            if (httpContext == null)
            {
                context.Fail();
                return Task.CompletedTask;
            }

            var repo = httpContext.RequestServices.GetRequiredService<RepositoryHospital>();
            var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (idClaim == null)
            {
                context.Fail();
                return Task.CompletedTask;
            }

            int idEmp = int.Parse(idClaim);
            bool tieneSubordinados = repo.FindEmpleadoSubordinados(idEmp);

            if (tieneSubordinados == true)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}