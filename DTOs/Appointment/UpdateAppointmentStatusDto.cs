using BookADoc.Api.Models;
using System.Text.Json.Serialization;

namespace BookADoc.Api.DTOs.Appointment;

public class UpdateAppointmentStatusDto
{
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public AppointmentStatus Status {get;set;}
}