using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Interfaces;
using System.Globalization;

public class HistoryPdfRepository : IHistoryPdfRepository
{
    private readonly IDiseaseService _diseaseService;

    public HistoryPdfRepository(IDiseaseService diseaseService)
    {
        _diseaseService = diseaseService;
    }

    public async Task<byte[]> GeneratePdfAsync(HistoryEntryDTO entry)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                // ================= HEADER =================
                page.Header().Column(col =>
                {
                    col.Item()
                        .AlignCenter()
                        .Width(70)
                        .Height(70)
                        .Image("wwwroot/images/doctor-consultation.png")
                        .FitArea();

                    col.Item()
                        .AlignCenter()
                        .Text("SymCheck")
                        .FontSize(28)
                        .Bold()
                        .FontColor("#0054e9");
                });

                // ================= CONTENT =================
                page.Content().PaddingVertical(20).Column(col =>
                {
                    // DATE
                    col.Item()
                        .Text("📅 Date")
                        .FontSize(16)
                        .Bold()
                        .FontColor("#0054e9");

                    col.Item()
                        .PaddingBottom(10)
                        .Text(entry.Timestamp.ToString(
                            "MMMM dd, yyyy - HH:mm",
                            CultureInfo.InvariantCulture));

                    // SYMPTOMS
                    col.Item()
                        .Text("🩺 Symptoms")
                        .FontSize(16)
                        .Bold()
                        .FontColor("#0054e9");

                    col.Item()
                        .PaddingBottom(10)
                        .Text(entry.Symptoms != null && entry.Symptoms.Any()
                            ? string.Join(", ", entry.Symptoms)
                            : "No symptoms listed.");

                    // PREDICTIONS
                    col.Item()
                        .Text("📊 Predictions")
                        .FontSize(16)
                        .Bold()
                        .FontColor("#0054e9");

                    if (entry.Predictions != null && entry.Predictions.Any())
                    {
                        foreach (var pred in entry.Predictions)
                        {
                            // 🔥 FETCH DETAILS FROM JSON VIA SERVICE
                            var details = _diseaseService
                                .GetDiseaseDetailsAsync(pred.Disease)
                                .GetAwaiter()
                                .GetResult();

                            col.Item()
                                .PaddingTop(10)
                                .Text($"{pred.Disease} ({pred.Confidence:0.##}%)")
                                .Bold()
                                .FontColor("#0054e9");

                            if (details != null)
                            {
                                col.Item()
                                    .PaddingTop(5)
                                    .Text("Description:")
                                    .Bold();

                                col.Item()
                                    .Text(details.Description ?? "No description available.");

                                col.Item()
                                    .PaddingTop(5)
                                    .Text("⚠️ Precautions:")
                                    .Bold();

                                col.Item()
                                    .Text(details.Precautions != null && details.Precautions.Any()
                                        ? string.Join(", ", details.Precautions)
                                        : "None");
                            }

                            // MATCHED / MISSING SYMPTOMS
                            col.Item().PaddingTop(6).Text(text =>
                            {
                                text.Span("🔍 Matched Symptoms: ").Bold();

                                text.Span(
                                    pred.Explanation?.MatchedSymptoms != null &&
                                    pred.Explanation.MatchedSymptoms.Any()
                                        ? string.Join(", ", pred.Explanation.MatchedSymptoms)
                                        : "None"
                                );
                            });

                            col.Item().PaddingTop(4).Text(text =>
                            {
                                text.Span("❓ Missing Symptoms: ").Bold();

                                text.Span(
                                    pred.Explanation?.MissingSymptoms != null &&
                                    pred.Explanation.MissingSymptoms.Any()
                                        ? string.Join(", ", pred.Explanation.MissingSymptoms)
                                        : "None"
                                );
                            });

                            col.Item().PaddingBottom(12);
                        }
                    }
                    else
                    {
                        col.Item().Text("No predictions available.");
                    }
                });

                // ================= FOOTER =================
                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("Generated by SymCheck • ");
                        text.Span(DateTime.Now.ToString("g"))
                            .FontColor(Colors.Grey.Darken1);
                    });
            });
        });

        return document.GeneratePdf();
    }
}