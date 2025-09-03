using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Models
{
    public class Borrow
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member member { get; set; }
        public int BookId { get; set; }
        public Book book { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
