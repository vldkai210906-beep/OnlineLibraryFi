using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineLibraryFinal.Data;
using OnlineLibraryFinal.Models;
using System.Linq;

namespace OnlineLibraryFinal.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _db;
        public RegisterModel(AppDbContext db) => _db = db;

        [BindProperty] public User User { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (_db.Users.Any(u => u.Login == User.Login))
                ModelState.AddModelError("User.Login", "Логин занят");
            if (_db.Users.Any(u => u.Email == User.Email))
                ModelState.AddModelError("User.Email", "Email занят");
            if (!ModelState.IsValid) return Page();

            User.Role = "user";
            _db.Users.Add(User);
            await _db.SaveChangesAsync();
            return RedirectToPage("/Account/Login");
        }
    }
}