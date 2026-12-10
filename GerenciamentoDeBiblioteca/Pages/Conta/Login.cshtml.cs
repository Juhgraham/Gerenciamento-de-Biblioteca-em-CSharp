using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Conta;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly UsuarioService _usuarioService;

    public LoginModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        UsuarioService usuarioService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _usuarioService = usuarioService;
    }

    public LoginUsuarioInputModel LoginUsuario { get; set; } = new();
    public LoginBibliotecarioInputModel LoginBibliotecario { get; set; } = new();

    public string AbaAtiva { get; set; } = "usuario";
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet(string? returnUrl = null, string? aba = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }

        ReturnUrl = returnUrl;
        AbaAtiva = string.Equals(aba, "bibliotecario", StringComparison.OrdinalIgnoreCase)
            ? "bibliotecario"
            : "usuario";

        return Page();
    }

    public async Task<IActionResult> OnPostUsuarioAsync(
        [Bind(Prefix = "LoginUsuario")] LoginUsuarioInputModel loginUsuario,
        string? returnUrl = null)
    {
        AbaAtiva = "usuario";
        ReturnUrl = returnUrl;
        LoginUsuario = loginUsuario;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _usuarioService.ValidarAcessoLeitorAsync(
            loginUsuario.NomeCompleto,
            loginUsuario.Cpf);

        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        await _signInManager.SignInAsync(resultado.Dados!, isPersistent: false);
        return LocalRedirect(ObterDestinoSeguro(returnUrl));
    }

    public async Task<IActionResult> OnPostBibliotecarioAsync(
        [Bind(Prefix = "LoginBibliotecario")] LoginBibliotecarioInputModel loginBibliotecario,
        string? returnUrl = null)
    {
        AbaAtiva = "bibliotecario";
        ReturnUrl = returnUrl;
        LoginBibliotecario = loginBibliotecario;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var usuario = await _userManager.FindByNameAsync(loginBibliotecario.NomeUsuario.Trim());
        if (usuario is null || !usuario.Ativo || !await _userManager.IsInRoleAsync(usuario, Perfis.Bibliotecario))
        {
            ModelState.AddModelError(string.Empty, "Nome de usuário ou senha inválidos.");
            return Page();
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            usuario,
            loginBibliotecario.Senha,
            loginBibliotecario.LembrarMe,
            lockoutOnFailure: false);

        if (!resultado.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Nome de usuário ou senha inválidos.");
            return Page();
        }

        return LocalRedirect(ObterDestinoSeguro(returnUrl));
    }

    private string ObterDestinoSeguro(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Content("~/");
}
