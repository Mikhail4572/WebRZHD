using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebRZHD.Dtos;
using WebRZHD.Models;

namespace WebRZHD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    RZHDContext _context;

    public ScheduleController(RZHDContext context) =>
        _context = context;


    [HttpGet("getStations")]
    public async Task<IActionResult> GetStations()
    {
        var stations = _context.Stations.ToList();

        return Ok(stations);
    }

    [HttpPost("buySchedules")]
    public async Task<IActionResult> BuySchedule([FromBody] BuyScheduleDto buySchedule)
    {
        var schedules = _context.Schedules.Where(x => buySchedule.BuySchedules.Select(y => y.Id).Contains(x.Id)).ToList();
        var buyer = _context.Users.FirstOrDefault(x => x.Login == buySchedule.Login);

        if (schedules is null || !schedules.Any())
            return NotFound("к сожалению такие рейсы не найден");

        if (buyer is null)
            return NotFound("к сожалению пользователь с таким логином не существует");

        if (!await _context.PassportData.AnyAsync(x => x.Login == buyer.Login))         
            return BadRequest("Без паспортных данных невозможно фофрмить билет");        

        try
        {
            foreach (var schedule in schedules)
            {
                UserSchedule userSchedule = new()
                {
                    IdSchedule = schedule.Id,
                    LoginUser = buyer.Login,
                    DateOfPurchase = DateOnly.FromDateTime(DateTime.Now)
                };

                _context.UserSchedules.Add(userSchedule);
                schedule.NumberOfAvailableSeats--;
            }

            _context.SaveChanges();

            return StatusCode(201, "Благодарим за покупку");

        }
        catch (DbUpdateConcurrencyException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest("Вы уже купили билет на этот рейс");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest();
        }
    }

    [HttpPost("addSchedules")]
    public async Task<IActionResult> AddSchedules([FromBody] Schedule addSchedule)
    {
        if(!ModelState.IsValid)
            return BadRequest();

        try
        {
            var id = _context.Schedules.ToList().MaxBy(x => x.Id) is Schedule scheduleId ? scheduleId.Id + 1 : 1;
            addSchedule.Id = id;

            _context.Schedules.Add(addSchedule);
            _context.SaveChanges();

            return StatusCode(201, "ресурс добавлен");
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest();
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex.InnerException?.Message + "\n" + ex.Message);
            return BadRequest("Вы уже купили билет на этот рейс");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return BadRequest();
        }

    }

    [HttpGet("getSchedules")]
    public async Task<IActionResult> GetSchedules()
    {
        var schedules = _context.Schedules.Where(x => x.DepartureDateTime >= DateTime.Now.AddHours(2) && x.NumberOfAvailableSeats > 0).ToList();

        var scheduleDtos = schedules.Select(x => new ScheduleDto
        {
            Schedule = x,
            ArrivalStation = _context.Stations.FirstOrDefault(y => y.Id == x.ArrivalStation),
            DepartureStation = _context.Stations.FirstOrDefault(y => y.Id == x.DepartureStation),
        }).ToList();

        return Ok(scheduleDtos);
    }
}
