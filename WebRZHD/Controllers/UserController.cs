using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebRZHD.Models;

namespace WebRZHD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    RZHDContext _context;

    public UserController(RZHDContext context) =>
        _context = context;

    public record class UserDto(string login, string password);

    [HttpPost("auth")]
    public async Task<IActionResult> GetUserAsync([FromBody] UserDto authDto)
    {
        var user = _context.Users.FirstOrDefault(x => x.Login == authDto.login && x.Password == authDto.password);

        if (user is null)
            return StatusCode(401, "неверный логин или пароль");

        return Ok(user);
    }

    [HttpPost("reg")]
    public async Task<IActionResult> RegUserAsync([FromBody] UserDto authDto)
    {
        if (await _context.Users.AnyAsync(x => x.Login == authDto.login))
            return Conflict("этот логин занят");

        User user = new()
        {
            Login = authDto.login,
            Password = authDto.password,
            Role = "user"
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return StatusCode(201, user);
    }

    [HttpGet("passportData")]
    public async Task<IActionResult> GetPassportData(string login)
    {
        var passport = _context.PassportData.FirstOrDefault(x => x.Login == login);

        if(passport is null)
            return NotFound("Вашего паспорта нет в базе данных");

        return Ok(passport);
    }

    [HttpPost("addPassportData")]
    public async Task<IActionResult> AddPassportData([FromBody] PassportDatum new_passport)
    {
        try
        {
            var id = _context.PassportData.ToList().MaxBy(x => x.Id) is PassportDatum maxPassport ? maxPassport.Id + 1 : 1;

            new_passport.Id = id;

            _context.PassportData.Add(new_passport);

            await _context.SaveChangesAsync();

            return StatusCode(201, new_passport);
        }
        catch(DbUpdateConcurrencyException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest();
        }
    }

    [HttpPatch("updatePassportData")]
    public async Task<IActionResult> UpdatePassportData([FromBody] PassportDatum new_passport)
    {
        try
        {
            var passport = _context.PassportData.FirstOrDefault(x => x.Id == new_passport.Id);

            if (passport is null)
                return NotFound("паспорта с таким Id не существует");

            passport.PassportSeries = new_passport.PassportSeries;
            passport.PassportNumber = new_passport.PassportNumber;
            passport.FirstName = new_passport.FirstName;
            passport.LastName = new_passport.LastName;
            passport.MiddleName = new_passport.MiddleName;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest();
        }
    }
}
