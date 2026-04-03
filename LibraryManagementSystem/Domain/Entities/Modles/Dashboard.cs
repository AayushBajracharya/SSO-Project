using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Modles
{
    public class Dashboard
    {
        public int TotalStudentCount { get; set; }
        public int TotalBookCount { get; set; }
        public int TotalTransactionCount { get; set; }
        public int TotalBorrowedBooks { get; set; }
        public int TotalReturnedBooks { get; set; }
        [NotMapped]
        public List<OverdueBorrower> OverdueBorrowers { get; set; } = new();
    }
    public class OverdueBorrower
    {
        public string Name { get; set; }
        public int BorrowedId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
    }
}
