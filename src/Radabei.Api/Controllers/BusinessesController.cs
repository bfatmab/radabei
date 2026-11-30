using Microsoft.AspNetCore.Mvc;
using Radabei.Api.Models;
using Microsoft.EntityFrameworkCore;
using Radabei.Api.Data;
using Radabei.Api.Dtos;
using Radabei.Api.Helpers;

namespace Radabei.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessesController(AppDbContext db) : ControllerBase
    {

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
            var business = new Business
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
        public async Task<IActionResult> Update(int id, CreateBusinessRequest request)
        {
            var business = await db.Businesses.FindAsync(id);
            if (business is null)
            {
                return NotFound();
            }
            business.Name = request.Name;
            business.Address = request.Address;
            business.City = request.City;
            business.Latitude = request.Latitude;
            business.Longitude = request.Longitude;
            business.Phone = request.Phone;
            business.Website = request.Website;
            business.Type = request.Type;
            await db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var business = await db.Businesses.FindAsync(id);
            if (business is null)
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
            if (city is not null)
            {
                query = query.Where(b => b.City == city);
            }
            if (type is not null)
            {
                query = query.Where(b => b.Type == type || b.Type == BusinessType.RepairAndParts);
            }
            var business = await query.OrderBy(b => b.Name).ToListAsync();
            return Ok(business);
        }


        [HttpGet("nearby")]
        public async Task<ActionResult<List<NearbyBusinessResponse>>> GetNearBy(double lat, double lng)
        {//1. bütün dükkanları veritabanından al
            var business = await db.Businesses.ToListAsync();

            //2. cevap kutuları icin ici bos liste
            var result = new List<NearbyBusinessResponse>();

            //3.her dükkan icin kutuyu doldur
            foreach (var b in business)
            {
                result.Add(new NearbyBusinessResponse
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    Latitude = b.Latitude,
                    Longitude = b.Longitude,
                    Type = b.Type,
                    DistanceKm = Math.Round(Distance.Km(lat, lng, b.Latitude, b.Longitude), 1)
                });
            }
            //4. en yakından uzaga sırala
            var sorted = result.OrderBy(b => b.DistanceKm).ToList();
            return Ok(sorted);
        }
    }
}
