using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class AddBookModel : PageModel
    {
        private readonly AppDbContext _db;
        public AddBookModel(AppDbContext db) => _db = db;
        [BindProperty] public Book Book { get; set; } = new();
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            Book.AvailableCopies = Book.TotalCopies;
            _db.Books.Add(Book);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Книга добавлена";
            return RedirectToPage("/Admin/Index");
        }
    }
}