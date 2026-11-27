using Microsoft.AspNetCore.Mvc;
using Radabei.Api.Models;
using Microsoft.EntityFrameworkCore;
using Radabei.Api.Data;

namespace Radabei.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessesController(AppDbContext db) : ControllerBase
    {


        [HttpGet]
        public async Task<ActionResult<List<Business>>> GetBusinesses()
        {
            return Ok(await db.Businesses.ToListAsync());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Business>> GetById(int id)
        {
            var business = await db.Businesses.FindAsync(id);
            if (business is null)
            {
                return NotFound();
            }
            return Ok(business);
        }
    }
}
