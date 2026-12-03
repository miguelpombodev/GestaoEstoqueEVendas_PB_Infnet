using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PB_GestãoEstoqueEVendas.Data;
using PB_GestãoEstoqueEVendas.Models;
using PB_GestãoEstoqueEVendas.Services;

namespace PB_GestãoEstoqueEVendas.Pages.Stock
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly StockService _stockService;

        public IndexModel(ApplicationDbContext context, StockService service)
        {
            _db = context;
            _stockService = service;
        }

        public List<Product> Products { get; set; } = new();

        public List<StockMovement> Movements { get; set; } = new();

        public List<SelectListItem> ProductOptions { get; set; } = new();

        [BindProperty]
        public int ProductId { get; set; }

        [BindProperty]
        public string Tipo { get; set; } = "Entrada";

        [BindProperty]
        public int Quantidade { get; set; }

        [BindProperty]
        public string? Observacao { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? FilterProductId { get; set; }

        [BindProperty(SupportsGet = true)]
        public MovementType? FilterTipo { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DataInicial { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DataFinal { get; set; }

        public string? Message { get; set; }

        public string? Error { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                await LoadAsync();

                Movements = await _stockService.ConsultarHistoricoAsync(
                    FilterProductId,
                    FilterTipo,
                    DataInicial,
                    DataFinal);
            }
            catch (InvalidOperationException ex)
            {
                Error = ex.Message;
                Movements = new List<StockMovement>();
            }

            return Page();
        }

        private async Task LoadAsync()
        {
            Products = await _db.Products
                .OrderBy(p => p.Nome)
                .ToListAsync();

            ProductOptions = Products.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Nome
            }).ToList();
        }
    }
}