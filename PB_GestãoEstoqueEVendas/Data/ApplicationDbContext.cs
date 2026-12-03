using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Data;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
	: IdentityDbContext<ApplicationUser>(options)
{
	public DbSet<Category> Categories => Set<Category>();

	public DbSet<Supplier> Suppliers => Set<Supplier>();

	public DbSet<Product> Products => Set<Product>();

	public DbSet<StockMovement> StockMovements => Set<StockMovement>();

	public DbSet<Sale> Sales => Set<Sale>();

	public DbSet<SaleItem> SaleItems => Set<SaleItem>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.Entity<Product>().HasIndex(p => p.Codigo).IsUnique();
		builder.Entity<Product>().Property(p => p.Preco).HasPrecision(12, 2);
		builder.Entity<Sale>().Property(s => s.ValorTotal).HasPrecision(12, 2);
		builder.Entity<SaleItem>().Property(i => i.PrecoUnitario).HasPrecision(12, 2);
		builder.Entity<SaleItem>().Property(i => i.Subtotal).HasPrecision(12, 2);

		builder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Produtos)
			.HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);

		builder.Entity<Product>().HasOne(p => p.Supplier).WithMany(s => s.Produtos)
			.HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.SetNull);

		builder.Entity<SaleItem>().HasOne(i => i.Product).WithMany()
			.HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
	}
}
