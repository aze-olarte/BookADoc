using BookADoc.Api.DTOs.Report;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BookADoc.Api.Services.Report;

public class AppointmentReportPdf
{
  public static byte[] Generate(AppointmentReportDto data)
  {
    return Document.Create(container =>
    {
      container.Page(page =>
      {
        page.Size(PageSizes.A4);
        page.Margin(20);
        page.Content().Column(col =>
        {
          col.Spacing(10);

          // ===== HEADER =====
          col.Item().Text("Appointments Report")
      .Bold().FontSize(18);

          col.Item().Text($"Generated: {DateTime.UtcNow:MMM dd, yyyy hh:mm tt}");

          // ===== SUMMARY =====
          col.Item().PaddingTop(10).Text("Summary").Bold().FontSize(14);

          col.Item().Text($"Total Appointments: {data.TotalAppointments}");

          // ===== STATUS BREAKDOWN =====
          col.Item().PaddingTop(5).Text("By Status").Bold();

          foreach (var status in data.ByStatus)
          {
            col.Item().Text($"{status.Key}: {status.Value}");
          }

          // ===== SPECIALIZATION BREAKDOWN =====
          col.Item().PaddingTop(5).Text("By Specialization").Bold();

          foreach (var spec in data.BySpecialization)
          {
            col.Item().Text($"{spec.Specialization}: {spec.Count}");
          }

          // ===== TABLE =====
          col.Item().PaddingTop(15).Text("Appointments").Bold().FontSize(14);

          col.Item().Table(table =>
  {
              table.ColumnsDefinition(columns =>
      {
                  columns.RelativeColumn();
                  columns.RelativeColumn();
                  columns.RelativeColumn();
                  columns.RelativeColumn();
                  columns.RelativeColumn();
                });

    // Header
              table.Header(header =>
      {
                  header.Cell().Element(CellStyle).Text("Patient").Bold();
                  header.Cell().Element(CellStyle).Text("Doctor").Bold();
                  header.Cell().Element(CellStyle).Text("Specialization").Bold();
                  header.Cell().Element(CellStyle).Text("Date").Bold();
                  header.Cell().Element(CellStyle).Text("Status").Bold();
                });

    // Rows
              foreach (var appt in data.Appointments)
              {
                table.Cell().Element(CellStyle).Text(appt.PatientName);
                table.Cell().Element(CellStyle).Text(appt.DoctorName);
                table.Cell().Element(CellStyle).Text(appt.Specialization);
                table.Cell().Element(CellStyle).Text(appt.Date.ToString("MMM dd, yyyy"));
                table.Cell().Element(CellStyle).Text(appt.Status.ToString());
              }

              static IContainer CellStyle(IContainer container)
              {
                return container
            .Padding(5)
            .BorderBottom(1);
              }
            });
        });
      });
    }).GeneratePdf();
  }
}