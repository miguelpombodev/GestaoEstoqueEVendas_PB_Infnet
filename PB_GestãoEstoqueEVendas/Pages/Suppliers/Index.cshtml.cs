using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Pages.Suppliers;

public class SupplierInput
{
	[Required(ErrorMessage = "O nome do fornecedor é obrigatório.")]
	[StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
	public string Nome { get; set; } = "";

	public string? Documento { get; set; }

	[EmailAddress(ErrorMessage = "Informe um endereço de e-mail válido.")]
	public string? Email { get; set; }

	public string? Telefone { get; set; }

	public string? Endereco { get; set; }
}

public class IndexModel(ApplicationDbContext db) : PageModel
{
	[BindProperty] public int? FornecedorId { get; set; }

	[BindProperty] public SupplierInput Input { get; set; } = new();

	public List<Supplier> Items { get; set; } = [];

	public string? Message { get; set; }

	public string? ErrorMessage { get; set; }

	public async Task OnGetAsync()
	{
		Message = TempData["Message"] as string;
		ErrorMessage = TempData["ErrorMessage"] as string;

		await LoadAsync();
	}


	private async Task LoadAsync()
	{
		Items = await db.Suppliers
			.OrderBy(s => s.Nome)
			.ToListAsync();
	}


	public async Task<IActionResult> OnGetEditarAsync(int id)
	{
		var fornecedor = await db.Suppliers
			.FirstOrDefaultAsync(s => s.Id == id);

		if (fornecedor == null)
		{
			TempData["ErrorMessage"] = "Fornecedor não encontrado.";

			return RedirectToPage();
		}

		FornecedorId = fornecedor.Id;

		Input = new SupplierInput
		{
			Nome = fornecedor.Nome,
			Documento = fornecedor.Documento,
			Email = fornecedor.Email,
			Telefone = fornecedor.Telefone,
			Endereco = fornecedor.Endereco
		};

		await LoadAsync();

		return Page();
	}


	public async Task<IActionResult> OnPostSalvarAsync()
	{
		if (!ModelState.IsValid)
		{
			await LoadAsync();

			return Page();
		}

		if (FornecedorId.HasValue)
		{
			var fornecedor = await db.Suppliers
				.FirstOrDefaultAsync(s => s.Id == FornecedorId.Value);

			if (fornecedor == null)
			{
				TempData["ErrorMessage"] = "Fornecedor não encontrado.";

				return RedirectToPage();
			}

			fornecedor.Nome = Input.Nome.Trim();
			fornecedor.Documento = Input.Documento?.Trim();
			fornecedor.Email = Input.Email?.Trim();
			fornecedor.Telefone = Input.Telefone?.Trim();
			fornecedor.Endereco = Input.Endereco?.Trim();

			await db.SaveChangesAsync();

			TempData["Message"] = "Fornecedor atualizado com sucesso.";
		}
		else
		{
			db.Suppliers.Add(new Supplier
			{
				Nome = Input.Nome.Trim(),
				Documento = Input.Documento?.Trim(),
				Email = Input.Email?.Trim(),
				Telefone = Input.Telefone?.Trim(),
				Endereco = Input.Endereco?.Trim()
			});

			await db.SaveChangesAsync();

			TempData["Message"] = "Fornecedor cadastrado com sucesso.";
		}

		return RedirectToPage();
	}


	public async Task<IActionResult> OnPostExcluirAsync(int id)
	{
		var fornecedor = await db.Suppliers
			.FirstOrDefaultAsync(s => s.Id == id);

		if (fornecedor == null)
		{
			TempData["ErrorMessage"] = "Fornecedor não encontrado.";

			return RedirectToPage();
		}

		bool possuiProdutos = await db.Products
			.AnyAsync(p => p.SupplierId == id);

		if (possuiProdutos)
		{
			TempData["ErrorMessage"] =
				"Não é possível excluir este fornecedor porque existem produtos vinculados a ele. " +
				"Altere o fornecedor desses produtos antes de tentar excluí-lo.";

			return RedirectToPage();
		}

		db.Suppliers.Remove(fornecedor);

		await db.SaveChangesAsync();

		TempData["Message"] = "Fornecedor excluído com sucesso.";

		return RedirectToPage();
	}
}
