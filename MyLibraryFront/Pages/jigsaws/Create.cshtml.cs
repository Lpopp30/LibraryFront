using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyLibraryFront.Data;
using MyLibraryFront.Models;

namespace MyLibraryFront.Pages.Jigsaws
{
    public class CreateModel : PageModel
    {
        private readonly MyLibraryFrontContext _context;

        public CreateModel(MyLibraryFrontContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Models.Jigsaws Jigsaw { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Jigsaws.Add(Jigsaw);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
