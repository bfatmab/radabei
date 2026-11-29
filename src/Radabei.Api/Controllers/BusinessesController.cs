using Microsoft.AspNetCore.Mvc;
using Radabei.Api.Models;
using Microsoft.EntityFrameworkCore;
using Radabei.Api.Data;
using Radabei.Api.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Radabei.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessesController(AppDbContext db) : ControllerBase
    {


        // [HttpGet]
        // public async Task<ActionResult<List<Business>>> GetBusinesses()
        // {
        //     return Ok(await db.Businesses.ToListAsync());
        // }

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

        [HttpPut("{id}")]
        public async Task<IActionResult> Update (int id, CreateBusinessRequest request)
        {
            var business =await db.Businesses.FindAsync(id);
            if(business is null)
            {
                return NotFound();
            }
           business.Name= request.Name;
           business.Address = request.Address;
           business.City=request.City;
           business.Latitude=request.Latitude;
           business.Longitude= request.Longitude;
           business.Phone=request.Phone;
           business.Website =request.Website;
           business.Type=request.Type;
            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
    {
        var business = await db.Businesses.FindAsync(id);
        if(business is null)
        {
            return NotFound();
        }
        db.Businesses.Remove(business);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<Business>>> GetBusinesses(string? city, BusinessType? type)
        {
            var query = db.Businesses.AsQueryable();
            if(city is not null)
            {
                query = query.Where(b=>b.City ==city);
            }
            if(type is not null)
            {
                query =query.Where(b=>b.Type==type);
            }
            var business= await query.OrderBy(b=>b.Name).ToListAsync();
            return Ok(business);
        }
    }
}
