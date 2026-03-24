using _03_identity.Data;
using _03_identity.Models;
using _03_identity.Tools;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarreraModel = _03_identity.Models.Carreras;

namespace _03_identity.Pages
{
    [Authorize(Roles = "Administradores,Secretarias,Coordinadores")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Alumnos Alumno { get; set; } = new();

        public SelectList CarrerasList { get; private set; } = default!;
        public SelectList EstadosList { get; private set; } = default!;
        public SelectList GenerosList { get; private set; } = default!;
        public List<SelectListItem> EstadosRList { get; private set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadAsync();
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                Alumno.OwnerID = user.Id;
            }

            ReglasRFC.CompletarIdentificadores(Alumno);
            _context.Alumnos.Add(Alumno);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }

        private async Task LoadAsync()
        {
            var carreras = await _context.Carreras
                .AsNoTracking()
                .Where(c => !c.Borrado)
                .ToListAsync();

            CarrerasList = new SelectList(carreras, nameof(CarreraModel.ID), nameof(CarreraModel.Nombre));

            var estados = Enum.GetValues(typeof(Alumnos.Estados))
                .Cast<Alumnos.Estados>()
                .Select(e => new { Id = e, Name = e.ToString().Replace("_", " ") })
                .ToList();
            EstadosList = new SelectList(estados, "Id", "Name");

            var generos = Enum.GetValues(typeof(Alumnos.Generos))
                .Cast<Alumnos.Generos>()
                .Select(g => new { Id = g, Name = g.ToString() })
                .ToList();
            GenerosList = new SelectList(generos, "Id", "Name");

            EstadosRList = Alumnos.EstadosCatalogo
                .Select(kv => new SelectListItem { Value = kv.Key, Text = $"{kv.Key} - {kv.Value}" })
                .ToList();
        }
    }
}
