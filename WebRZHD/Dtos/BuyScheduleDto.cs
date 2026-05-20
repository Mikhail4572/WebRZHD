using System.Text.Json.Serialization;
using WebRZHD.Models;

namespace WebRZHD.Dtos;

public class BuyScheduleDto
{
    [JsonPropertyName("buySchedule")]
    public List<Schedule> BuySchedules { get; set; }

    [JsonPropertyName("login")]
    public string Login { get; set; }
}
