using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;

namespace OnlineLibraryFinal.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class DeleteBookModel : PageModel
    {
        private readonly AppDbContext _db;
        public DeleteBookModel(AppDbContext db) => _db = db;
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book != null)
            {
                bool hasActiveLoans = await _db.Loans.AnyAsync(l => l.BookId == id && l.Status == "active");
                if (hasActiveLoans)
                    TempData["Error"] = "Нельзя удалить книгу: есть активные выдачи";
                else
                {
                    _db.Books.Remove(book);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Книга удалена";
                }
            }
            return RedirectToPage("/Admin/Index");
        }
    }
}