using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly LibraryContext libraryContext;

        public MembersController(LibraryContext libraryContext)
        {
            this.libraryContext = libraryContext;
        }

        [HttpGet]
        public IActionResult GetMembers()
        {
            var AllMembers = libraryContext.Members.ToList();
            return Ok(AllMembers);
        }
        [HttpGet("{id}")]
        public IActionResult GetMember(int id)
        {
            var GetMember = libraryContext.Members.Find(id);
            return Ok(GetMember);
        }
        [HttpPost]
        public IActionResult AddMembers([FromBody] Member newmember)
        {
            if (newmember == null)
            {
                return BadRequest();
            }
            libraryContext.Members.Add(newmember);
            libraryContext.SaveChanges();

            return CreatedAtAction(nameof(GetMember), new { id = newmember.Id }, newmember);
        }
        [HttpPut("{id}")]

        public IActionResult UpdateBook(int id, [FromBody] Member updatedMember)
        {
            if (updatedMember == null || updatedMember.Id != id)
            {
                return BadRequest();
            }

            var ExistingMember = libraryContext.Members.Find(id);
            if (ExistingMember == null)
            {
                return NotFound();
            }
            ExistingMember.Id = updatedMember.Id;
            ExistingMember.Name = updatedMember.Name;
            ExistingMember.Email= updatedMember.Email;
            ExistingMember.Phone = updatedMember.Phone;


            libraryContext.SaveChanges();
            return NoContent();

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMember(int id)
        {
            var member = libraryContext.Members.Find(id);
            if (member == null)
            {
                return NotFound();
            }
            libraryContext.Members.Remove(member);
            libraryContext.SaveChanges();
            return NoContent();

        }

    }
}
