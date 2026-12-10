# Sistema de Gerenciamento de Biblioteca

Aplicação web desenvolvida em ASP.NET Core Razor Pages (.NET 10) para gestão completa de acervo, autores, categorias, usuários leitores, empréstimos, devoluções e cálculo automático de multas, com autenticação baseada em perfis via ASP.NET Core Identity, persistência em SQL Server via Entity Framework Core e integração com a API pública da Open Library.

Projeto desenvolvido por Juliana Pereira Costa como parte do Projeto de Bloco: Desenvolvimento Back-End (Instituto Infnet).

---

## Sumário

1. [Tecnologias Utilizadas](#tecnologias-utilizadas)
2. [Perfis de Acesso e Funcionalidades](#perfis-de-acesso-e-funcionalidades)
3. [Arquitetura e Estrutura de Pastas](#arquitetura-e-estrutura-de-pastas)
4. [Regras de Negócio e Integridade de Dados](#regras-de-negócio-e-integridade-de-dados)
5. [Integração com a Open Library API](#integração-com-a-open-library-api)
6. [Modelagem do Banco de Dados](#modelagem-do-banco-de-dados)
7. [Pré-requisitos, Configuração e Execução](#pré-requisitos-configuração-e-execução)
8. [Dados Iniciais e Credenciais Padrão](#dados-iniciais-e-credenciais-padrão)

---

## Tecnologias Utilizadas

| Camada / Recurso | Tecnologia / Pacote |
|---|---|
| Plataforma e Linguagem | .NET 10.0 / C# |
| Interface Web | ASP.NET Core Razor Pages, Bootstrap 5.3 (tema personalizado em tons pastéis), jQuery Validation |
| Banco de Dados e ORM | SQL Server LocalDB (`GerenciamentoDeBibliotecaDb`), Entity Framework Core `10.0.14` (`SqlServer`, `Design`, `Tools`), Fluent API |
| Autenticação e Autorização | ASP.NET Core Identity `10.0.14` (`ApplicationUser : IdentityUser`, Roles e Cookies) |
| Integração Externa | `HttpClient` tipado consumindo a API REST pública da Open Library (`https://openlibrary.org/`) |
| Localização | Cultura fixa `pt-BR` para formatação de moeda (`R$`) e datas (`dd/MM/yyyy`) |

---

## Perfis de Acesso e Funcionalidades

Todas as rotas da aplicação exigem usuário autenticado (`AuthorizeFolder("/")` em `Program.cs`), com exceção de `/Conta/*` e `/Error`. Tentativas de acesso a páginas não autorizadas redirecionam para `/Conta/AccessDenied`.

### Bibliotecário (`Role: Bibliotecario`)

Autentica-se com **nome de usuário e senha** (hash verificado pelo ASP.NET Core Identity) e possui acesso integral à gestão da biblioteca:

- **Painel Inicial (`/Index`)**: exibe contadores de livros ativos e disponíveis, usuários ativos, empréstimos em aberto, empréstimos atrasados, quantidade e valor total de multas pendentes, além de atalhos rápidos.
- **Autores (`/Autores/*`)**: listagem com total de obras, detalhes com lista de livros e disponibilidade, cadastro e edição.
- **Categorias (`/Categorias/*`)**: listagem, detalhes com livros associados, cadastro, edição e exclusão (permitida quando não há livros vinculados).
- **Livros (`/Livros/*`)**: catálogo visual com filtros por título, autor, categoria, disponibilidade e livros inativos; cadastro com preenchimento automático via Open Library API (ISBN ou Título) ou manual; edição de metadados e estoque; exclusão física ou desativação lógica; e reativação.
- **Usuários (`/Usuarios/*`)**: listagem de leitores (com CPF formatado, contato, status e contadores de empréstimo), detalhes com histórico completo, cadastro, edição, desativação lógica e reativação. O perfil `Bibliotecario` nunca aparece nessa listagem.
- **Empréstimos (`/Emprestimos/*`)**: listagem geral com filtro de status (`Ativo`, `Atrasado`, `Devolvido`), registro de novo empréstimo (prazo padrão de 14 dias editável), detalhes, registro de devolução com prévia e gravação de multa quando em atraso, e painel consolidado de **Atrasos e Multas** (`/Emprestimos/Atrasados`) com baixa de pagamento (`Pendente` -> `Paga`).

### Usuário da Biblioteca / Leitor (`Role: Usuario`)

Autentica-se com **Nome completo + CPF** (comparação do nome sem distinção de maiúsculas/minúsculas e normalização de CPF aceitando com ou sem pontuação) e possui acesso restrito à consulta:

- **Painel Inicial (`/Index`)**: exibe resumo pessoal com quantidade de empréstimos em aberto, empréstimos atrasados e valor acumulado de multas pendentes.
- **Catálogo de Livros (`/Livros/Index` e `/Livros/Details`)**: pesquisa apenas livros ativos por título, autor, categoria e disponibilidade, podendo consultar detalhes, capa e sinopse.
- **Meus Empréstimos (`/MeusEmprestimos/Index`)**: histórico de empréstimos do próprio leitor logado com datas, situação e multas.
- **Meus Atrasos e Multas (`/MeusEmprestimos/Atrasos`)**: acompanhamento de devoluções em atraso e multas pendentes ou pagas vinculadas apenas ao seu usuário.

---

## Arquitetura e Estrutura de Pastas

O projeto adota uma arquitetura em camadas com separação de responsabilidades e registro direto das classes concretas no container de injeção de dependência (`Program.cs`):

```text
Razor Pages (Pages/)
   -> valida formulário (InputModel) e coordena a resposta HTTP
Services (Services/)
   -> executa regras de negócio, validações e integrações externas
Repositories (Repositories/)
   -> executa consultas e persistência com EF Core
ApplicationDbContext (Data/)
   -> mapeia entidades e restrições via Fluent API para o SQL Server
```

### Estrutura do Diretório `GerenciamentoDeBiblioteca/`

```text
GerenciamentoDeBiblioteca/
|-- Data/
|   |-- ApplicationDbContext.cs          # DbContext herdando de IdentityDbContext<ApplicationUser>
|   |-- ApplicationUser.cs               # Usuário estendido do Identity (NomeCompleto, Cpf, Ativo, DataCadastro)
|   |-- DbInitializer.cs                 # Aplica migrations e popula roles, usuários e acervo iniciais
|   |-- Perfis.cs                        # Constantes das roles (Bibliotecario e Usuario)
|   |-- Configurations/                  # Mapeamentos Fluent API, índices e DeleteBehavior.Restrict
|   `-- Migrations/                      # Histórico de migrations geradas pelo EF Core
|-- Extensions/
|   |-- CpfExtensions.cs                 # Formatação visual de CPF (000.000.000-00)
|   `-- EnumExtensions.cs                # Leitura de nomes amigáveis via [Display(Name = ...)]
|-- Models/
|   |-- Autor.cs, Categoria.cs, Livro.cs, Emprestimo.cs, Multa.cs
|   |-- StatusEmprestimo.cs, StatusMulta.cs
|   |-- BibliotecaOptions.cs             # Mapeamento fortemente tipado da seção "Biblioteca" do appsettings.json
|   |-- ResultadoOperacao.cs             # Padrão Result (Sucesso, MensagemErro, Dados) entre Services e Pages
|   |-- Dtos/                            # OpenLibraryLivroDto
|   |-- InputModels/                     # Modelos de entrada e DataAnnotations para formulários
|   `-- ViewModels/                      # DashboardViewModel, EmprestimoViewModel, UsuarioResumoViewModel
|-- Pages/
|   |-- Conta/                           # Login (abas Usuário e Bibliotecário), Logout, AccessDenied
|   |-- Autores/                         # Index, Details, Create, Edit
|   |-- Categorias/                      # Index, Details, Create, Edit, Delete
|   |-- Livros/                          # Index, Details, Create, Edit, Delete
|   |-- Usuarios/                        # Index, Details, Create, Edit, Desativar
|   |-- Emprestimos/                     # Index, Create, Details, Devolver, Atrasados
|   |-- MeusEmprestimos/                 # Index, Atrasos
|   |-- Shared/                          # _Layout, _LoginPartial, _ValidationScriptsPartial
|   |-- Index.cshtml(.cs)                # Dashboard adaptado ao perfil autenticado
|   `-- Error.cshtml(.cs)                # Página padrão de tratamento de erros
|-- Repositories/
|   |-- AutorRepository.cs
|   |-- CategoriaRepository.cs
|   |-- LivroRepository.cs
|   |-- EmprestimoRepository.cs
|   `-- MultaRepository.cs
|-- Services/
|   |-- AutorService.cs
|   |-- CategoriaService.cs
|   |-- LivroService.cs
|   |-- UsuarioService.cs
|   |-- EmprestimoService.cs
|   `-- OpenLibraryService.cs            # Cliente HTTP tipado da Open Library API
|-- wwwroot/
|   |-- css/site.css                     # Paleta pastel, sobrescrita de tokens Bootstrap 5.3 e estilo de capas
|   `-- js/site.js
|-- appsettings.json                     # ConnectionString e parâmetros de negócio da biblioteca
`-- Program.cs                           # Pipeline HTTP, Identity, DI, localização e inicialização do banco
```

---

## Regras de Negócio e Integridade de Dados

### Autores e Categorias
- **Autor**: nome obrigatório e único (comparação *case-insensitive* no serviço). Não há exclusão na interface para preservar vínculos de autoria.
- **Categoria**: nome obrigatório e único (validado no `CategoriaService` e garantido por índice único no banco).
- **Exclusão de Categoria**: permitida somente quando **não existe nenhum livro associado** à categoria (ativo ou inativo); caso contrário, a operação é bloqueada tanto na aplicação quanto pela FK `DeleteBehavior.Restrict`.

### Livros e Estoque
- **Cadastro**: exige título, categoria existente, `QuantidadeTotal >= 0` e pelo menos 1 autor (selecionado da lista e/ou informado em `NovosAutores`, que reaproveita autores existentes pelo nome ou cria os novos na mesma operação).
- **ISBN**: opcional; normalizado sem hífens ou espaços e protegido contra duplicidade (no serviço e em índice único filtrado).
- **Estoque**: na criação, `QuantidadeDisponivel` inicia igual a `QuantidadeTotal` e `Ativo = true`. Na edição, não é permitido reduzir `QuantidadeTotal` abaixo da quantidade de exemplares atualmente emprestados em aberto; quando válido, `QuantidadeDisponivel` é recalculada como `QuantidadeTotal - emprestimosAtivos` (ou `0` se inativo).
- **Exclusão de Livro em 3 níveis**:
  1. Possui empréstimo em aberto -> exclusão **bloqueada**.
  2. Possui apenas histórico devolvido -> **exclusão lógica** (`Ativo = false`, `QuantidadeDisponivel = 0`), podendo ser reativado depois.
  3. Nunca foi emprestado -> **exclusão física** do registro (removendo apenas os vínculos na tabela associativa `livros_autores`, sem apagar o autor).

### Usuários Leitores
- **CPF**: obrigatório, normalizado para exatamente 11 dígitos numéricos e único entre usuários (`UserName = cpf`).
- **Telefone**: opcional; quando informado, valida formato brasileiro com DDD válido (`11` a `99`) para celular (11 dígitos iniciando com `9`) ou fixo (10 dígitos), com ou sem máscara, e salva padronizado como `(DD) 99999-9999` ou `(DD) 9999-9999`.
- **Desativação**: não há exclusão física de usuários. A desativação (`Ativo = false`) é bloqueada se houver empréstimo em aberto, preserva todo o histórico, impede novos logins/empréstimos e permite reativação posterior.

### Empréstimos, Devoluções e Multas
- **Empréstimo**: exige usuário da role `Usuario` ativo, livro ativo com `QuantidadeDisponivel > 0` e `DataPrevistaDevolucao >= DataEmprestimo`. Reduz `QuantidadeDisponivel` em 1 unidade.
- **Situação dinâmica (`StatusEmprestimo`)**: não é gravada em coluna estática para não ficar defasada com a passagem dos dias; é calculada em tempo de execução por `Emprestimo.ObterStatus()`:
  - `Devolvido`: quando `DataDevolucao` está preenchida;
  - `Atrasado`: quando em aberto e `hoje > DataPrevistaDevolucao`;
  - `Ativo`: caso contrário.
- **Devolução e Multa**: exige empréstimo em aberto e `DataDevolucao >= DataEmprestimo`. Ao devolver, incrementa `QuantidadeDisponivel` em 1 (limitado a `QuantidadeTotal` se o livro estiver ativo). Se `DataDevolucao > DataPrevistaDevolucao`, cria um registro na tabela `multas` (`Status = Pendente`) congelando `DiasAtraso` e `Valor = diasAtraso * ValorMultaDiaria` (padrão `R$ 2,00/dia`). Enquanto em aberto e atrasado, o valor exibido é calculado dinamicamente até a data atual. O bibliotecário pode marcar multas pendentes como `Paga`.

### Integridade Referencial e Índices Únicos no Banco
- Todas as chaves estrangeiras de negócio (`Livro -> Categoria`, `Emprestimo -> Livro`, `Emprestimo -> Usuario`, `Multa -> Emprestimo`) usam `DeleteBehavior.Restrict`.
- Índices únicos configurados via Fluent API:
  - `categorias.nome`
  - `AspNetUsers.cpf` (filtrado `WHERE [cpf] IS NOT NULL`)
  - `livros.isbn` (filtrado `WHERE [isbn] IS NOT NULL`)
  - `multas.id_emprestimo` (garante relacionamento 1 para 0..1)

---

## Integração com a Open Library API

Configurada em `Program.cs` (`AddHttpClient<OpenLibraryService>` com `BaseAddress = https://openlibrary.org/`, timeout de `25s` e cabeçalho `User-Agent` identificador) e encapsulada em `Services/OpenLibraryService.cs`:

- **Detecção automática (`PareceIsbn`)**: na tela de cadastro de livro (`/Livros/Create`), um único campo de pesquisa identifica se o usuário informou um **ISBN** (10 ou 13 caracteres) ou um **Título**.
- **Busca por ISBN**: executa até 3 tentativas em cascata para ampliar a cobertura de títulos nacionais e edições variadas:
  1. `GET api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data` (endpoint principal; se vier sem sinopse, tenta complementar via `isbn/{isbn}.json` -> `works/{id}.json` com timeout curto de `5s`);
  2. `GET isbn/{isbn}.json` (fallback 1, resolvendo nomes de autores e sinopse quando necessário);
  3. `GET search.json?isbn={isbn}&limit=1` (fallback 2).
- **Busca por Título**: consulta `GET search.json?title={titulo}&limit=5&fields=key,title,author_name,first_publish_year,isbn,cover_i` e exibe até 5 resultados. Ao selecionar uma opção, busca a sinopse opcional pela chave da obra (`GET works/{id}.json`, com timeout curto de `5s`) e preenche o formulário.
- **Capas e resiliência**: as URLs de capa utilizam `https://covers.openlibrary.org/...?default=false`, renderizadas diretamente pelo navegador com placeholder visual caso o livro não possua imagem. Erros de rede, timeout ou ausência de dados/sinopse nunca impedem o cadastro manual.

---

## Modelagem do Banco de Dados

As migrations em `GerenciamentoDeBiblioteca/Data/Migrations/` criam as seguintes tabelas no SQL Server:

- **Tabelas do Identity**: `AspNetUsers` (inclui `nome_completo`, `cpf`, `ativo`, `data_cadastro`), `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`.
- **`autores`**: `id_autor` (PK `int`), `nome`, `nacionalidade`.
- **`categorias`**: `id_categoria` (PK `int`), `nome` (único), `descricao`.
- **`livros`**: `id_livro` (PK `int`), `titulo`, `isbn` (único filtrado), `ano_publicacao`, `capa_url`, `sinopse`, `quantidade_total`, `quantidade_disponivel`, `ativo`, `id_categoria` (FK).
- **`livros_autores`**: tabela associativa N:N entre `livros` e `autores`.
- **`emprestimos`**: `id_emprestimo` (PK `int`), `id_livro` (FK), `id_usuario` (FK), `data_emprestimo`, `data_prevista_devolucao`, `data_devolucao`.
- **`multas`**: `id_multa` (PK `int`), `id_emprestimo` (FK única), `dias_atraso`, `valor` (`decimal(10,2)`), `status` (`Pendente` / `Paga`).

---

## Pré-requisitos, Configuração e Execução

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (instalado por padrão com o Visual Studio no workload de desenvolvimento ASP.NET e Web) ou outra instância do SQL Server ajustada na string de conexão.

### Configuração (`GerenciamentoDeBiblioteca/appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GerenciamentoDeBibliotecaDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Biblioteca": {
    "ValorMultaDiaria": 2.00,
    "PrazoPadraoEmprestimoDias": 14,
    "BibliotecarioPadrao": {
      "UserName": "admin",
      "NomeCompleto": "Bibliotecário Administrador",
      "Senha": "Admin@123"
    }
  }
}
```

### Como Executar

**Pelo Visual Studio:**
1. Abra `GerenciamentoDeBiblioteca.slnx`.
2. Pressione `F5` (ou `Ctrl + F5`).

**Pelo terminal (na raiz do repositório):**
```powershell
dotnet restore
dotnet build GerenciamentoDeBiblioteca\GerenciamentoDeBiblioteca.csproj
dotnet run --project GerenciamentoDeBiblioteca\GerenciamentoDeBiblioteca.csproj
```

Ao iniciar, `DbInitializer.InicializarAsync` executa `MigrateAsync()` automaticamente, criando o banco `GerenciamentoDeBibliotecaDb` (caso ainda não exista), aplicando as migrations pendentes e inserindo os dados iniciais de exemplo.

---

## Dados Iniciais e Credenciais Padrão

Na primeira execução, se o banco ainda não possuir esses registros, o `DbInitializer` cria:

- **Bibliotecário padrão**:
  - Usuário: `admin`
  - Senha: `Admin@123`
- **Usuário leitor de exemplo**:
  - Nome completo: `Maria Silva`
  - CPF: `12345678901` (aceita com ou sem máscara no login)
  - E-mail: `maria.silva@email.com`
  - Telefone: `(21) 99999-1234`
- **Acervo inicial de demonstração**:
  - 6 categorias (`Romance`, `Ficção Científica`, `Fantasia`, `Tecnologia`, `Biografia`, `História`)
  - 5 autores (`Machado de Assis`, `Clarice Lispector`, `George Orwell`, `J. R. R. Tolkien`, `Robert C. Martin`)
  - 6 livros clássicos pré-cadastrados com estoque inicial e sinopse

