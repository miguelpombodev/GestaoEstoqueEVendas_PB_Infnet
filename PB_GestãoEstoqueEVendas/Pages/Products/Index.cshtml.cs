using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Pages.Products;

public class ProductInput
{
    public string Nome { get; set; } = "";

    public string Codigo { get; set; } = "";

    public string? Descricao { get; set; }

    public decimal Preco { get; set; }

    public int QuantidadeEstoque { get; set; }

    public int EstoqueMinimo { get; set; } = 5;

    public int CategoryId { get; set; }

    public int? SupplierId { get; set; }
}

public class IndexModel(ApplicationDbContext db) : PageModel
{
    [BindProperty]
    public ProductInput Input { get; set; } = new();

    public List<Product> Products { get; set; } = [];

    public SelectList CategoryOptions { get; set; } = default!;

    public SelectList SupplierOptions { get; set; } = default!;

    public string? Message { get; set; }

    public string? Error { get; set; }

    public async Task OnGetAsync()
    {
        Message = TempData["Message"] as string;
        Error = TempData["Error"] as string;

        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Products = await db.Products
            .Include(p => p.Category)
            .Where(p => p.Ativo)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        CategoryOptions = new SelectList(
            await db.Categories.OrderBy(c => c.Nome).ToListAsync(),
            "Id",
            "Nome"
        );

        SupplierOptions = new SelectList(
            await db.Suppliers.OrderBy(s => s.Nome).ToListAsync(),
            "Id",
            "Nome"
        );
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        // Normaliza os campos de texto.
        Input.Nome = Input.Nome?.Trim() ?? "";
        Input.Codigo = Input.Codigo?.Trim() ?? "";

        // Validação dos campos obrigatórios.
        if (string.IsNullOrWhiteSpace(Input.Nome) ||
            string.IsNullOrWhiteSpace(Input.Codigo))
        {
            Error = "Informe o nome e o código do produto.";
            await LoadAsync();
            return Page();
        }

        if (Input.Preco <= 0)
        {
            Error = "O preço de venda deve ser maior que zero.";
            await LoadAsync();
            return Page();
        }

        if (Input.QuantidadeEstoque < 0)
        {
            Error = "A quantidade inicial não pode ser negativa.";
            await LoadAsync();
            return Page();
        }

        if (Input.EstoqueMinimo < 0)
        {
            Error = "O estoque mínimo não pode ser negativo.";
            await LoadAsync();
            return Page();
        }

        // Verifica se a categoria existe.
        bool categoriaExiste = await db.Categories
            .AnyAsync(c => c.Id == Input.CategoryId);

        if (!categoriaExiste)
        {
            Error = "Selecione uma categoria válida.";
            await LoadAsync();
            return Page();
        }

        // Verifica se o nome já está cadastrado.
        // A comparação ignora diferenças entre maiúsculas e minúsculas.
        string nomeNormalizado = Input.Nome.ToLower();

        bool nomeDuplicado = await db.Products
            .AnyAsync(p => p.Nome.ToLower() == nomeNormalizado);

        if (nomeDuplicado)
        {
            Error = "Já existe um produto cadastrado com este nome.";
            await LoadAsync();
            return Page();
        }

        // Verifica se o SKU já está cadastrado.
        string codigoNormalizado = Input.Codigo.ToLower();

        bool codigoDuplicado = await db.Products
            .AnyAsync(p => p.Codigo.ToLower() == codigoNormalizado);

        if (codigoDuplicado)
        {
            Error = "Já existe um produto cadastrado com este código / SKU.";
            await LoadAsync();
            return Page();
        }

        // Cria o produto com a quantidade inicial informada.
        var product = new Product
        {
            Nome = Input.Nome,
            Codigo = Input.Codigo,
            Descricao = Input.Descricao?.Trim(),
            Preco = Input.Preco,
            QuantidadeEstoque = Input.QuantidadeEstoque,
            EstoqueMinimo = Input.EstoqueMinimo,
            CategoryId = Input.CategoryId,
            SupplierId = Input.SupplierId,
            Ativo = true
        };

        // Regista o produto e a movimentação inicial na mesma transação.
        await using var transaction = await db.Database.BeginTransactionAsync();

        try
        {
            db.Products.Add(product);

            await db.SaveChangesAsync();

            // Se existir estoque inicial, regista uma entrada no histórico.
            if (Input.QuantidadeEstoque > 0)
            {
                db.StockMovements.Add(new StockMovement
                {
                    ProductId = product.Id,
                    UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    Tipo = MovementType.Entrada,
                    Quantidade = Input.QuantidadeEstoque,
                    Data = DateTime.UtcNow,
                    Observacao = "Registro do estoque inicial do produto."
                });

                await db.SaveChangesAsync();
            }

            await transaction.CommitAsync();

            TempData["Message"] = "Produto cadastrado com sucesso.";
        }
        catch
        {
            await transaction.RollbackAsync();

            Error = "Ocorreu um erro ao cadastrar o produto.";
            await LoadAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);

        if (product is not null)
        {
            product.Ativo = false;

            await db.SaveChangesAsync();

            TempData["Message"] = "Produto inativado com sucesso.";
        }
        else
        {
            TempData["Error"] = "Produto não encontrado.";
        }

        return RedirectToPage();
    }
}