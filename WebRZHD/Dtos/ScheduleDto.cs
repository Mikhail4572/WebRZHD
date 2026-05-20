using System.Text.Json.Serialization;
using WebRZHD.Models;

namespace WebRZHD.Dtos;

public class ScheduleDto
{
    [JsonPropertyName("schedule")]
    public Schedule Schedule { get; set; }

    [JsonPropertyName("arrivalStation")]
    public Station ArrivalStation { get; set; }

    [JsonPropertyName("departureStation")]
    public Station DepartureStation { get; set; }
}
