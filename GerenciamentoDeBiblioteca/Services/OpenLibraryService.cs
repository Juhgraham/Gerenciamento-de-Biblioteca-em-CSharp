using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.Dtos;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Cliente HTTP para consulta de metadados de livros e capas na Open Library API.
/// </summary>
public class OpenLibraryService
{
    private static readonly Regex AnoRegex = new(@"\b\d{4}\b", RegexOptions.Compiled);

    private readonly HttpClient _httpClient;

    public OpenLibraryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public static bool PareceIsbn(string? termo)
    {
        if (string.IsNullOrWhiteSpace(termo))
        {
            return false;
        }

        var texto = termo.Trim();
        if (texto.Any(c => !char.IsDigit(c) && c is not ('-' or ' ' or 'x' or 'X')))
        {
            return false;
        }

        var normalizado = NormalizarIsbn(texto);
        if (normalizado.Length == 13)
        {
            return normalizado.All(char.IsDigit);
        }

        if (normalizado.Length == 10)
        {
            return normalizado[..9].All(char.IsDigit) &&
                   (char.IsDigit(normalizado[9]) || normalizado[9] == 'X');
        }

        return false;
    }

    public async Task<ResultadoOperacao<List<OpenLibraryLivroDto>>> BuscarPorTituloAsync(
        string titulo,
        int limite = 5)
    {
        var tituloLimpo = (titulo ?? string.Empty).Trim();
        if (tituloLimpo.Length < 2)
        {
            return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                "Informe pelo menos 2 caracteres do título ou um ISBN de 10/13 dígitos.");
        }

        try
        {
            var url = $"search.json?title={Uri.EscapeDataString(tituloLimpo)}&limit={limite}&fields=key,title,author_name,first_publish_year,isbn,cover_i";

            // Requisição GET: busca livros por título (até o limite informado, padrão 5)
            using var doc = await ObterJsonAsync(url, lancarErroHttp: true);

            if (doc is null ||
                !doc.RootElement.TryGetProperty("docs", out var docs) ||
                docs.ValueKind != JsonValueKind.Array ||
                docs.GetArrayLength() == 0)
            {
                return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                    $"Nenhum livro encontrado na Open Library para o título '{tituloLimpo}'.");
            }

            var resultados = new List<OpenLibraryLivroDto>();
            foreach (var item in docs.EnumerateArray())
            {
                var dto = MapearDocSearch(item);
                if (dto is not null)
                {
                    resultados.Add(dto);
                }
            }

