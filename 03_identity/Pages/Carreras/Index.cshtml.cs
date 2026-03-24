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
    public class IndexModel : PageModel
    {
        private readonly _03_identity.Data.ApplicationDbContext _context;

        public IndexModel(_03_identity.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CarreraModel> Carreras { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Carreras = await _context.Carreras.ToListAsync();
        }
    }
}
