using _03_identity.Authorization;
using _03_identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(
    options => {
        options.SignIn.RequireConfirmedAccount = true;
        //Opcionales
        /*options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredUniqueChars = 2;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 16;

        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(120);
        options.Lockout.MaxFailedAccessAttempts = 3;
        options.Lockout.AllowedForNewUsers = true;

        options.User.AllowedUserNameCharacters = "abcdefgABCDEFG123#$/()=?¿!";
        options.User.RequireUniqueEmail = true;*/

    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddRazorPages(
    options => {
        options.Conventions.AuthorizeFolder("/").AllowAnonymousToPage("/Index");
        options.Conventions.AuthorizeFolder("/Carreras", "adminPolicy");
    }
    );

AuthorizationPolicy adminPolicy = new AuthorizationPolicyBuilder()
    .RequireRole(Roles.AdministradoresRole)
    .Build();

AuthorizationPolicy denyPolicy = new AuthorizationPolicyBuilder()
    .RequireAssertion(
        context => (context.User.Identity?.IsAuthenticated == true || (context.Resource is HttpContext httpContext
            && httpContext.Request.Method == "GET"
            && (httpContext.Request.Path.StartsWithSegments("/lib")
                || httpContext.Request.Path.StartsWithSegments("/css")
                || httpContext.Request.Path.StartsWithSegments("/fa")
                || httpContext.Request.Path.StartsWithSegments("/_03_identity.styles.css"))))
    )
    .Build();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("adminPolicy", adminPolicy)
    .SetFallbackPolicy(denyPolicy);

builder.Services.AddSingleton<IAuthorizationHandler, SecretariaAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, CoordinadoresAuthorizationHandler>();

var app = builder.Build();

//la primera vez que se ejecute la aplicación, se ejecutará el método SeedData.Initialize
//para crear los roles y el usuario administrador en la base de datos.
//Tambien se agregaran los primeros usuarios
//NOTA: las primeras contraseñas deben estar en un SecureVault
// si nno tienes uno deben al almacenar en un user secrets

//Tambien las carreras 
//Tambien 

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    //por seguridad si hay una migracion pendiente, no se ejecuta el seed
    //asi que :
    context.Database.Migrate();

    try
    {
        await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error ocurred seeding the DB.");

    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
