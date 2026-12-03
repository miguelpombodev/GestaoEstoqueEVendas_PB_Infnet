using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;
using PB_GestãoEstoqueEVendas.Services;
using System.Security.Claims;

namespace PB_GestãoEstoqueEVendas.Pages.Sales;

public class SaleLineInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class IndexModel(
    ApplicationDbContext db,
    SalesService sales,
    StockService stockService) : PageModel
{
    [BindProperty]
    public List<SaleLineInput> Lines { get; set; } = [];

    public List<Product> AvailableProducts { get; set; } = [];

    public List<Sale> Sales { get; set; } = [];
    
    public int TotalPedidos { get; set; }

    public int PedidosConcluidos { get; set; }

    public int PedidosCancelados { get; set; }

    public decimal ValorTotalConcluidas { get; set; }

    public string? Message { get; set; }

    public string? Error { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadAsync();
        return Page();
    }

    private async Task LoadAsync()
    {
        AvailableProducts = await db.Products
            .Where(p => p.Ativo && p.QuantidadeEstoque > 0)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        TotalPedidos = await db.Sales.CountAsync();

        PedidosConcluidos = await db.Sales
            .CountAsync(s => s.Status == SaleStatus.Concluida);

        PedidosCancelados = await db.Sales
            .CountAsync(s => s.Status == SaleStatus.Cancelada);

        ValorTotalConcluidas = await db.Sales
            .Where(s => s.Status == SaleStatus.Concluida)
            .SumAsync(s => (decimal?)s.ValorTotal) ?? 0m;

        Sales = await db.Sales
            .Include(s => s.Itens)
            .OrderByDescending(s => s.Data)
            .Take(50)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        try
        {
            if (Lines == null || Lines.Count == 0)
            {
                throw new InvalidOperationException(
                    "Adicione pelo menos um produto à venda.");
            }

            if (Lines.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
            {
                throw new InvalidOperationException(
                    "Selecione produtos e informe quantidades válidas.");
            }

            // Agrupa produtos repetidos em uma única linha.
            var saleLines = Lines
                .GroupBy(x => x.ProductId)
                .Select(g => new SaleLine(
                    g.Key,
                    g.Sum(x => x.Quantity)))
                .ToList();

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var saleId = await sales.CreateAsync(saleLines, userId);

            TempData["Message"] =
                $"Venda #{saleId} concluída com sucesso.";

            return RedirectToPage();
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            await LoadAsync();
            return Page();
        }
    }

    public async Task<IActionResult> OnPostCancelAsync(
        int id,
        string motivo)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new InvalidOperationException(
                    "Informe o motivo do cancelamento.");
            }

            if (motivo.Length > 250)
            {
                throw new InvalidOperationException(
                    "O motivo do cancelamento deve ter no máximo 250 caracteres.");
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            await sales.CancelAsync(id, motivo.Trim(), userId);

            TempData["Message"] =
                $"Venda #{id} cancelada. Os produtos foram devolvidos ao estoque.";

            return RedirectToPage();
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToPage();
        }
    }
}