using BookADoc.Api.Services;
using BookADoc.Api.Services.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookADoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ReportController : ControllerBase
{
  private readonly ReportService _reportService;

  public ReportController(ReportService reportService)
  {
    _reportService = reportService;
  }

  [HttpGet("appointments")]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> GetAppointmentsReport()
  {
    var result = await _reportService.GetAppointmentReport(); 
    return Ok(result);
  }

  [HttpGet("appointments/pdf")]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> GetAppointmentsPdf()
  {
    var data = await _reportService.GetAppointmentReport(); 
    var pdfBytes = AppointmentReportPdf.Generate(data); 
    return File(pdfBytes, "application/pdf", "appointments-report.pdf");
  }
}