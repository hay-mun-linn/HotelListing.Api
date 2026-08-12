using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;

namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController(HotelListingDbContext context) : ControllerBase
{

    // GET: api/Country
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetCountriesDto>>> GetCountry()
    {
       var countries = await context.Countries.Select(
           c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName)).ToListAsync();
        return Ok(countries);
    }

    // GET: api/Country/5
    [HttpGet("{countryid}")]
    public async Task<ActionResult<GetCountryDto>> GetCountry(int countryid)
    {
        var country = await context.Countries
            .Where(c => c.CountryId == countryid)
            .Select(c => new GetCountryDto(c.CountryId,c.Name,c.ShortName,
              c.Hotels.Select(h => new GetHotelSlimDto(h.Id, h.Name, h.Address, h.Rating)).ToList()
            )).FirstOrDefaultAsync();
            

        if (country == null)
        {
            return NotFound();
        }

        return Ok(country);
    }

    // PUT: api/Country/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{countryid}")]
    public async Task<IActionResult> PutCountry(int? countryid, UpdateCountryDto country)
    {
        if (countryid != country.Id)
        {
            return BadRequest();
        }
        var existingCountry = await context.Countries.FindAsync(countryid);

        if (existingCountry == null)
        {
            return NotFound();
        }
        existingCountry.Name = country.Name;
        existingCountry.ShortName = country.ShortName;


        context.Entry(existingCountry).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        { 
            if (!await CountryExistsAsyn(countryid))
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

    // POST: api/Country
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetCountryDto>> PostCountry(CreateCountryDto country)
    {
        var countryEntity = new Country
        {
            Name = country.Name,
            ShortName = country.ShortName
        };

        context.Countries.Add(countryEntity);
        await context.SaveChangesAsync();

        var resultDto = new GetCountryDto(countryEntity.CountryId, countryEntity.Name, countryEntity.ShortName,[]);

        return CreatedAtAction("GetCountry", new { countryid = countryEntity.CountryId }, resultDto);
    }

    // DELETE: api/Country/5
    [HttpDelete("{countryid}")]
    public async Task<IActionResult> DeleteCountry(int? countryid)
    {
        var country = await context.Countries.FindAsync(countryid);
        if (country == null)
        {
            return NotFound();
        }

        context.Countries.Remove(country);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> CountryExistsAsyn(int? countryid)
    {
        return await context.Countries.AnyAsync(e => e.CountryId == countryid);
    }
}
