using _03_identity.Authorization;
using _03_identity.Data;
using _03_identity.Models;
using _03_identity.Tools;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

//Esta clase debe tener ciertas modificaciones para adaptarse a l nombre de su proyecto
public class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            // Para fines de este ejemplo, todos los usuarios tendran el mismo password.
            // el Password se establecio con el comando :
            // dotnet user-secrets set ClaveAdmin <pw>
            // dotnet user-secrets set ClaveCoord1 <pw>
            // dotnet user-secrets set ClaveSecre1 <pw>
            // dotnet user-secrets set ClaveSecre2 <pw>
            // dotnet user-secrets set ClaveUser <pw>
            var claveAdmin = serviceProvider.GetRequiredService<IConfiguration>()["ClaveAdmin"] ?? throw new Exception("ClaveAdmin no se encuentra en User Secrets");
            var claveCoord1 = serviceProvider.GetRequiredService<IConfiguration>()["ClaveCoord1"] ?? throw new Exception("ClaveCoord1 no se encuentra en User Secrets");
            var claveSecre1 = serviceProvider.GetRequiredService<IConfiguration>()["ClaveSecre1"] ?? throw new Exception("ClaveSecre1 no se encuentra en User Secrets");
            var claveSecre2 = serviceProvider.GetRequiredService<IConfiguration>()["ClaveSecre2"] ?? throw new Exception("ClaveSecre2 no se encuentra en User Secrets");
            var claveUser = serviceProvider.GetRequiredService<IConfiguration>()["ClaveUser"] ?? throw new Exception("ClaveUser no se encuentra en User Secrets");
            // Admin users pueden hacer lo que quieran
            var adminID = await EnsureUser(serviceProvider, claveAdmin, "admin@net.com");
            await EnsureRole(serviceProvider, adminID, Roles.AdministradoresRole);
            // Coordinadores pueden Inscirbir y NoInscribir alumnos ya registrador por secretarias
            var coordinadorID = await EnsureUser(serviceProvider, claveCoord1, "coordinador1@net.com");
            await EnsureRole(serviceProvider, coordinadorID, Roles.CoordinadoresRole);
            // Secretarias pueden Crear y Editar solo los datos que les pertenecen
            var secretaria1ID = await EnsureUser(serviceProvider, claveSecre1, "secretaria1@net.com");
            await EnsureRole(serviceProvider, secretaria1ID, Roles.SecretariasRole);
            var secretaria2ID = await EnsureUser(serviceProvider, claveSecre2, "secretaria2@net.com");
            await EnsureRole(serviceProvider, secretaria2ID, Roles.SecretariasRole);
            // Usuarios convencionales no se les asigna ni un Rol
            var userID = await EnsureUser(serviceProvider, claveUser, "user@net.com");
            SeedDBCarreras(context);
            SeedDbAlumnosSecretaria(context, secretaria1ID, secretaria2ID);
        }
    }
    private static async Task<string> EnsureUser(IServiceProvider serviceProvider, string testUserPw, string UserName)
    {
        var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
        var user = await userManager.FindByNameAsync(UserName);
        if (user == null)
        {
            user = new IdentityUser { UserName = UserName, EmailConfirmed = true };
            await userManager.CreateAsync(user, testUserPw);
        }
        if (user == null)
        {
            throw new Exception("No es una contrasea fuerte!");
        }
        return user.Id;
    }
    private static async Task<IdentityResult> EnsureRole(IServiceProvider serviceProvider, string uid, string role)
    {
        var roleManager = serviceProvider.GetService<RoleManager<IdentityRole>>();
        if (roleManager == null)
        {
            throw new Exception("roleManager null");
        }
        IdentityResult IR;
        if (!await roleManager.RoleExistsAsync(role))
        {
            IR = await roleManager.CreateAsync(new IdentityRole(role));
        }
        var userManager = serviceProvider.GetService<UserManager<IdentityUser>>();
        var user = await userManager.FindByIdAsync(uid);
        if (user == null)
        {
            throw new Exception("The testUserPw password was probably not strong enough!");
        }
        IR = await userManager.AddToRoleAsync(user, role);
        return IR;
    }
    public static void SeedDBCarreras(ApplicationDbContext context)
    {
        if (!context.Carreras.Any())
        {
            context.Carreras.AddRange(
            new Carreras { Nombre = "Ingeniería en Sistemas Computacionales", Borrado = false },
            new Carreras { Nombre = "Ingeniería Industrial", Borrado = false },
            new Carreras { Nombre = "Ingeniería Civil", Borrado = false },
            new Carreras { Nombre = "Licenciatura en Turismo", Borrado = false },
            new Carreras { Nombre = "Ingeniería Quimica", Borrado = false },
            new Carreras { Nombre = "Ingeniería BioQuimica", Borrado = false },
            new Carreras { Nombre = "Ingeniería en Gestion Empresarial", Borrado = false },
            new Carreras { Nombre = "Ingeniería en Ciencia de Datos", Borrado = false }
            );
            context.SaveChanges();
        }
    }
    public static void SeedDbAlumnosSecretaria(ApplicationDbContext context, string secretaria1ID, string secretaria2ID)
    {
        if (!context.Alumnos.Any())
        {
            var a1 = new Alumnos
            {
                NC = "21091112",
                Nombre = "Miguel Eduardo",
                Ap1 = "Urena",
                Ap2 = "Nieto",
                FechaNacimiento = new DateTime(2004,9,11),
                Genero = Alumnos.Generos.Masculino,
                EstadosR = "MS",
                Correo = "vesper1098@gmail.com",
                Telefono = "777-458-4665",
                Promedio = 83.0f,   
                Deuda = 900.0f,
                Borrado = false,
                CarrerasID = 1,
                OwnerID = secretaria1ID,
                Estado = Alumnos.Estados.Aspirante
            };
            ReglasRFC.CompletarIdentificadores(a1);
            /* siguiendo este ejemplo agreguen sus datos */
            var a2 = new Alumnos
            {
                NC = "00090666",
                Nombre = "José Pedro",
                Ap1 = "Aragón",
                Ap2 = "Hernández",
                FechaNacimiento = new DateTime(1970, 10, 21),
                Genero = Alumnos.Generos.Masculino,
                EstadosR = "MS",
                Correo = "pedro@mail.com",
                Telefono = "777-777-0666",
                Promedio = 98.0f,
                Deuda = 9.0f,
                Borrado = false,
                CarrerasID = 1,
                OwnerID = secretaria1ID,
                Estado = Alumnos.Estados.Titulado
            };
            ReglasRFC.CompletarIdentificadores(a2);
            /* fin de sus datos */
            var a3 = new Alumnos
            {
                NC = "00090002",
                Nombre = "Miguel",
                Ap1 = "Delgado",
                Ap2 = "Ramirez",
                FechaNacimiento = new DateTime(2008, 6, 1, 7, 47, 0),
                Promedio = 71.0f,
                Deuda = 901.0f,
                Genero = Alumnos.Generos.Masculino,
                EstadosR = "MS",
                Correo = "miguel@mail.com",
                Telefono = "777-777-0002",
                Borrado = false,
                CarrerasID = 3,
                OwnerID = secretaria1ID,
                Estado = Alumnos.Estados.Egresado
            };
            ReglasRFC.CompletarIdentificadores(a3);
            var a4 = new Alumnos
            {
                NC = "00090003",
                Nombre = "Rene",
                Ap1 = "Rosales",
                Ap2 = "Ocampo",
                FechaNacimiento = new DateTime(2009, 6, 1, 7, 47, 0),
                Promedio = 72.0f,
                Deuda = 902.0f,
                Genero = Alumnos.Generos.Masculino,
                EstadosR = "MS",
                Correo = "rene@mail.com",
                Telefono = "777-777-0003",
                Borrado = false,
                CarrerasID = 2,
                OwnerID = secretaria1ID,
                Estado = Alumnos.Estados.Inscrito
            };
            ReglasRFC.CompletarIdentificadores(a4);
            var a5 = new Alumnos
            {
                NC = "00090004",
                Nombre = "Maria Ximena",
                Ap1 = "Torres",
                Ap2 = "Salgado",
                FechaNacimiento = new DateTime(2011, 6, 2, 7, 47, 0),
                Promedio = 75.0f,
                Deuda = 9.0f,
                Genero = Alumnos.Generos.Femenino,
                EstadosR = "TL",
                Correo = "maria@mail.com",
                Telefono = "777-777-0004",
                Borrado = false,
                CarrerasID = 5,
                OwnerID = secretaria2ID,
                Estado = Alumnos.Estados.Baja_Temporal
            };
            ReglasRFC.CompletarIdentificadores(a5);
            var a6 = new Alumnos
            {
                NC = "00090005",
                Nombre = "Jesus",
                Ap1 = "Peñaranda",
                Ap2 = "Jaimés",
                FechaNacimiento = new DateTime(2010, 6, 1, 7, 47, 0),
                Promedio = 50.0f,
                Deuda = 999.0f,
                Genero = Alumnos.Generos.Indefinido,
                EstadosR = "PL",
                Correo = "pen@mail.com",
                Telefono = "777-777-0005",
                Borrado = false,
                CarrerasID = 5,
                OwnerID = secretaria2ID,
                Estado = Alumnos.Estados.Inscrito
            };
            ReglasRFC.CompletarIdentificadores(a6);
            context.Alumnos.AddRange(
            a1, a2, a3, a4, a5, a6
            );
            context.SaveChanges();
        }
    }
}
