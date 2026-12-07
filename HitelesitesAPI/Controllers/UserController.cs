using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
       private HitelesitContext _context;
        public UserController(HitelesitContext context)
        {
            _context = context;
        }
        [HttpPost("NewUser")]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            try
            { 
                if (user == null)
                {
                    return BadRequest("A felhasználó adatai hiányoznak.");
                }

               await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen létrehozva.",Obj= user });
            }
            catch (Exception ex)
            {

                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message,ex });
            }
          
        }
        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] User user)
        {
            try
            {
                var modUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == user.Id);
                if (modUser == null)
                {
                    return NotFound("A felhasználó nem található.");
                }
                
                 _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen frissítve.", Obj = user });
            }
            catch (Exception ex)
            {

                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] int userId)
        {
            try
            {
                var delUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
                if (delUser == null)
                {
                    return NotFound("A felhasználó nem található.");
                }
                _context.Users.Remove(delUser);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A felhasználó sikeresen törölve.", Obj = delUser });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }

        [HttpGet("ById={id}")]
        public async Task<IActionResult> GetUserById([FromQuery] int id)
        {
            try
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                {
                    return NotFound("A felhasználó nem található.");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
    }
}
