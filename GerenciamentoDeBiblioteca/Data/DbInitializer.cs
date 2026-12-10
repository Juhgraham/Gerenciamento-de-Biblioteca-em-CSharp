using GerenciamentoDeBiblioteca.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GerenciamentoDeBiblioteca.Data;

/// <summary>
/// Responsável por aplicar migrations pendentes e popular dados iniciais essenciais no banco.
/// </summary>
public static class DbInitializer
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var options = services.GetRequiredService<IOptions<BibliotecaOptions>>().Value;

        await context.Database.MigrateAsync();

        await GarantirPerfisAsync(roleManager);
        await GarantirBibliotecarioPadraoAsync(userManager, options.BibliotecarioPadrao);
        await GarantirUsuarioExemploAsync(userManager);
        await GarantirAcervoExemploAsync(context);
    }

    private static async Task GarantirPerfisAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] perfis = [Perfis.Bibliotecario, Perfis.Usuario];

        foreach (var perfil in perfis)
        {
            if (!await roleManager.RoleExistsAsync(perfil))
            {
                var resultado = await roleManager.CreateAsync(new IdentityRole(perfil));
                ValidarResultadoIdentity(resultado, $"Erro ao criar perfil '{perfil}'.");
            }
        }
    }

    private static async Task GarantirBibliotecarioPadraoAsync(
        UserManager<ApplicationUser> userManager,
        BibliotecarioPadraoOptions config)
    {
        var bibliotecarioExistente = await userManager.FindByNameAsync(config.UserName);
        if (bibliotecarioExistente is not null)
        {
            if (!await userManager.IsInRoleAsync(bibliotecarioExistente, Perfis.Bibliotecario))
            {
                var roleResultado = await userManager.AddToRoleAsync(bibliotecarioExistente, Perfis.Bibliotecario);
                ValidarResultadoIdentity(roleResultado, "Erro ao vincular perfil Bibliotecario ao usuário padrão.");
            }
            return;
        }

        var bibliotecario = new ApplicationUser
        {
            UserName = config.UserName,
            NomeCompleto = config.NomeCompleto,
            Ativo = true,
            EmailConfirmed = true
        };

        var createResultado = await userManager.CreateAsync(bibliotecario, config.Senha);
        ValidarResultadoIdentity(createResultado, "Erro ao criar bibliotecário padrão.");

        var addRoleResultado = await userManager.AddToRoleAsync(bibliotecario, Perfis.Bibliotecario);
        ValidarResultadoIdentity(addRoleResultado, "Erro ao atribuir perfil ao bibliotecário padrão.");
    }

    private static async Task GarantirUsuarioExemploAsync(UserManager<ApplicationUser> userManager)
    {
        var usuariosNaRole = await userManager.GetUsersInRoleAsync(Perfis.Usuario);
        if (usuariosNaRole.Count > 0)
        {
            return;
        }

        const string cpfExemplo = "12345678901";
        var usuario = new ApplicationUser
        {
            UserName = cpfExemplo,
            NomeCompleto = "Maria Silva",
            Cpf = cpfExemplo,
            Email = "maria.silva@email.com",
            PhoneNumber = "(21) 99999-1234",
            Ativo = true
        };

        var createResultado = await userManager.CreateAsync(usuario);
        ValidarResultadoIdentity(createResultado, "Erro ao criar usuário leitor de exemplo.");

        var addRoleResultado = await userManager.AddToRoleAsync(usuario, Perfis.Usuario);
        ValidarResultadoIdentity(addRoleResultado, "Erro ao atribuir perfil Usuario ao leitor de exemplo.");
    }

    private static async Task GarantirAcervoExemploAsync(ApplicationDbContext context)
    {
        if (await context.Categorias.AnyAsync() || await context.Autores.AnyAsync() || await context.Livros.AnyAsync())
        {
            return;
        }

        var romance = new Categoria { Nome = "Romance", Descricao = "Obras literárias de ficção romântica e clássicos." };
        var ficcao = new Categoria { Nome = "Ficção Científica", Descricao = "Narrativas especulativas sobre ciência e tecnologia." };
        var fantasia = new Categoria { Nome = "Fantasia", Descricao = "Histórias ambientadas em mundos imaginários." };
        var tecnologia = new Categoria { Nome = "Tecnologia", Descricao = "Computação, engenharia de software e programação." };
        var biografia = new Categoria { Nome = "Biografia", Descricao = "Histórias e memórias de personalidades." };
        var historia = new Categoria { Nome = "História", Descricao = "Estudos e registros históricos." };

        context.Categorias.AddRange(romance, ficcao, fantasia, tecnologia, biografia, historia);

        var machado = new Autor { Nome = "Machado de Assis", Nacionalidade = "Brasileira" };
        var clarice = new Autor { Nome = "Clarice Lispector", Nacionalidade = "Brasileira" };
        var orwell = new Autor { Nome = "George Orwell", Nacionalidade = "Britânica" };
        var tolkien = new Autor { Nome = "J. R. R. Tolkien", Nacionalidade = "Britânica" };
        var robertMartin = new Autor { Nome = "Robert C. Martin", Nacionalidade = "Estadunidense" };

        context.Autores.AddRange(machado, clarice, orwell, tolkien, robertMartin);

        var domCasmurro = new Livro
        {
            Titulo = "Dom Casmurro",
            Isbn = "9788535914849",
            AnoPublicacao = 1899,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9788535914849-L.jpg?default=false",
            Sinopse = "Bentinho narra suas memórias e as dúvidas sobre a fidelidade de Capitu, em um dos maiores clássicos da literatura brasileira.",
            QuantidadeTotal = 5,
            QuantidadeDisponivel = 5,
            Ativo = true,
            Categoria = romance,
            Autores = [machado]
        };

        var memoriasPostumas = new Livro
        {
            Titulo = "Memórias Póstumas de Brás Cubas",
            Isbn = "9788535911138",
            AnoPublicacao = 1881,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9788535911138-L.jpg?default=false",
            Sinopse = "Narrado por um defunto-autor, o romance inaugura o Realismo no Brasil com ironia e crítica social à elite carioca do século XIX.",
            QuantidadeTotal = 4,
            QuantidadeDisponivel = 4,
            Ativo = true,
            Categoria = romance,
            Autores = [machado]
        };

        var horaDaEstrela = new Livro
        {
            Titulo = "A Hora da Estrela",
            Isbn = "9788532508126",
            AnoPublicacao = 1977,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9788532508126-L.jpg?default=false",
            Sinopse = "A história comovente da datilógrafa alagoana Macabéa no Rio de Janeiro, contada pelo narrador Rodrigo S. M.",
            QuantidadeTotal = 3,
            QuantidadeDisponivel = 3,
            Ativo = true,
            Categoria = romance,
            Autores = [clarice]
        };

        var livro1984 = new Livro
        {
            Titulo = "1984",
            Isbn = "9780451524935",
            AnoPublicacao = 1949,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9780451524935-L.jpg?default=false",
            Sinopse = "Em uma sociedade totalitária vigiada pelo Grande Irmão, Winston Smith ousa questionar o controle absoluto da verdade e do pensamento.",
            QuantidadeTotal = 4,
            QuantidadeDisponivel = 4,
            Ativo = true,
            Categoria = ficcao,
            Autores = [orwell]
        };

        var hobbit = new Livro
        {
            Titulo = "O Hobbit",
            Isbn = "9780547928227",
            AnoPublicacao = 1937,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9780547928227-L.jpg?default=false",
            Sinopse = "Bilbo Bolseiro deixa a tranquilidade do Condado para acompanhar Gandalf e treze anões na jornada para recuperar a Montanha Solitária.",
            QuantidadeTotal = 3,
            QuantidadeDisponivel = 3,
            Ativo = true,
            Categoria = fantasia,
            Autores = [tolkien]
        };

        var codigoLimpo = new Livro
        {
            Titulo = "Código Limpo: Habilidades Práticas do Agile Software",
            Isbn = "9788576082675",
            AnoPublicacao = 2009,
            CapaUrl = "https://covers.openlibrary.org/b/isbn/9788576082675-L.jpg?default=false",
            Sinopse = "Guia clássico sobre boas práticas de escrita, organização e refatoração de código limpo e sustentável.",
            QuantidadeTotal = 3,
            QuantidadeDisponivel = 3,
            Ativo = true,
            Categoria = tecnologia,
            Autores = [robertMartin]
        };

        context.Livros.AddRange(domCasmurro, memoriasPostumas, horaDaEstrela, livro1984, hobbit, codigoLimpo);
        await context.SaveChangesAsync();
    }

    private static void ValidarResultadoIdentity(IdentityResult resultado, string contexto)
    {
        if (resultado.Succeeded)
        {
            return;
        }

        var erros = string.Join("; ", resultado.Errors.Select(e => $"{e.Code}: {e.Description}"));
        throw new InvalidOperationException($"{contexto} Detalhes: {erros}");
    }
}