            if (resultados.Count == 0)
            {
                return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                    $"Nenhum livro encontrado na Open Library para o título '{tituloLimpo}'.");
            }

            return ResultadoOperacao<List<OpenLibraryLivroDto>>.Ok(resultados);
        }
        catch (TaskCanceledException)
        {
            return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                "A consulta à Open Library excedeu o tempo limite. Tente novamente ou cadastre manualmente.");
        }
        catch (HttpRequestException)
        {
            return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                "Não foi possível conectar à Open Library no momento. Você pode preencher os dados manualmente.");
        }
        catch (JsonException)
        {
            return ResultadoOperacao<List<OpenLibraryLivroDto>>.Falha(
                "Não foi possível interpretar os dados retornados pela Open Library.");
        }
    }

    public async Task<string?> BuscarSinopsePorWorkKeyAsync(string? workKey)
    {
        if (string.IsNullOrWhiteSpace(workKey))
        {
            return null;
        }

        try
        {
            // Timeout curto (5s) para buscar a sinopse sem travar o formulário
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            return await ConsultarSinopseWorkAsync(workKey, cts.Token);
        }
        catch
        {
            return null;
        }
    }

    public async Task<ResultadoOperacao<OpenLibraryLivroDto>> BuscarPorIsbnAsync(string isbn)
    {
        var isbnNormalizado = NormalizarIsbn(isbn);
        if (isbnNormalizado.Length is not (10 or 13))
        {
            return ResultadoOperacao<OpenLibraryLivroDto>.Falha(
                "Informe um ISBN válido com 10 ou 13 caracteres.");
        }

        try
        {
            // Tentativa 1 (principal): busca rápida por ISBN no /api/books
            var dto = await ConsultarPorBooksApiAsync(isbnNormalizado);

            if (dto is null)
            {
                // Tentativa 2 (fallback 1): busca direta da edição em /isbn/{isbn}.json
                dto = await ConsultarPorEndpointIsbnAsync(isbnNormalizado);
            }

            if (dto is null)
            {
                // Tentativa 3 (fallback 2): busca pelo ISBN no /search.json
                dto = await ConsultarPorSearchAsync(isbnNormalizado);
            }

            if (dto is null || string.IsNullOrWhiteSpace(dto.Titulo))
            {
                return ResultadoOperacao<OpenLibraryLivroDto>.Falha(
                    $"Nenhum livro encontrado na Open Library para o ISBN '{isbnNormalizado}'.");
            }

            dto.CapaUrl ??= MontarCapaPorIsbn(isbnNormalizado);
            return ResultadoOperacao<OpenLibraryLivroDto>.Ok(dto);
        }
        catch (TaskCanceledException)
        {
            return ResultadoOperacao<OpenLibraryLivroDto>.Falha(
                "A consulta à Open Library excedeu o tempo limite. Tente novamente ou cadastre manualmente.");
        }
        catch (HttpRequestException)
        {
            return ResultadoOperacao<OpenLibraryLivroDto>.Falha(
                "Não foi possível conectar à Open Library no momento. Você pode preencher os dados manualmente.");
        }
        catch (JsonException)
        {
            return ResultadoOperacao<OpenLibraryLivroDto>.Falha(
                "Não foi possível interpretar os dados retornados pela Open Library.");
        }
    }

    private async Task<OpenLibraryLivroDto?> ConsultarPorBooksApiAsync(string isbn)
    {
        var bibkey = $"ISBN:{isbn}";

        // Requisição GET: consulta principal por ISBN em /api/books
        using var doc = await ObterJsonAsync(
            $"api/books?bibkeys={Uri.EscapeDataString(bibkey)}&format=json&jscmd=data");

        if (doc is null ||
            !doc.RootElement.TryGetProperty(bibkey, out var item) ||
            item.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var dto = new OpenLibraryLivroDto
        {
            Isbn = isbn,
            Titulo = ObterString(item, "title") ?? string.Empty,
            AnoPublicacao = ExtrairAno(ObterString(item, "publish_date"))
        };

        if (item.TryGetProperty("authors", out var authors) &&
            authors.ValueKind == JsonValueKind.Array)
        {
            foreach (var author in authors.EnumerateArray().Take(5))
            {
                var nome = ObterString(author, "name");
                if (!string.IsNullOrWhiteSpace(nome))
                {
                    dto.Autores.Add(nome);
                }
            }
        }

        if (item.TryGetProperty("cover", out var cover) &&
            cover.ValueKind == JsonValueKind.Object)
        {
            dto.CapaUrl = ObterString(cover, "large")
                ?? ObterString(cover, "medium")
                ?? ObterString(cover, "small");
        }

        dto.Sinopse = ExtrairSinopseBooksApi(item);

        if (string.IsNullOrWhiteSpace(dto.Sinopse))
        {
            dto.Sinopse = await TentarComplementarSinopseAsync(isbn);
        }

        return dto;
    }

    private async Task<string?> TentarComplementarSinopseAsync(string isbn)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            // Requisição GET: tenta complementar a sinopse em /isbn/{isbn}.json (timeout de 5s)
            using var doc = await ObterJsonAsync($"isbn/{isbn}.json", cancellationToken: cts.Token);
            if (doc is null)
            {
                return null;
            }

            var root = doc.RootElement;
            var sinopse = ExtrairTextoOuValue(root, "description");
            if (!string.IsNullOrWhiteSpace(sinopse))
            {
                return sinopse;
            }

            var workKey = ExtrairPrimeiroWorkKey(root);
            return string.IsNullOrWhiteSpace(workKey)
                ? null
                : await ConsultarSinopseWorkAsync(workKey, cts.Token);
        }
        catch
        {
            // Sinopse complementar é opcional; nunca deve derrubar os dados principais já obtidos.
            return null;
        }
    }

    private async Task<OpenLibraryLivroDto?> ConsultarPorEndpointIsbnAsync(string isbn)
    {
        // Requisição GET (fallback 1): busca dados da edição em /isbn/{isbn}.json
        using var doc = await ObterJsonAsync($"isbn/{isbn}.json", lancarErroHttp: true);
        if (doc is null)
        {
            return null;
        }

        var root = doc.RootElement;
        var dto = new OpenLibraryLivroDto
        {
            Isbn = isbn,
            Titulo = ObterString(root, "title") ?? string.Empty,
            AnoPublicacao = ExtrairAno(ObterString(root, "publish_date")),
            Sinopse = ExtrairTextoOuValue(root, "description")
        };

        if (root.TryGetProperty("covers", out var covers) &&
            covers.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in covers.EnumerateArray())
            {
                if (item.TryGetInt64(out var coverId) && coverId > 0)
                {
                    dto.CapaUrl = MontarCapaPorId(coverId);
                    break;
                }
            }
        }

        if (root.TryGetProperty("authors", out var authors) &&
            authors.ValueKind == JsonValueKind.Array)
        {
            foreach (var authorRef in authors.EnumerateArray().Take(3))
            {
                var key = ObterString(authorRef, "key");
                if (!string.IsNullOrWhiteSpace(key))
                {
                    var nomeAutor = await TentarConsultarNomeAutorAsync(key);
                    if (!string.IsNullOrWhiteSpace(nomeAutor))
                    {
                        dto.Autores.Add(nomeAutor);
                    }
                }
            }
        }

        if (string.IsNullOrWhiteSpace(dto.Sinopse))
        {
            var workKey = ExtrairPrimeiroWorkKey(root);
            if (!string.IsNullOrWhiteSpace(workKey))
            {
                dto.Sinopse = await BuscarSinopsePorWorkKeyAsync(workKey);
            }
        }

        return dto;
    }

    private async Task<OpenLibraryLivroDto?> ConsultarPorSearchAsync(string isbn)
    {
        // Requisição GET (fallback 2): busca o ISBN na pesquisa geral (/search.json)
        using var doc = await ObterJsonAsync($"search.json?isbn={Uri.EscapeDataString(isbn)}&limit=1");

        if (doc is null ||
            !doc.RootElement.TryGetProperty("docs", out var docs) ||
            docs.ValueKind != JsonValueKind.Array ||
            docs.GetArrayLength() == 0)
        {
            return null;
        }

        return MapearDocSearch(docs[0], isbn);
    }

    private async Task<string?> TentarConsultarNomeAutorAsync(string authorKey)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var caminho = authorKey.TrimStart('/') + ".json";

            // Requisição GET: resolve o nome do autor em /authors/{id}.json (timeout de 5s)
            using var doc = await ObterJsonAsync(caminho, cancellationToken: cts.Token);
            return doc is null ? null : ObterString(doc.RootElement, "name");
        }
        catch
        {
            return null;
        }
    }

    private async Task<string?> ConsultarSinopseWorkAsync(string workKey, CancellationToken cancellationToken)
    {
        var caminho = workKey.TrimStart('/') + ".json";

        // Requisição GET: busca a sinopse (description) da obra em /works/{id}.json
        using var doc = await ObterJsonAsync(caminho, cancellationToken: cancellationToken);
        return doc is null ? null : ExtrairTextoOuValue(doc.RootElement, "description");
    }

    // Helper único para executar requisições GET e converter o corpo JSON em JsonDocument
    private async Task<JsonDocument?> ObterJsonAsync(
        string url,
        bool lancarErroHttp = false,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            if (lancarErroHttp && response.StatusCode != HttpStatusCode.NotFound)
            {
                response.EnsureSuccessStatusCode();
            }

            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static OpenLibraryLivroDto? MapearDocSearch(JsonElement item, string? isbnFixo = null)
    {
        var titulo = ObterString(item, "title");
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return null;
        }

        var dto = new OpenLibraryLivroDto
        {
            Titulo = titulo,
            WorkKey = ObterString(item, "key")
        };

        if (item.TryGetProperty("first_publish_year", out var yearProp) &&
            yearProp.TryGetInt32(out var ano))
        {
            dto.AnoPublicacao = ano;
        }

        if (item.TryGetProperty("author_name", out var authorNames) &&
            authorNames.ValueKind == JsonValueKind.Array)
        {
            foreach (var authorName in authorNames.EnumerateArray().Take(3))
            {
                var nome = authorName.GetString();
                if (!string.IsNullOrWhiteSpace(nome))
                {
                    dto.Autores.Add(nome.Trim());
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(isbnFixo))
        {
            dto.Isbn = isbnFixo;
        }
        else if (item.TryGetProperty("isbn", out var isbnsProp) &&
                 isbnsProp.ValueKind == JsonValueKind.Array)
        {
            var isbns = isbnsProp.EnumerateArray()
                .Select(i => NormalizarIsbn(i.GetString()))
                .Where(i => i.Length is 10 or 13)
                .ToList();

            dto.Isbn = isbns.FirstOrDefault(i => i.Length == 13)
                ?? isbns.FirstOrDefault()
                ?? string.Empty;
        }

        if (item.TryGetProperty("cover_i", out var coverProp) &&
            coverProp.TryGetInt64(out var coverId) &&
            coverId > 0)
        {
            dto.CapaUrl = MontarCapaPorId(coverId);
        }
        else if (!string.IsNullOrWhiteSpace(dto.Isbn))
        {
            dto.CapaUrl = MontarCapaPorIsbn(dto.Isbn);
        }

        return dto;
    }

    private static string? ExtrairPrimeiroWorkKey(JsonElement root)
    {
        if (!root.TryGetProperty("works", out var works) ||
            works.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        return works.EnumerateArray()
            .Select(w => ObterString(w, "key"))
            .FirstOrDefault(k => !string.IsNullOrWhiteSpace(k));
    }

    private static string MontarCapaPorId(long coverId) =>
        $"https://covers.openlibrary.org/b/id/{coverId}-L.jpg?default=false";

    private static string MontarCapaPorIsbn(string isbn) =>
        $"https://covers.openlibrary.org/b/isbn/{isbn}-L.jpg?default=false";

    private static string? ExtrairSinopseBooksApi(JsonElement item)
    {
        var notes = ExtrairTextoOuValue(item, "notes");
        if (!string.IsNullOrWhiteSpace(notes))
        {
            return notes;
        }

        if (item.TryGetProperty("excerpts", out var excerpts) &&
            excerpts.ValueKind == JsonValueKind.Array)
        {
            foreach (var excerpt in excerpts.EnumerateArray())
            {
                var texto = ObterString(excerpt, "text");
                if (!string.IsNullOrWhiteSpace(texto))
                {
                    return texto.Length > 2000 ? texto[..2000] : texto;
                }
            }
        }

        return null;
    }

    private static string? ObterString(JsonElement element, string propriedade)
    {
        if (element.TryGetProperty(propriedade, out var value) && value.ValueKind == JsonValueKind.String)
        {
            return value.GetString()?.Trim();
        }

        return null;
    }

    private static string? ExtrairTextoOuValue(JsonElement element, string propriedade)
    {
        if (!element.TryGetProperty(propriedade, out var value))
        {
            return null;
        }

        string? texto = value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Object => ObterString(value, "value"),
            _ => null
        };

        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        texto = texto.Trim();
        return texto.Length > 2000 ? texto[..2000] : texto;
    }

    private static int? ExtrairAno(string? textoData)
    {
        if (string.IsNullOrWhiteSpace(textoData))
        {
            return null;
        }

        var match = AnoRegex.Match(textoData);
        if (match.Success && int.TryParse(match.Value, out var ano))
        {
            return ano;
        }

        return null;
    }

    private static string NormalizarIsbn(string? isbn) =>
        new((isbn ?? string.Empty)
            .Where(c => char.IsDigit(c) || c is 'x' or 'X')
            .Select(char.ToUpperInvariant)
            .ToArray());
}
