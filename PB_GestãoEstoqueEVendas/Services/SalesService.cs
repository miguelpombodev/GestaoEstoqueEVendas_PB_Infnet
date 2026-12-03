using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Services;

public record SaleLine(int ProductId, int Quantity);

public class SalesService(ApplicationDbContext db)
{
	public async Task<int> CreateAsync(IEnumerable<SaleLine> lines, string? userId)
	{
		var grouped = lines.Where(x => x.Quantity > 0)
			.GroupBy(x => x.ProductId)
			.Select(g => new SaleLine(g.Key, g.Sum(x => x.Quantity))).ToList();

		if (grouped.Count == 0) throw new InvalidOperationException("Adicione pelo menos um produto à venda.");

		await using var tx = await db.Database.BeginTransactionAsync();
		var sale = new Sale { UserId = userId, Data = DateTime.UtcNow };

		foreach (var line in grouped)
		{
			var product = await db.Products.FirstOrDefaultAsync(p => p.Id == line.ProductId && p.Ativo);

			if (product is null)
				throw new InvalidOperationException("Um dos produtos não foi encontrado ou está inativo.");

			if (product.QuantidadeEstoque < line.Quantity)
				throw new InvalidOperationException(
					$"Estoque insuficiente para {product.Nome}. Disponível: {product.QuantidadeEstoque}.");

			product.QuantidadeEstoque -= line.Quantity;
			var subtotal = product.Preco * line.Quantity;

			sale.Itens.Add(new SaleItem
			{
				ProductId = product.Id,
				Quantidade = line.Quantity,
				PrecoUnitario = product.Preco,
				Subtotal = subtotal
			});

			db.StockMovements.Add(new StockMovement
			{
				ProductId = product.Id,
				UserId = userId,
				Tipo = MovementType.Saida,
				Quantidade = line.Quantity,
				Data = DateTime.UtcNow,
				Observacao = "Saída automática por venda"
			});

			sale.ValorTotal += subtotal;
		}

		db.Sales.Add(sale);
		await db.SaveChangesAsync();
		await tx.CommitAsync();

		return sale.Id;
	}

	public async Task CancelAsync(
		int saleId,
		string motivo,
		string? userId)
	{
		if (string.IsNullOrWhiteSpace(motivo))
			throw new InvalidOperationException(
				"O motivo do cancelamento é obrigatório.");

		if (motivo.Trim().Length > 250)
			throw new InvalidOperationException(
				"O motivo deve ter no máximo 250 caracteres.");

		await using var tx = await db.Database.BeginTransactionAsync();

		var sale = await db.Sales
			.Include(s => s.Itens)
			.FirstOrDefaultAsync(s => s.Id == saleId);

		if (sale is null)
			throw new InvalidOperationException("Venda não encontrada.");

		if (sale.Status != SaleStatus.Concluida)
			throw new InvalidOperationException(
				"Esta venda não pode ser cancelada.");

		var dataCancelamento = DateTime.UtcNow;

		foreach (var item in sale.Itens)
		{
			var product = await db.Products
				.FirstOrDefaultAsync(p => p.Id == item.ProductId);

			if (product is null)
				throw new InvalidOperationException(
					$"Produto {item.ProductId} não encontrado.");

			product.QuantidadeEstoque += item.Quantidade;

			db.StockMovements.Add(new StockMovement
			{
				ProductId = product.Id,
				UserId = userId,
				Tipo = MovementType.Entrada,
				Quantidade = item.Quantidade,
				Data = dataCancelamento,
				Observacao = $"Devolução da venda #{sale.Id}. Motivo: {motivo.Trim()}"
			});
		}

		sale.Status = SaleStatus.Cancelada;
		sale.DataCancelamento = dataCancelamento;
		sale.MotivoCancelamento = motivo.Trim();

		await db.SaveChangesAsync();
		await tx.CommitAsync();
	}
}
