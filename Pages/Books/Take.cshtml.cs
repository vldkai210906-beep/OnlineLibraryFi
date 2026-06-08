using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Books
{
    [Authorize]
    public class TakeModel : PageModel
    {
        private readonly AppDbContext _db;
        public TakeModel(AppDbContext db) => _db = db;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null || book.AvailableCopies <= 0)
            {
                TempData["Error"] = "Книга недоступна";
                return RedirectToPage("/Books/Index");
            }
            var userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var existing = await _db.Loans.FirstOrDefaultAsync(l => l.UserId == userId && l.BookId == id && l.Status == "active");
            if (existing != null)
            {
                TempData["Error"] = "Вы уже взяли эту книгу";
                return RedirectToPage("/Books/Index");
            }
            book.AvailableCopies--;
            var loan = new Loan { UserId = userId, BookId = id, LoanDate = DateTime.Now, DueDate = DateTime.Now.AddDays(14), Status = "active" };
            _db.Loans.Add(loan);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Книга \"{book.Title}\" выдана до {loan.DueDate:dd.MM.yyyy}";
            return RedirectToPage("/Books/Profile");
        }
    }
}