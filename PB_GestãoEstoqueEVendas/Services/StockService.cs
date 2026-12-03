using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Services;

public class StockService(ApplicationDbContext db)
{
	public async Task RegisterAsync(
		int productId,
		int quantity,
		MovementType type,
		string? userId,
		string? note)
	{
		if (quantity <= 0) throw new InvalidOperationException("A quantidade deve ser maior que zero.");

		var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.Ativo) ??
		              throw new InvalidOperationException("Produto não encontrado.");

		if (type == MovementType.Saida && product.QuantidadeEstoque < quantity)
			throw new InvalidOperationException("Não há estoque suficiente para esta saída.");

		if (type == MovementType.Entrada) product.QuantidadeEstoque += quantity;
		else if (type == MovementType.Saida) product.QuantidadeEstoque -= quantity;
		else throw new InvalidOperationException("Tipo de movimentação inválido.");

		db.StockMovements.Add(new StockMovement
		{
			ProductId = productId,
			Quantidade = quantity,
			Tipo = type,
			UserId = userId,
			Observacao = note,
			Data = DateTime.UtcNow
		});

		await db.SaveChangesAsync();
	}

	public async Task<List<StockMovement>> ConsultarHistoricoAsync(
		int? productId,
		MovementType? tipo,
		DateTime? dataInicial,
		DateTime? dataFinal)
	{
		if (dataInicial.HasValue &&
		    dataFinal.HasValue &&
		    dataInicial.Value.Date > dataFinal.Value.Date)
		{
			throw new InvalidOperationException(
				"A data inicial não pode ser posterior à data final.");
		}

		var query = db.StockMovements
			.Include(m => m.Product)
			.Include(m => m.User)
			.AsQueryable();

		if (productId.HasValue)
		{
			query = query.Where(m => m.ProductId == productId.Value);
		}

		if (tipo.HasValue)
		{
			query = query.Where(m => m.Tipo == tipo.Value);
		}

		if (dataInicial.HasValue)
		{
			var inicio = dataInicial.Value.Date;

			query = query.Where(m => m.Data >= inicio);
		}

		if (dataFinal.HasValue)
		{
			var fimExclusivo = dataFinal.Value.Date.AddDays(1);

			query = query.Where(m => m.Data < fimExclusivo);
		}

		return await query
			.OrderByDescending(m => m.Data)
			.ToListAsync();
	}
}
