using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) => _db = db;
        public List<Book> Books { get; set; } = new();
        public string Search { get; set; } = "";
        public async Task OnGetAsync(string search)
        {
            Search = search;
            var query = _db.Books.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
            Books = await query.ToListAsync();
        }
    }
}