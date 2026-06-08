using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Books
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        private readonly AppDbContext _db;
        public ProfileModel(AppDbContext db) => _db = db;
        public List<Loan> Loans { get; set; } = new();
        public async Task OnGetAsync()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            Loans = await _db.Loans.Include(l => l.Book).Where(l => l.UserId == userId).OrderByDescending(l => l.LoanDate).ToListAsync();
        }
    }
}