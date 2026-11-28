using Microsoft.AspNetCore.Mvc;
using Radabei.Api.Models;
using Microsoft.EntityFrameworkCore;
using Radabei.Api.Data;
using Radabei.Api.Dtos;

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

        [HttpPost]
        public async Task<ActionResult<Business>> Create(CreateBusinessRequest request)
        {
            var business =new Business
            {
                Name = request.Name,
                Address = request.Address,
                City = request.City,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Phone = request.Phone,
                Website = request.Website,
                Type = request.Type,
            };
            db.Businesses.Add(business);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = business.Id }, business);

        }
    }
}
