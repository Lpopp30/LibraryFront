using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;

namespace MyLibraryFront.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly MyLibraryFrontContext _context;

        public DetailsModel(MyLibraryFrontContext context)
        {
            _context = context;
        }

        public books Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.books.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
