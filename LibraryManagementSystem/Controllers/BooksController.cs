using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext libraryContext;

        public BooksController(LibraryContext libraryContext) {

            this.libraryContext = libraryContext;

        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            var AlBooks = libraryContext.Books.ToList();
            return Ok(AlBooks);
        }
        [HttpGet("{id}")]
        public IActionResult GetBook(int id)
        {
            var GetBooks = libraryContext.Books.Find(id);
            return Ok(GetBooks);
        }
        [HttpPost]
        public IActionResult AddBooks([FromBody] Book newbook)
        {
            if (newbook == null) {
                return BadRequest();
            }
            libraryContext.Books.Add(newbook);
            libraryContext.SaveChanges();

            return CreatedAtAction(nameof(GetBook), new { id = newbook.Id }, newbook);
        }
        [HttpPut("{id}")]

        public IActionResult UpdateBook(int id, [FromBody] Book updatedBook) { 
        if (updatedBook == null || updatedBook.Id != id)
            {
                return BadRequest();
            }

           var ExistingBook =  libraryContext.Books.Find(id);
            if(ExistingBook == null)
            {
                return NotFound();
            }
            ExistingBook.Title = updatedBook.Title;
            ExistingBook.Author = updatedBook.Author;
            ExistingBook.IsAvaiable = updatedBook.IsAvaiable;

            libraryContext.SaveChanges();
            return NoContent();

        }
        [HttpDelete("{id}")]
        public IActionResult Deletebook(int id)
        {
            var book = libraryContext.Books.Find(id);
            if (book == null) {
                return NotFound();
                    }
            libraryContext.Books.Remove(book);
            libraryContext.SaveChanges();   
            return NoContent();

        }



    }
}
