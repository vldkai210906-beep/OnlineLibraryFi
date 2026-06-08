using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class AllLoansModel : PageModel
    {
        private readonly AppDbContext _db;
        public AllLoansModel(AppDbContext db) => _db = db;
        public List<Loan> Loans { get; set; } = new();
        public async Task OnGetAsync() => Loans = await _db.Loans.Include(l => l.User).Include(l => l.Book).OrderByDescending(l => l.LoanDate).ToListAsync();
    }
}