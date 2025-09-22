using FinanceControl.Infrastructure;
using FinanceControl.Services;
using FinanceControl.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// garantir criação/migração do banco
using (var db = new AppDbContext())
{
    // cria o banco e aplica schema se ainda não existe
    db.Database.EnsureCreated();
}

var dbContext = new AppDbContext();
var categorySvc = new CategoryService(dbContext);
var expenseSvc = new ExpenseService(dbContext);

int option;
do
{
    Console.WriteLine("==== FINANCE CONTROL ====");
    Console.WriteLine("1) Listar categorias");
    Console.WriteLine("2) Nova categoria");
    Console.WriteLine("3) Editar categoria");
    Console.WriteLine("4) Excluir categoria");
    Console.WriteLine("5) Listar despesas");
    Console.WriteLine("6) Nova despesa");
    Console.WriteLine("7) Editar despesa");
    Console.WriteLine("8) Excluir despesa");
    Console.WriteLine("9) Exportar despesas (JSON)");
    Console.WriteLine("10) Exportar resumo (TXT)");
    Console.WriteLine("0) Sair");
    Console.Write("Opção: ");

    int.TryParse(Console.ReadLine(), out option);
    Console.WriteLine();

    switch (option)
    {
        case 1:
            await ListCategories();
            break;
        case 2:
            await CreateCategory();
            break;
        case 3:
            await UpdateCategory();
            break;
        case 4:
            await DeleteCategory();
            break;
        case 5:
            await ListExpenses();
            break;
        case 6:
            await CreateExpense();
            break;
        case 7:
            await UpdateExpense();
            break;
        case 8:
            await DeleteExpense();
            break;
        case 9:
            await ExportJson();
            break;
        case 10:
            await ExportTxt();
            break;
        case 0:
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    Console.WriteLine();
} while (option != 0);


async Task ListCategories()
{
    var list = await categorySvc.GetAllAsync();
    Console.WriteLine("CATEGORIAS:");
    foreach (var c in list)
        Console.WriteLine($"{c.Id} - {c.Name} {(string.IsNullOrWhiteSpace(c.Description) ? "" : "- " + c.Description)}");
}

async Task CreateCategory()
{
    Console.Write("Nome: ");
    var name = Console.ReadLine() ?? "";
    Console.Write("Descrição (opcional): ");
    var desc = Console.ReadLine();

    var c = await categorySvc.CreateAsync(new Category { Name = name, Description = desc });
    Console.WriteLine($"Criada com Id {c.Id}.");
}

async Task UpdateCategory()
{
    Console.Write("Id da categoria: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;
    var c = await categorySvc.GetByIdAsync(id);
    if (c is null) { Console.WriteLine("Não encontrada."); return; }

    Console.Write($"Novo nome ({c.Name}): ");
    var name = Console.ReadLine();
    Console.Write($"Nova descrição ({c.Description}): ");
    var desc = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(name)) c.Name = name;
    c.Description = desc;

    Console.WriteLine(await categorySvc.UpdateAsync(c) ? "Atualizada." : "Falha ao atualizar.");
}

async Task DeleteCategory()
{
    Console.Write("Id: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;
    Console.WriteLine(await categorySvc.DeleteAsync(id) ? "Excluída." : "Falha ao excluir.");
}

async Task ListExpenses()
{
    var list = await expenseSvc.GetAllAsync();
    Console.WriteLine("DESPESAS:");
    foreach (var e in list)
        Console.WriteLine($"{e.Id} | {e.Date:dd/MM/yyyy} | R$ {e.Amount:0.00} | {e.Description} | Cat: {e.Category?.Name}");
    Console.WriteLine($"TOTAL: R$ {list.Sum(x => x.Amount):0.00}");
}

async Task CreateExpense()
{
    Console.Write("Data (dd/mm/aaaa): ");
    var date = DateTime.TryParse(Console.ReadLine(), out var d) ? d : DateTime.Today;

    Console.Write("Valor (ex: 123,45): ");
    var parsed = decimal.TryParse(Console.ReadLine(), out var amount);
    if (!parsed) { Console.WriteLine("Valor inválido."); return; }

    Console.Write("Descrição: ");
    var desc = Console.ReadLine() ?? "";

    Console.Write("Id da categoria: ");
    if (!int.TryParse(Console.ReadLine(), out var catId)) { Console.WriteLine("Categoria inválida."); return; }

    var e = await expenseSvc.CreateAsync(new Expense
    {
        Date = date,
        Amount = amount,
        Description = desc,
        CategoryId = catId
    });
    Console.WriteLine($"Despesa criada com Id {e.Id}.");
}

async Task UpdateExpense()
{
    Console.Write("Id da despesa: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;
    var e = await expenseSvc.GetByIdAsync(id);
    if (e is null) { Console.WriteLine("Não encontrada."); return; }

    Console.Write($"Nova data ({e.Date:dd/MM/yyyy}): ");
    if (DateTime.TryParse(Console.ReadLine(), out var nd)) e.Date = nd;

    Console.Write($"Novo valor ({e.Amount:0.00}): ");
    if (decimal.TryParse(Console.ReadLine(), out var na)) e.Amount = na;

    Console.Write($"Nova descrição ({e.Description}): ");
    var nds = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(nds)) e.Description = nds;

    Console.Write($"Nova categoria Id ({e.CategoryId}): ");
    if (int.TryParse(Console.ReadLine(), out var nc)) e.CategoryId = nc;

    Console.WriteLine(await expenseSvc.UpdateAsync(e) ? "Atualizada." : "Falha ao atualizar.");
}

async Task DeleteExpense()
{
    Console.Write("Id: ");
    if (!int.TryParse(Console.ReadLine(), out var id)) return;
    Console.WriteLine(await expenseSvc.DeleteAsync(id) ? "Excluída." : "Falha ao excluir.");
}

async Task ExportJson()
{
    var list = await expenseSvc.GetAllAsync();
    var path = Path.Combine(AppContext.BaseDirectory, "Files", "despesas.json");
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    await FileExporter.ExportExpensesToJsonAsync(list, path);
    Console.WriteLine($"Exportado para {path}");
}

async Task ExportTxt()
{
    var list = await expenseSvc.GetAllAsync();
    var path = Path.Combine(AppContext.BaseDirectory, "Files", "resumo.txt");
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    await FileExporter.ExportSummaryToTxtAsync(list, path);
    Console.WriteLine($"Resumo TXT gerado em {path}");
}
