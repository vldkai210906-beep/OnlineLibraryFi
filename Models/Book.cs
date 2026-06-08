using System.ComponentModel.DataAnnotations;
namespace OnlineLibraryFinal.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; } = "";
        [Required] public string Author { get; set; } = "";
        public string? Genre { get; set; }
        public int Year { get; set; }
        [Range(1, 100)] public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;
    }
}