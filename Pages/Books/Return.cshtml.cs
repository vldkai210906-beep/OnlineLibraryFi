using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;

namespace OnlineLibraryFinal.Pages.Books
{
    [Authorize]
    public class ReturnModel : PageModel
    {
        private readonly AppDbContext _db;
        public ReturnModel(AppDbContext db) => _db = db;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var loan = await _db.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == id);
            if (loan == null || loan.Status != "active") return RedirectToPage("/Books/Profile");
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            if (loan.UserId != userId && !User.IsInRole("admin")) return Forbid();
            loan.Status = "returned";
            loan.ReturnDate = DateTime.Now;
            loan.Book.AvailableCopies++;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Книга \"{loan.Book.Title}\" возвращена";
            return RedirectToPage("/Books/Profile");
        }
    }
}