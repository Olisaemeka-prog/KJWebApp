using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly LibraryContext libraryContext;

        public BorrowController(LibraryContext libraryContext)
        {
            this.libraryContext = libraryContext;

        }
        [HttpPost]
        public IActionResult BorrowBook([FromBody] Borrow borrow)
        {
       
            var book = libraryContext.Books.Find(borrow.BookId);
            if (book == null) return NotFound("Book not found");

            
            var member = libraryContext.Members.Find(borrow.MemberId);
            if (member == null) return NotFound("Member not found");

            libraryContext.Borrows.Add(borrow);
            libraryContext.SaveChanges();

            return Ok(borrow);
        }

        // Return a book
        [HttpPut("{id}/return")]
        public IActionResult ReturnBook(int id)
        {
            var borrow = libraryContext.Borrows.Find(id);
            if (borrow == null) return NotFound("Borrow record not found");

            borrow.ReturnDate = DateTime.Now;
            libraryContext.SaveChanges();

            return Ok(borrow);
        }

        // See all borrows
        [HttpGet]
        public IActionResult GetAllBorrows()
        {
            var borrows = libraryContext.Borrows.ToList();

            return Ok(borrows);
        }
    }
}

 
        
    

    
    
