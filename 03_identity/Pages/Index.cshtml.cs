using _03_identity.Data;
using _03_identity.Models;
using _03_identity.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace _03_identity.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger; //para logear 
        private readonly ApplicationDbContext _context;
        private readonly IAuthorizationService _authorizationService;
        private readonly UserManager<IdentityUser> _userManager;

        public IList<Alumnos>? alumnos {  get; set; } //extrae datos
        public bool IsAuthenticated { get; private set; }
        public bool CanRegister { get; private set; }
        public bool CanManage { get; private set; }

        public IndexModel(
            ILogger<IndexModel> logger,
            ApplicationDbContext context,
            IAuthorizationService authorizationService,
            UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }
        public async Task<IActionResult> OnGetAsync()
        {
            if (_context == null || _context.Alumnos == null || _context.Carreras == null)
            {
                TempData["Error"] = "Error en la base de datos";
                _logger.LogError("Error en la base de datos");
                return RedirectToPage("/Index");
            }
            //si el contexto o la tabla alumnos es nula, devuelve un error

            IsAuthenticated = User.Identity?.IsAuthenticated == true;
            if (!IsAuthenticated)
            {
                alumnos = null;
                return Page();
            }

            var isAdmin = User.IsInRole(Roles.AdministradoresRole);
            var isCoord = User.IsInRole(Roles.CoordinadoresRole);
            var isSecre = User.IsInRole(Roles.SecretariasRole);

            CanRegister = isAdmin || isCoord || isSecre;
            CanManage = isAdmin || isCoord || isSecre;

            var query = _context.Alumnos
                .Include(a => a.Carreras)
                .AsNoTracking()
                .AsQueryable();

            if (isSecre && !isAdmin && !isCoord)
            {
                var user = await _userManager.GetUserAsync(User);
                var userId = user?.Id;
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    query = query.Where(a => a.OwnerID == userId);
                }
                else
                {
                    alumnos = new List<Alumnos>();
                    return Page();
                }
            }

            alumnos = await query.ToListAsync(); //extrae datos de la tabla alumnos
            return Page();
        }
    }
}
//Nuestra app es asincrona
