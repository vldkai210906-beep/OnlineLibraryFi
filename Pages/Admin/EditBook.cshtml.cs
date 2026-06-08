using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;

namespace OnlineLibraryFinal.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class EditBookModel : PageModel
    {
        private readonly AppDbContext _db;
        public EditBookModel(AppDbContext db) => _db = db;
        [BindProperty] public Book Book { get; set; } = new();
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();
            Book = book;
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            var existing = await _db.Books.FindAsync(Book.Id);
            if (existing == null) return NotFound();
            existing.Title = Book.Title;
            existing.Author = Book.Author;
            existing.Genre = Book.Genre;
            existing.Year = Book.Year;
            existing.TotalCopies = Book.TotalCopies;
            existing.AvailableCopies = Book.TotalCopies - (existing.TotalCopies - existing.AvailableCopies);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Изменения сохранены";
            return RedirectToPage("/Admin/Index");
        }
    }
}