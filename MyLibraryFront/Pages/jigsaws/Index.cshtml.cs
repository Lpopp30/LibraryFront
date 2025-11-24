using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace MyLibraryFront.Pages.Jigsaws
{
    public class IndexModel : PageModel
    {
        private readonly MyLibraryFrontContext _context;

        public IndexModel(MyLibraryFrontContext context)
        {
            _context = context;
        }
        [BindProperty(SupportsGet = true)]
        public string? Sort { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Order { get; set; } = "Asc";

        [BindProperty(SupportsGet = true)]
        public string? Filter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Value { get; set; }
        public IList<Models.Jigsaws> Jigsaw { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var query = _context.Jigsaws.AsQueryable();

            if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Value))
            {
                query = Filter switch
                {
                    "Name" => query.Where(b => b.Name.Contains(Value)),
                    "Brand" => query.Where(b => b.Brand.Contains(Value)),
                    "Pieces" => query.Where(b => b.Pieces.ToString().Contains(Value)),
                    "Finished" => query.Where(b => b.Finished.ToString().Contains(Value)),
                    
                    "Owner" => query.Where(b => b.Owner.Contains(Value)),
                    _ => query
                };
                
            }

            if (!string.IsNullOrEmpty(Sort))
            {
                if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Value))
                {
                    query = Filter switch
                    {
                        "Name" => query.Where(b => b.Name.Contains(Value)),
                        "Brand" => query.Where(b => b.Brand.Contains(Value)),
                        "Pieces" => query.Where(b => b.Pieces.ToString().Contains(Value)),
                        "Finished" => query.Where(b => b.Finished.ToString().Contains(Value)),
                        "Owner" => query.Where(b => b.Owner.Contains(Value)),
                        _ => query
                    };
                }
                query = (Sort, Order) switch
                {
                    ("Name", "Asc") => query.OrderBy(b => b.Name).ThenBy(b => b.Pieces),
                    ("Name", "Desc") => query.OrderByDescending(b => b.Name).ThenBy(b => b.Pieces),

                    ("Brand", "Asc") => query.OrderBy(b => b.Brand).ThenBy(b => b.Pieces),
                    ("Brand", "Desc") => query.OrderByDescending(b => b.Brand).ThenBy(b => b.Pieces),

                    ("Pieces", "Asc") => query.OrderBy(b => b.Pieces),
                    ("Pieces", "Desc") => query.OrderByDescending(b => b.Pieces),

                    ("Finished", "Asc") => query.OrderBy(b => b.Finished).ThenBy(b => b.Pieces),
                    ("Finished", "Desc") => query.OrderByDescending(b => b.Finished).ThenBy(b => b.Pieces),

                    ("Owner", "Asc") => query.OrderBy(b => b.Owner).ThenBy(b => b.Pieces),
                    ("Owner", "Desc") => query.OrderByDescending(b => b.Owner).ThenBy(b => b.Pieces),


                    _ => query
                };
            }
            Jigsaw = await query.ToListAsync();
        }

    }
}
