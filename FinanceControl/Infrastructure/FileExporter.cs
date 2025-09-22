using System.Text;
using System.Text.Json;
using FinanceControl.Domain;

namespace FinanceControl.Infrastructure;

public static class FileExporter
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public static async Task ExportExpensesToJsonAsync(IEnumerable<Expense> expenses, string path)
    {
        var json = JsonSerializer.Serialize(expenses.Select(e => new {
            e.Id,
            e.Date,
            e.Amount,
            e.Description,
            Category = e.Category?.Name,
            e.CategoryId
        }), _jsonOptions);
        await File.WriteAllTextAsync(path, json, Encoding.UTF8);
    }

    public static async Task<List<Expense>> ImportExpensesFromJsonAsync(string path)
    {
        var text = await File.ReadAllTextAsync(path, Encoding.UTF8);
        var raw = JsonSerializer.Deserialize<List<Expense>>(text) ?? new();
        return raw;
    }

    public static async Task ExportSummaryToTxtAsync(IEnumerable<Expense> expenses, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("RELATÓRIO DE DESPESAS");
        sb.AppendLine($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}");
        sb.AppendLine("---------------------------------------");
        foreach (var e in expenses)
            sb.AppendLine($"{e.Date:dd/MM/yyyy} | R$ {e.Amount,10:0.00} | {e.Description}");

        var total = expenses.Sum(e => e.Amount);
        sb.AppendLine("---------------------------------------");
        sb.AppendLine($"TOTAL: R$ {total:0.00}");

        await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
    }
}
