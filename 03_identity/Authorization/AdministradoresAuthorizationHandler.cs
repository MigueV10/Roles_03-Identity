using _03_identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_identity.Authorization
{
    public class AdministradoresAuthorizationHandler :
        AuthorizationHandler<OperationAuthorizationRequirement, Alumnos>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement,
            Alumnos resource)
        {
            if (context == null || context.User == null || requirement == null)
            { return Task.CompletedTask; }

            //El administrador puede hacer cualquier operacion
            // Pero deberian reestringirlo ciertas operaciones

            if (requirement.Name != Constantes.CreateOperationName &&
                requirement.Name != Constantes.ReadOperationName &&
                requirement.Name != Constantes.UpdateOperationName &&
                requirement.Name != Constantes.DeleteOperationName &&
                requirement.Name != Constantes.UndeleteOperationName &&
                requirement.Name != Constantes.InscribirOperationName &&
                requirement.Name != Constantes.BajaTemporalOperationName &&
                requirement.Name != Constantes.BajaDefinitivaOperationName &&
                requirement.Name != Constantes.EgresarOperationName &&
                requirement.Name != Constantes.Titular)
            {
                return Task.CompletedTask;
            }

            if (context.User.IsInRole(Roles.AdministradoresRole))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
