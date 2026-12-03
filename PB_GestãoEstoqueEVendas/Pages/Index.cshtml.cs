using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;

namespace PB_GestãoEstoqueEVendas.Pages;

public class IndexModel(ApplicationDbContext db) : PageModel
{
	public int TotalProducts { get; set; }
	public int TotalSales { get; set; }
	public decimal Revenue { get; set; }
	public int LowStock { get; set; }
	public List<Models.Product> LowStockProducts { get; set; } = [];

	public async Task OnGetAsync()
	{
		if (User.Identity?.IsAuthenticated != true) return;
		TotalProducts = await db.Products.CountAsync(p => p.Ativo);
		TotalSales = await db.Sales.CountAsync(s => s.Status == Models.SaleStatus.Concluida);
		Revenue = await db.Sales.Where(s => s.Status == Models.SaleStatus.Concluida).SumAsync(s => (decimal?)s.ValorTotal) ?? 0;
		LowStockProducts = await db.Products.Where(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo)
			.OrderBy(p => p.QuantidadeEstoque).Take(8).ToListAsync();
		LowStock = await db.Products.CountAsync(p => p.Ativo && p.QuantidadeEstoque <= p.EstoqueMinimo);
	}
}