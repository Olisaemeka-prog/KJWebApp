//using LibraryManagementSystem.Data;
//using LibraryManagementSystem.Models.Entities;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Http.HttpResults;
//using Microsoft.AspNetCore.Mvc;

//namespace LibraryManagementSystem.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UsersControllers : ControllerBase
//    {
//        private readonly LibraryContext librarycontext;

//        public UsersControllers(LibraryContext librarycontext)
//        {
//            this.librarycontext = librarycontext;
//        }
//        [HttpGet]
//        public IActionResult GetUsers()
//        {
//            var AllUsers = librarycontext.Users.ToList();
//            return Ok(AllUsers);
//        }

//        [HttpGet("{id}")]
//        public IActionResult GetUser(int id)
//        {
//            var GetUsers = librarycontext.Users.Find(id);
//            return Ok(GetUsers);
//        }

//        [HttpPost]
//        public IActionResult AddMember([FromBody] Users newuser)
//        {

//            if (newuser == null)
//            {
//                return BadRequest();
//            }
//            var AddMembers = librarycontext.Users.Add(newuser);
//            librarycontext.SaveChanges();
//            return CreatedAtAction(nameof(GetUser), new { id = newuser.Id }, newuser);
//        }
//        [HttpPut]
//        public IActionResult UpdateMember([FromBody] Users updateduser)
//        {

//            if (updateduser == null)
//            {
//                return BadRequest();
//            }
//            var ExistingUser = librarycontext.Users.Find(updateduser.Id);
//            if (ExistingUser == null)
//            {
//                return NotFound();
//            }
//            ExistingUser.Name = updateduser.Name;
//            ExistingUser.Email = updateduser.Email;
//            ExistingUser.Phone = updateduser.Phone;
//            librarycontext.SaveChanges();
//            return NoContent();

//        }
//    }
//}
