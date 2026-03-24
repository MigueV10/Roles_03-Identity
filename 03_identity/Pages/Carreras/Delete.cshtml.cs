using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using _03_identity.Data;
using _03_identity.Models;
using CarreraModel = _03_identity.Models.Carreras;

namespace _03_identity.Pages.Carreras
{
    public class DeleteModel : PageModel
    {
        private readonly _03_identity.Data.ApplicationDbContext _context;

        public DeleteModel(_03_identity.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CarreraModel Carreras { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carreras = await _context.Carreras.FirstOrDefaultAsync(m => m.ID == id);

            if (carreras is not null)
            {
                Carreras = carreras;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carreras = await _context.Carreras.FindAsync(id);
            if (carreras != null)
            {
                Carreras = carreras;
                _context.Carreras.Remove(Carreras);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
