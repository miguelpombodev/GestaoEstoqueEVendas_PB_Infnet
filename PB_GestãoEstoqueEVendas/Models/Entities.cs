using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PB_GestãoEstoqueEVendas.Models;

public class ApplicationUser : IdentityUser
{
	[MaxLength(120)] public string NomeCompleto { get; set; } = "";
}

public class Category
{
	public int Id { get; set; }

	[Required, MaxLength(80)] public string Nome { get; set; } = "";

	[MaxLength(250)] public string? Descricao { get; set; }

	public ICollection<Product> Produtos { get; set; } = new List<Product>();
}

public class Supplier
{
	public int Id { get; set; }

	[Required, MaxLength(120)] public string Nome { get; set; } = "";

	[MaxLength(30)] public string? Documento { get; set; }

	[EmailAddress, MaxLength(120)] public string? Email { get; set; }

	[MaxLength(30)] public string? Telefone { get; set; }

	[MaxLength(200)] public string? Endereco { get; set; }

	public ICollection<Product> Produtos { get; set; } = new List<Product>();
}

public class Product
{
	public int Id { get; set; }

	[Required, MaxLength(120)] public string Nome { get; set; } = "";

	[Required, MaxLength(40)] public string Codigo { get; set; } = "";

	[MaxLength(500)] public string? Descricao { get; set; }

	[Range(0.01, 999999999)] public decimal Preco { get; set; }

	[Range(0, 1000000)] public int EstoqueMinimo { get; set; } = 5;

	public int QuantidadeEstoque { get; set; }

	public int CategoryId { get; set; }

	public Category? Category { get; set; }

	public int? SupplierId { get; set; }

	public Supplier? Supplier { get; set; }

	public bool Ativo { get; set; } = true;
}

public enum MovementType
{
	Entrada = 1,

	Saida = 2,

	Ajuste = 3
}

public class StockMovement
{
	public int Id { get; set; }

	public int ProductId { get; set; }

	public Product? Product { get; set; }

	public string? UserId { get; set; }

	public ApplicationUser? User { get; set; }

	public MovementType Tipo { get; set; }

	public int Quantidade { get; set; }

	public DateTime Data { get; set; } = DateTime.UtcNow;

	[MaxLength(250)] public string? Observacao { get; set; }
}

public enum SaleStatus
{
	Concluida = 1,

	Cancelada = 2
}

public class Sale
{
	public int Id { get; set; }

	public DateTime Data { get; set; } = DateTime.UtcNow;

	public decimal ValorTotal { get; set; }

	public SaleStatus Status { get; set; } = SaleStatus.Concluida;

	public string? UserId { get; set; }

	public ApplicationUser? User { get; set; }

	public ICollection<SaleItem> Itens { get; set; } = new List<SaleItem>();
	
	public DateTime? DataCancelamento { get; set; }

	public string? MotivoCancelamento { get; set; }
}

public class SaleItem
{
	public int Id { get; set; }

	public int SaleId { get; set; }

	public Sale? Sale { get; set; }

	public int ProductId { get; set; }

	public Product? Product { get; set; }

	public int Quantidade { get; set; }

	public decimal PrecoUnitario { get; set; }

	public decimal Subtotal { get; set; }
}
