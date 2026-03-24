using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _03_identity.Data;
using _03_identity.Models;
using CarreraModel = _03_identity.Models.Carreras;

namespace _03_identity.Pages.Carreras
{
    public class EditModel : PageModel
    {
        private readonly _03_identity.Data.ApplicationDbContext _context;

        public EditModel(_03_identity.Data.ApplicationDbContext context)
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

            var carreras =  await _context.Carreras.FirstOrDefaultAsync(m => m.ID == id);
            if (carreras == null)
            {
                return NotFound();
            }
            Carreras = carreras;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Carreras).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarrerasExists(Carreras.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool CarrerasExists(int id)
        {
            return _context.Carreras.Any(e => e.ID == id);
        }
    }
}
