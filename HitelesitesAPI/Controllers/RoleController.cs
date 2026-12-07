using HitelesitesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class RoleController : ControllerBase
    {
        private HitelesitContext _context;
        public RoleController(HitelesitContext context)
        {
            _context = context;
        }
            [HttpPost("NewRole")]
        public async Task<IActionResult> CreateRole([FromBody] Role role)
        {
            try
            {
                if (role == null)
                {
                    return BadRequest("A szerep adatai hiányoznak.");
                }

                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerep sikeresen létrehozva.", Obj = role });
            }
            catch (Exception ex)
            {

                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
        [HttpPut("UpdateRole")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] Role role)
        {
            try
            {
                var modRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == role.Id);
                if (modRole == null)
                {
                    return NotFound("A szerep nem található.");
                }

                _context.Roles.Update(role);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerep sikeresen frissítve.", Obj = role  });
            }
            catch (Exception ex)
            {

                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
        public async Task<IActionResult> DeleteRole([FromQuery] int roleId)
        {
            try
            {
                var delRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId);
                if (delRole == null)
                {
                    return NotFound("A szerep nem található.");
                }
                _context.Roles.Remove(delRole);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { Message = "A szerep sikeresen törölve.", Obj = delRole });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
        [HttpGet("ById{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            try
            {
                var role = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
                if (role == null)
                {
                    return NotFound("A szerep nem található.");
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { Message = $"Hiba a művelet közben:" + ex.Message, ex });
            }
        }
    }
}
