using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Pages.Reports;

public class TopProductRow { public string Name { get; set; } = ""; public int Quantity { get; set; } public decimal Revenue { get; set; } }
public class IndexModel(ApplicationDbContext db) : PageModel
{
	public decimal MonthRevenue { get; set; }
	public int MonthSales { get; set; }
	public int LowStock { get; set; }
	public int ActiveProducts { get; set; }
	public List<TopProductRow> TopProducts { get; set; } = [];
	public async Task OnGetAsync()
	{
		var start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
		var month = db.Sales.Where(s => s.Status == SaleStatus.Concluida && s.Data >= start);
		MonthSales = await month.CountAsync();
		MonthRevenue = await month.SumAsync(s => (decimal?)s.ValorTotal) ?? 0;
		LowStock = await db.Products.CountAsync(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo);
		ActiveProducts = await db.Products.CountAsync(p => p.Ativo);
		TopProducts = await db.SaleItems.Where(i => i.Sale!.Status == SaleStatus.Concluida)
			.GroupBy(i => i.Product!.Nome)
			.Select(g => new TopProductRow { Name = g.Key, Quantity = g.Sum(x => x.Quantidade), Revenue = g.Sum(x => x.Subtotal) })
			.OrderByDescending(x => x.Quantity).Take(10).ToListAsync();
	}
}