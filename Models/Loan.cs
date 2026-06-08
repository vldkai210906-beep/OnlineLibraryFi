using System.ComponentModel.DataAnnotations.Schema;
namespace OnlineLibraryFinal.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")] public User? User { get; set; }
        public int BookId { get; set; }
        [ForeignKey("BookId")] public Book? Book { get; set; }
        public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "active";
    }
}