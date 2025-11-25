using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;

namespace MyLibraryFront.Pages.jigsaws
{
    public class EditModel : PageModel
    {
        private readonly MyLibraryFrontContext _context;

        public EditModel(MyLibraryFrontContext context)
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

            var jigsaw =  await _context.Jigsaws.FirstOrDefaultAsync(m => m.Id == id);
            if (jigsaw == null)
            {
                return NotFound();
            }
            Jigsaw = jigsaw;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Diagnostic: capture what was posted and what model binding produced
            var formValue = Request.Form["Jigsaw.Finished"].ToString();
            ModelState.TryGetValue("Jigsaw.Finished", out var msEntry);
            var msAttempted = msEntry?.AttemptedValue;
            var msErrors = msEntry == null ? "" : string.Join(";", msEntry.Errors.Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? e.Exception?.Message : e.ErrorMessage));
            TempData["DebugFinished"] = $"Form:{formValue} Bound:{Jigsaw?.Finished} ModelStateAttempted:{msAttempted} ModelStateErrors:{msErrors}";

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? e.Exception?.Message : e.ErrorMessage));
                if (!string.IsNullOrEmpty(errors))
                {
                    TempData["ModelErrors"] = errors;
                }
                return Page();
            }

            _context.Attach(Jigsaw).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JigsawExists(Jigsaw.Id))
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

        private bool JigsawExists(int id)
        {
            return _context.Jigsaws.Any(e => e.Id == id);
        }
    }
}
