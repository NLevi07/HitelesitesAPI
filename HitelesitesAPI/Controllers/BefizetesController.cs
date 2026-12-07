using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HitelesitesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BefizetesController : ControllerBase
    {
        private HitelesitContext _context;
        public BefizetesController(HitelesitContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var befizetesek = await _context.Befizetes.AsNoTracking().ToListAsync();
                return Ok(befizetesek);
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"Hiba a művelet közben:" + ex.Message);
            }
        }
    }
}
