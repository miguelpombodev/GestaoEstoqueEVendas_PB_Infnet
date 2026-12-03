using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PB_GestãoEstoqueEVendas.Models;

namespace PB_GestãoEstoqueEVendas.Pages.Users;


[Authorize(Roles = "Administrador")]
public class UserInput
{
    public string NomeCompleto { get; set; } = "";
    public string Email { get; set; } = "";
    public string Senha { get; set; } = "";
    public string Perfil { get; set; } = "Funcionario";
}
public class UserRow { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string Role { get; set; } = ""; }

[Authorize(Roles = "Administrador")]
public class IndexModel(UserManager<ApplicationUser> userManager) : PageModel
{
    [BindProperty] public UserInput Input { get; set; } = new();
    public List<UserRow> Users { get; set; } = [];
    public string? Message => TempData["Message"] as string;
    public string? Error { get; set; }

    public async Task OnGetAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        Users = [];
        foreach (var user in userManager.Users.OrderBy(u => u.NomeCompleto))
        {
            var roles = await userManager.GetRolesAsync(user);
            Users.Add(new UserRow { Name = user.NomeCompleto, Email = user.Email ?? "", Role = roles.FirstOrDefault() ?? "Sem perfil" });
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.NomeCompleto) || string.IsNullOrWhiteSpace(Input.Email) ||
            Input.Senha.Length < 8 || !new[] { "Administrador", "Gerente", "Funcionario" }.Contains(Input.Perfil))
        {
            Error = "Informe os dados corretamente. A senha deve ter pelo menos 8 caracteres.";
            await LoadAsync(); return Page();
        }

        var user = new ApplicationUser
        {
            UserName = Input.Email.Trim(),
            Email = Input.Email.Trim(),
            NomeCompleto = Input.NomeCompleto.Trim(),
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user, Input.Senha);
        if (!result.Succeeded)
        {
            Error = string.Join(" ", result.Errors.Select(e => e.Description));
            await LoadAsync(); return Page();
        }

        await userManager.AddToRoleAsync(user, Input.Perfil);
        TempData["Message"] = "Usuário criado e perfil atribuído.";
        return RedirectToPage();
    }
}