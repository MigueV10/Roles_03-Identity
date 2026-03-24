using System.Security.Claims;
using _03_identity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_identity.Authorization
{
    public class SecretariaAuthorizationHandler:
        AuthorizationHandler<OperationAuthorizationRequirement, Alumnos>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement,
            Alumnos resource)
        {
            if (context == null || context.User == null || requirement == null || resource == null)
            {
                return Task.CompletedTask;
            }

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

            if (context.User.IsInRole(Roles.SecretariasRole))
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId) && resource.OwnerID == userId)
                {
                    context.Succeed(requirement);
                }
            }

            return Task.CompletedTask;
        }
    }
}
