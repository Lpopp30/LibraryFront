using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MyLibraryFront.Pages.Books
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

        public IList<books> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var query = _context.books.AsQueryable();

            if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Value))
            {
                query = Filter switch
                {
                    "Titel" => query.Where(b => b.Titel.Contains(Value)),
                    "Writer" => query.Where(b => b.Writer.Contains(Value)),
                    "Genre" => query.Where(b => b.Genre.Contains(Value)),
                    "Series" => query.Where(b => b.Series.Contains(Value)),
                    "Owner" => query.Where(b => b.Owner.Contains(Value)),
                    "Date" => query.Where(b => b.Date.ToString().Contains(Value)),
                    "SeriesNumber" => query.Where(b => b.SeriesNumber.ToString().Contains(Value)),
                    "Rating" => query.Where(b => b.Rating.ToString().Contains(Value)),
                    "Pages" => query.Where(b => b.Pages.ToString().Contains(Value)),
                    _ => query
                };
            }

            if (!string.IsNullOrEmpty(Sort))
            {
                if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Value))
                {
                    query = Filter switch
                    {
                        "Titel" => query.Where(b => b.Titel.Contains(Value)),
                        "Writer" => query.Where(b => b.Writer.Contains(Value)),
                        "Genre" => query.Where(b => b.Genre.Contains(Value)),
                        "Series" => query.Where(b => b.Series.Contains(Value)),
                        "Owner" => query.Where(b => b.Owner.Contains(Value)),
                        "Date" => query.Where(b => b.Date.ToString().Contains(Value)),
                        "SeriesNumber" => query.Where(b => b.SeriesNumber.ToString().Contains(Value)),
                        "Rating" => query.Where(b => b.Rating.ToString().Contains(Value)),
                        "Pages" => query.Where(b => b.Pages.ToString().Contains(Value)),
                        _ => query
                    };
                }
                query = (Sort, Order) switch
                {
                    ("Titel", "Asc") => query.OrderBy(b => b.Titel),
                    ("Titel", "Desc") => query.OrderByDescending(b => b.Titel),

                    ("Writer", "Asc") => query.OrderBy(b => b.Writer),
                    ("Writer", "Desc") => query.OrderByDescending(b => b.Writer),

                    ("Date", "Asc") => query.OrderBy(b => b.Date),
                    ("Date", "Desc") => query.OrderByDescending(b => b.Date),

                    ("Genre", "Asc") => query.OrderBy(b => b.Genre),
                    ("Genre", "Desc") => query.OrderByDescending(b => b.Genre),

                    ("Series", "Asc") => query.OrderBy(b => b.Series).ThenBy(b => b.SeriesNumber),
                    ("Series", "Desc") => query.OrderByDescending(b => b.Series).ThenBy(b => b.SeriesNumber),

                    ("SeriesNumber", "Asc") => query.OrderBy(b => b.SeriesNumber),
                    ("SeriesNumber", "Desc") => query.OrderByDescending(b => b.SeriesNumber),

                    ("Rating", "Asc") => query.OrderBy(b => b.Rating),
                    ("Rating", "Desc") => query.OrderByDescending(b => b.Rating),

                    ("Pages", "Asc") => query.OrderBy(b => b.Pages),
                    ("Pages", "Desc") => query.OrderByDescending(b => b.Pages),

                    ("Owner", "Asc") => query.OrderBy(b => b.Owner),
                    ("Owner", "Desc") => query.OrderByDescending(b => b.Owner),

                    _ => query
                };
            }
                Book = await query.ToListAsync();
        }



    }
}
