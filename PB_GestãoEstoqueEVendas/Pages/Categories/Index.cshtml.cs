using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Pages.Categories;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    [BindProperty]
    public int? CategoriaId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(80, ErrorMessage = "O nome deve ter no máximo 80 caracteres.")]
    public string Nome { get; set; } = "";

    [BindProperty]
    public string? Descricao { get; set; }

    public List<Category> Items { get; set; } = [];

    public string? Message { get; set; }

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        Message = TempData["Message"] as string;
        ErrorMessage = TempData["ErrorMessage"] as string;

        await LoadAsync();
    }

    // Carrega as categorias e seus produtos relacionados.
    private async Task LoadAsync()
    {
        Items = await db.Categories
            .Include(c => c.Produtos)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    // Abre o formulário preenchido para edição.
    public async Task<IActionResult> OnGetEditarAsync(int id)
    {
        var categoria = await db.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null)
        {
            TempData["ErrorMessage"] = "Categoria não encontrada.";
            return RedirectToPage();
        }

        CategoriaId = categoria.Id;
        Nome = categoria.Nome;
        Descricao = categoria.Descricao;

        await LoadAsync();

        return Page();
    }

    // Cadastra uma nova categoria ou atualiza uma existente.
    public async Task<IActionResult> OnPostSalvarAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Nome))
        {
            ModelState.AddModelError(nameof(Nome), "O nome da categoria é obrigatório.");
            await LoadAsync();
            return Page();
        }

        if (CategoriaId.HasValue)
        {
            var categoria = await db.Categories
                .FirstOrDefaultAsync(c => c.Id == CategoriaId.Value);

            if (categoria == null)
            {
                TempData["ErrorMessage"] = "Categoria não encontrada.";
                return RedirectToPage();
            }

            categoria.Nome = Nome.Trim();
            categoria.Descricao = Descricao?.Trim();

            await db.SaveChangesAsync();

            TempData["Message"] = "Categoria atualizada com sucesso.";
        }
        else
        {
            db.Categories.Add(new Category
            {
                Nome = Nome.Trim(),
                Descricao = Descricao?.Trim()
            });

            await db.SaveChangesAsync();

            TempData["Message"] = "Categoria cadastrada com sucesso.";
        }

        return RedirectToPage();
    }

    // Exclui uma categoria somente se ela não possuir produtos vinculados.
    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        var categoria = await db.Categories
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null)
        {
            TempData["ErrorMessage"] = "Categoria não encontrada.";
            return RedirectToPage();
        }

        if (categoria.Produtos.Any())
        {
            TempData["ErrorMessage"] =
                "Não é possível excluir esta categoria porque existem produtos vinculados a ela. " +
                "Altere a categoria desses produtos antes de tentar excluí-la.";

            return RedirectToPage();
        }

        db.Categories.Remove(categoria);
        await db.SaveChangesAsync();

        TempData["Message"] = "Categoria excluída com sucesso.";

        return RedirectToPage();
    }
}