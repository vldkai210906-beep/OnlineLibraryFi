using System.ComponentModel.DataAnnotations;
namespace OnlineLibraryFinal.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required] public string Login { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        public string Role { get; set; } = "user";
        [Required] public string FullName { get; set; } = "";
        [EmailAddress] public string Email { get; set; } = "";
    }
}