using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace _03_identity.Authorization
{
    public class Operaciones
    {
        public static OperationAuthorizationRequirement Create =
          new OperationAuthorizationRequirement { Name = Constantes.CreateOperationName };
        public static OperationAuthorizationRequirement Read =
          new OperationAuthorizationRequirement { Name = Constantes.ReadOperationName };
        public static OperationAuthorizationRequirement Update = 
            new OperationAuthorizationRequirement { Name = Constantes.UpdateOperationName };
        public static OperationAuthorizationRequirement Delete =
            new OperationAuthorizationRequirement { Name = Constantes.DeleteOperationName };

        public static OperationAuthorizationRequirement Undelete =
            new OperationAuthorizationRequirement { Name = Constantes.UndeleteOperationName };

        public static OperationAuthorizationRequirement Inscribir =
            new OperationAuthorizationRequirement { Name = Constantes.InscribirOperationName };
        public static OperationAuthorizationRequirement BajaTemporal =
            new OperationAuthorizationRequirement { Name = Constantes.BajaTemporalOperationName };
        public static OperationAuthorizationRequirement BajaDefinitiva =
            new OperationAuthorizationRequirement { Name = Constantes.BajaDefinitivaOperationName };
        public static OperationAuthorizationRequirement Egresar =
            new OperationAuthorizationRequirement { Name = Constantes.EgresarOperationName };
        public static OperationAuthorizationRequirement Titular =
            new OperationAuthorizationRequirement { Name = Constantes.Titular };
    }
}
