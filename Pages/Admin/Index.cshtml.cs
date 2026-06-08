using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IndexModel(AppDbContext db) => _db = db;
        public List<Book> Books { get; set; } = new();
        public async Task OnGetAsync() => Books = await _db.Books.ToListAsync();
    }
}