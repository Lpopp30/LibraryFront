using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;

namespace MyLibraryFront.Pages.Jigsaws
{
    public class DeleteModel : PageModel
    {
        private readonly MyLibraryFrontContext _context;

        public DeleteModel(MyLibraryFrontContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Models.Jigsaws Jigsaw { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jigsaw = await _context.Jigsaws.FirstOrDefaultAsync(m => m.Id == id);

            if (jigsaw == null)
            {
                return NotFound();
            }
            else
            {
                Jigsaw = jigsaw;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jigsaw = await _context.Jigsaws.FindAsync(id);
            if (jigsaw != null)
            {
                Jigsaw = jigsaw;
                _context.Jigsaws.Remove(Jigsaw);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
