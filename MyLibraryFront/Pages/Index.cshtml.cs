using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLibraryFront.Data;
using MyLibraryFront.Models;

namespace MyLibraryFront.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly MyLibraryFrontContext _context;

        public IndexModel(MyLibraryFrontContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }
        public IList<books> Book { get; set; }

        public void OnGet()
        {

        }
    }
}
