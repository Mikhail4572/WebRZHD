using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using WebRZHD.Dtos;
using WebRZHD.Models;

namespace WebRZHD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserScheduleController : ControllerBase
{
    RZHDContext _context;

    public UserScheduleController(RZHDContext context) =>
        _context = context;
       

    [HttpGet("getMySales")]
    public async Task<IActionResult> GetMySales(string login)
    {
        var sales = _context.UserSchedules.Where(x => x.LoginUser == login).ToList();
        if (sales.Count == 0)
            return NotFound();
        try
        {
            var result = sales.Select(sale => new
            {
                sale,
                schedule = _context.Schedules.FirstOrDefault(x => x.Id == sale.IdSchedule),
                arrivalStation = _context.Stations.FirstOrDefault(x => x.Id == _context.Schedules.FirstOrDefault(x => x.Id == sale.IdSchedule).ArrivalStation),
                departureStation = _context.Stations.FirstOrDefault(x => x.Id == _context.Schedules.FirstOrDefault(x => x.Id == sale.IdSchedule).DepartureStation),
            }).ToList();

            return Ok(result);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
