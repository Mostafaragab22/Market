using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Market.Models;
namespace Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        MRcontext context;
        public UserController(MRcontext _MRcontext)
        {
            context = _MRcontext;
        }

        [HttpGet]
        public IActionResult AllUser()
        {
            List<Users> USerList = context.Users.ToList();
            return Ok(USerList);
        }
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            Users user = context.Users.FirstOrDefault(u => u.UserID == id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet("username/{username}")]
        public IActionResult GetUser2(string username)
        {
            Users user = context.Users.FirstOrDefault(u => u.Username.ToLower() == username.ToLower());
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost]
        public IActionResult PostUser( Users user)
        {
            context.Users.Add(user);
            context.SaveChanges();
            return CreatedAtAction("GetUser", new { id = user.UserID });
        }

        [HttpPut("{id}")]
        public IActionResult PutUser(int id, Users userFromReq)
        {
            Users userFromDB = context.Users.FirstOrDefault( u=> u.UserID == id);
            if (userFromDB == null)
            {
                return NotFound();
            }

          
            userFromDB.Username = userFromReq.Username;
            userFromDB.Email = userFromReq.Email;
            userFromDB.Age = userFromReq.Age;
            userFromDB.Phone = userFromReq.Phone;
            userFromDB.orderCount = userFromReq.orderCount;
            userFromDB.roles = "user";

            context.SaveChanges();
            return Ok();

            }
        [HttpDelete]
        public IActionResult DeleteUser(int id)
        {
            Users user = context.Users.FirstOrDefault(u => u.UserID == id);
            if (user == null)
            {
                return NotFound();
            }

            context.Users.Remove(user);
            context.SaveChanges();
            return Ok();
            
        }
    } 
}
