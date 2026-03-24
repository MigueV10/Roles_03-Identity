using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using _03_identity.Data;
using _03_identity.Models;
using CarreraModel = _03_identity.Models.Carreras;

namespace _03_identity.Pages.Carreras
{
    public class CreateModel : PageModel
    {
        private readonly _03_identity.Data.ApplicationDbContext _context;

        public CreateModel(_03_identity.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public CarreraModel Carreras { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Carreras.Add(Carreras);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
