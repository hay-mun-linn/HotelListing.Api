using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController(HotelListingDbContext context) : ControllerBase
{

    // GET: api/Hotel
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetHotelsDto>>> GetHotel()
    {
        var hotels = await context.Hotels.Select(
            h => new GetHotelsDto(h.Id,h.Name,h.Address,h.Rating,h.CountryId)).ToListAsync();
        return Ok(hotels);
    }

    // GET: api/Hotel/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetHotelDto>> GetHotel(int id)
    {
        var hotel = await context.Hotels
            .Where(h => h.Id == id)
            .Select(h => new GetHotelDto
            (h.Id, h.Name, h.Address, h.Rating, h.Country!.Name
            ))
            .FirstOrDefaultAsync();

        if (hotel == null)
        {
            return NotFound();
        }

        return hotel;
    }

    // PUT: api/Hotel/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutHotel(int? id, UpdateHotelDto hotel)
    {
        if (id != hotel.Id)
        {
            return BadRequest();
        }
        var existingHotel = await context.Hotels.FindAsync(id);
        if (existingHotel==null)
        {
            return NotFound();   
        }
        existingHotel.Name = hotel.Name;
        existingHotel.Address = hotel.Address;
        existingHotel.Rating = hotel.Rating;
        existingHotel.CountryId = hotel.CountryId;

        context.Entry(existingHotel).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await HotelExistsAsync(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Hotel
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Hotel>> PostHotel(CreateHotelDto hotel)
    {
        var hotelEntity = new Hotel
        {
            Name = hotel.Name,
            Address = hotel.Address,
            Rating = hotel.Rating,
            CountryId = hotel.CountryId
        };

        context.Hotels.Add(hotelEntity);
        await context.SaveChangesAsync();

        return CreatedAtAction("GetHotel", new { id = hotelEntity.Id }, hotelEntity);
    }

    // DELETE: api/Hotel/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int? id)
    {
        var hotel = await context.Hotels.FindAsync(id);
        if (hotel == null)
        {
            return NotFound();
        }

        context.Hotels.Remove(hotel);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> HotelExistsAsync(int? id)
    {
        return await context.Hotels.AnyAsync(e => e.Id == id);
    }
}
