💰 Controle Financeiro API

API REST desenvolvida em C# / ASP.NET Core para gerenciamento de finanças pessoais — cadastro de receitas e despesas, categorização e relatórios de saldo.

Projeto criado como estudo prático de C# e .NET, vindo de experiência prévia com Java e Spring Boot.

🚀 Tecnologias utilizadas
.NET 8+ (C#)
ASP.NET Core Web API
Entity Framework Core — ORM (equivalente ao Hibernate/JPA)
Npgsql — provider do PostgreSQL para EF Core
PostgreSQL — banco de dados relacional
JWT (JSON Web Token) — autenticação
Swagger / OpenAPI — documentação interativa da API
📁 Estrutura do projeto
ControleFinanceiro.Api/
│
├── Controllers/        # Endpoints da API (equivalente a @RestController)
├── Models/              # Entidades do banco de dados (equivalente a @Entity)
├── DTOs/                 # Objetos de entrada/saída da API
├── Data/                  # Configuração do DbContext (acesso ao banco)
├── Services/              # Regras de negócio (equivalente a @Service)
├── Migrations/            # Histórico de alterações do banco (gerado pelo EF Core)
├── Program.cs             # Ponto de entrada e configuração da aplicação
└── appsettings.json       # Configurações (connection string, etc)
⚙️ Pré-requisitos
.NET SDK 8.0+
PostgreSQL instalado localmente ou via Docker
dotnet-ef CLI tool:
bash
  dotnet tool install --global dotnet-ef
🐘 Subindo o PostgreSQL com Docker (opcional)
bash
docker run --name postgres-financeiro \
  -e POSTGRES_PASSWORD=sua_senha \
  -e POSTGRES_DB=controle_financeiro \
  -p 5432:5432 \
  -d postgres
🔧 Configuração
Clone o repositório:
bash
   git clone <url-do-repositorio>
   cd ControleFinanceiro.Api
Configure a connection string no appsettings.json:
json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=controle_financeiro;Username=postgres;Password=sua_senha"
     }
   }
Restaure as dependências:
bash
   dotnet restore
Aplique as migrations para criar as tabelas no banco:
bash
   dotnet ef database update
Rode a aplicação:
bash
   dotnet run
Acesse a documentação interativa:
   http://localhost:5104/swagger

(a porta pode variar — confira no terminal ao rodar dotnet run)

📌 Endpoints principais
Autenticação
Método	Rota	Descrição
POST	/api/auth/registrar	Cria um novo usuário
POST	/api/auth/login	Autentica e retorna um token JWT
Categorias
Método	Rota	Descrição
GET	/api/categorias	Lista todas as categorias
POST	/api/categorias	Cria uma nova categoria (Receita ou Despesa)
Transações
Método	Rota	Descrição
GET	/api/transacoes	Lista transações (com filtros por período/categoria/tipo)
POST	/api/transacoes	Cria uma nova transação
PUT	/api/transacoes/{id}	Atualiza uma transação existente
DELETE	/api/transacoes/{id}	Remove uma transação
Relatórios
Método	Rota	Descrição
GET	/api/relatorios/saldo	Retorna o saldo total (receitas − despesas)
GET	/api/relatorios/por-categoria	Totais agrupados por categoria
GET	/api/relatorios/mensal	Evolução de receitas/despesas por mês

⚠️ A maioria dos endpoints (exceto /auth) requer um token JWT válido no header Authorization: Bearer {token}.

🗄️ Modelo de dados
Usuario (Id, Nome, Email, SenhaHash)
Categoria (Id, Nome, Tipo)              // Tipo: Receita | Despesa
Transacao (Id, Descricao, Valor, Data, CategoriaId, UsuarioId)

Relacionamentos:

Um Usuario possui várias Transacoes (1:N)
Uma Categoria possui várias Transacoes (1:N)
🧪 Rodando testes
bash
dotnet test
📚 Status do projeto

🚧 Em desenvolvimento — projeto de estudo pessoal para aprendizado de C# e .NET.

🤝 Como contribuir

Este projeto é aberto! Qualquer pessoa pode contribuir, não é necessário pedir permissão antes.

Clone o repositório:
bash
   git clone <url-do-repositorio>
Crie uma branch para a sua alteração:
bash
   git checkout -b minha-feature
Faça suas alterações e commits:
bash
   git add .
   git commit -m "Descrição breve da alteração"
Envie sua branch:
bash
   git push origin minha-feature
Abra um Pull Request explicando o que foi feito.

Sugestões, correções e novas features são bem-vindas. Só evite dar push direto na branch main.

📝 Licença

Este projeto é livre para fins de estudo e aprendizado.

---

## 🔍 Revisão de código (14/10/2026)

Lista dos problemas encontrados na revisão da API e o que foi feito em cada um. Use como checklist para revisar.

### Erros que quebrariam a API com o banco ligado

- [x] **1. Pacotes de dois bancos diferentes** — o `meuprojeto.csproj` tinha PostgreSQL (Npgsql) e MySQL (Pomelo 9.0.0). O Pomelo 9 é incompatível com o EF Core 10 (gerava o aviso `NU1608` no build).
  **Correção:** removido o pacote `Pomelo.EntityFrameworkCore.MySql`. O banco é só PostgreSQL.

- [x] **2. Não existia forma de criar usuário** — o `UsuariosController` não tinha `POST`, e a senha nunca era salva (o campo `Senha` do DTO era ignorado). Como as transações usam `usuarioId = 1` fixo, criar transação daria erro de chave estrangeira.
  **Correção:** criado `POST /api/usuarios`, com a senha salva como hash (`PasswordHasher<Usuario>` do ASP.NET Core Identity). O `PUT` também passou a atualizar a senha (com hash). Um e-mail duplicado retorna `409 Conflict`.

- [x] **3. Apagar categoria apagaria todas as transações dela** — por padrão, o EF configura exclusão em cascata em chaves estrangeiras obrigatórias.
  **Correção:** `OnDelete(DeleteBehavior.Restrict)` no `AppDbContext`. O `DELETE /api/categorias/{id}` retorna `409 Conflict` se a categoria tiver transações.

- [x] **4. `CategoriaId` inexistente gerava erro 500** — a categoria não era validada antes de salvar a transação.
  **Correção:** o `TransacaoService` verifica se a categoria existe (`CategoriaExisteAsync` no repository) e lança `CategoriaNaoEncontradaException`. O controller converte isso em `400 Bad Request`.

### Bugs de lógica

- [x] **5. Criar transação retornava a categoria vazia** — a resposta do `POST /api/transacoes` vinha com `NomeCategoria` e `TipoCategoria` como `""`.
  **Correção:** depois de salvar, a transação é buscada de novo com `Include(Categoria)`.

- [x] **6. Faltava checar o dono da transação** — só a listagem filtrava por usuário. `GET`, `PUT` e `DELETE` por Id acessavam transações de qualquer usuário.
  **Correção:** `usuarioId` passado em todos os métodos do service/repository. Transação de outro usuário retorna `404`.

### Melhorias

- [x] **7. Nomes dos arquivos dos controllers** — `Controllers/Transacao.cs` continha `TransacoesController` (fácil de confundir com `Models/Transacao.cs`).
  **Correção:** renomeados para `TransacoesController.cs`, `CategoriasController.cs` e `UsuariosController.cs`.

- [x] **8. DTOs sem validação** — era possível criar uma transação com descrição vazia ou valor negativo.
  **Correção:** atributos `[Required]`, `[StringLength]`, `[Range]` e `[EmailAddress]` nos DTOs. Requisições inválidas retornam `400` automaticamente.

- [x] **9. `CategoriasController` expunha a entidade direto** — recebia e devolvia `Categoria` (o cliente podia mandar até o `Id` no corpo).
  **Correção:** criados `CategoriaRequestDto` e `CategoriaResponseDto` em `DTOs/CategoriaDtos.cs`.

- [x] **10. Configurações do banco** — faltavam precisão do valor, tamanho das colunas e e-mail único.
  **Correção:** `OnModelCreating` no `AppDbContext`, com `Valor` em `numeric(18,2)`, limites de tamanho nos textos e índice único em `Usuario.Email`.

- [x] **11. `Categoria.Tipo` era texto livre** — aceitava qualquer valor.
  **Correção:** criado o enum `TipoCategoria` (`Receita`, `Despesa`). No banco ele é salvo como texto e no JSON aparece como `"Receita"`/`"Despesa"` (`JsonStringEnumConverter` no `Program.cs`).

- [x] **12. `_repository.Atualizar()` desnecessário** — a entidade já vem rastreada pelo EF, então `Update()` só marcava todas as colunas como alteradas.
  **Correção:** método removido. O service altera os campos e chama `SalvarAsync()`.

- [x] **13. Namespace diferente do nome do projeto** — o projeto se chama `meuprojeto`, mas o código usa `apicsharp` (o VS Code mostrava avisos).
  **Correção:** `<RootNamespace>apicsharp</RootNamespace>` no `.csproj`.

- [x] **14. Faltava a connection string** — adicionada em `appsettings.Development.json`, com valores de exemplo.

### ⏳ Pendências (ainda não feitas)

- [x] **Ajustar a connection string** — a conexão agora vem do arquivo `.env`, que não vai para o Git. O `Program.cs` lê `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER` e `DB_PASSWORD`.
- [ ] **Criar a primeira migration e as tabelas** (o banco já foi criado):
  ```bash
  dotnet ef migrations add Inicial
  dotnet ef database update
  ```
- [ ] **Autenticação JWT** — o `TransacoesController` ainda usa `UsuarioIdFixo = 1`. Falta criar o login (`/api/auth/login`), gerar o token e ler o Id do usuário pelo token.
- [ ] **Proteger o `UsuariosController`** — depois do JWT, um usuário só deve poder ver, editar e apagar a própria conta.
- [ ] **Endpoints de relatórios** (`/api/relatorios/...`) citados neste README ainda não existem.
- [ ] **Filtros na listagem de transações** (período/categoria/tipo) citados neste README ainda não existem.
- [ ] **Swagger UI** — o README fala em `/swagger`, mas o projeto só expõe o JSON do OpenAPI (`/openapi/v1.json`). Para ter a tela, adicione um pacote como `Scalar.AspNetCore` ou `Swashbuckle.AspNetCore`.
- [ ] **README desatualizado:** cita .NET 8 (o projeto usa .NET 10) e a pasta `ControleFinanceiro.Api/` (a pasta real é `apicsharp/`).

---

## 🔐 Revisão de back-end e segurança (29/12/2026)

O que ainda precisa ser feito, em ordem de prioridade. O projeto está em desenvolvimento: o banco já foi criado, mas ainda não tem tabelas. Itens marcados com 🔁 também aparecem nas pendências da revisão anterior: ao concluir, marque nos dois lugares.

### ✅ O que já foi feito

- **31/12/2026: etapa 1, limpeza do repositório (SEC-05)** — os 175 arquivos de `bin/` e `obj/` saíram do controle de versão (commit `9f01cba`). Eles são gerados pelo `dotnet build` e causavam conflitos entre branches. O `.gitignore` já impede que voltem. Depois da mudança, o projeto compilou sem erros nem avisos.

  Quem já tem o projeto clonado perde essas pastas ao rodar `git pull`; basta rodar `dotnet build` para recriá-las.

- **31/12/2026: etapa 2, validações** — corrigido o erro 500 em Windows pt-BR (BUG-01). `Data` e `Tipo` agora são obrigatórios, valores com mais de 2 casas decimais são recusados, o e-mail é salvo em minúsculas e a senha exige pelo menos 12 caracteres (SEC-04). Conferido com requisições à API; os testes automatizados ainda serão criados.

  | Commit | Correção |
  |---|---|
  | `bf7754e` | Erro 500 ao salvar transações em Windows pt-BR (BUG-01) |
  | `1ce03b7` | `Data` obrigatória nas transações e `Tipo` nas categorias |
  | `4512fb3` | Valores com mais de 2 casas decimais recusados |
  | `2e76451` | E-mail normalizado antes de comparar e salvar |
  | `56711b0` | Senha com pelo menos 12 caracteres (SEC-04) |

- **31/12/2026: etapa 3, banco de dados (em andamento)** — na branch `feat/banco-inicial` (commit `6d193f8`):
  - Banco `db_apicsharp` criado no PostgreSQL, com a API conectando a ele pelo `.env`.
  - `.gitignore` reforçado para ignorar também `.env.*` e arquivos `*.log`.
  - Regra em `.claude/settings.json` que impede o Claude de ler os arquivos `.env`.

  **Ainda falta nesta etapa:**
  - [ ] Decidir se as categorias serão por usuário ou compartilhadas (muda as tabelas).
  - [ ] Criar a migration `Inicial` e aplicar no banco.
  - [ ] Tratar conflitos entre requisições simultâneas (`409`).
  - [ ] Restaurar o `.env.example`, removido no commit `6d193f8`.
  - [ ] Remover a connection string com `${DB_HOST}` do `appsettings.Development.json`: o .NET não substitui esses valores.
  - [ ] Testar salvando usuário, categoria e transação no banco.

### 🌿 Branches a criar

Uma branch por etapa, nesta ordem, com um commit por correção. Cada uma sai da `testes` atualizada, volta para ela por Pull Request e, depois de validada, vai para a `main`.

- [x] **1. `chore/remover-bin-obj`** — só tirar `bin/` e `obj/` do Git (SEC-05). Fazer primeiro, para os builds não gerarem conflitos entre as branches. Feito direto na `testes`.
- [x] **2. `fix/validacoes`** — as outras correções da etapa 1. Feito direto na `testes`.
- [ ] **3. `feat/banco-inicial`** — etapa 2: primeira migration e tratamento de erros do banco. Em andamento: banco criado, faltam as tabelas.
- [ ] **4. `feat/autenticacao-jwt`** — etapa 3: login, autorização por usuário, permissões de categorias e limite de requisições.

Os testes entram na mesma branch da funcionalidade que cobrem. As melhorias da etapa 4 vão em branches pequenas, uma para cada.

```bash
git checkout testes
git pull
git checkout -b chore/remover-bin-obj
```

### 1. Corrigir agora (não depende do banco)

- [x] **BUG-01: `POST` e `PUT` de transações dão erro 500 em Windows pt-BR** — o `[Range]` de `Valor` lê `"0.01"` no idioma do sistema, que usa vírgula como separador decimal (`DTOs/TransacaoRequestDto.cs`).
  **Correção:** adicionar `ParseLimitsInInvariantCulture = true` ao `[Range]`.
- [x] **`Data` e `Tipo` omitidos são aceitos** — a transação fica com a data 01/01/0001 e a categoria vira `Receita`.
  **Correção:** usar `DateOnly?` e `TipoCategoria?` com `[Required]` nos DTOs. A API passará a retornar `400` nesses casos.
- [x] **SEC-05 (baixa): `bin/` e `obj/` versionados** — estão no `.gitignore`, mas já eram rastreados pelo Git.
  **Correção:** `git rm -r --cached bin obj` (os arquivos continuam no computador).
- [x] **E-mail diferencia maiúsculas de minúsculas** — `Ana@x.com` e `ana@x.com` viram duas contas.
  **Correção:** normalizar o e-mail antes de comparar e salvar.
- [x] **Valores com mais de 2 casas decimais são aceitos** — `10.999` passa na validação e seria arredondado pela coluna `numeric(18,2)`.
  **Correção:** rejeitar com `400`.
- [x] **SEC-04 (baixa): senha mínima de 6 caracteres** (`DTOs/UsuarioDtos.cs`).
  **Correção:** exigir pelo menos 8, de preferência 12.

### 2. Ao criar o banco

- [ ] 🔁 **Criar a primeira migration** — fazer depois de ajustar os modelos.
- [ ] **Tratar requisições simultâneas** — dois cadastros com o mesmo e-mail, ou apagar uma categoria que acabou de ser usada, podem gerar erro 500.
  **Correção:** tratar `DbUpdateException` e retornar `409 Conflict`.
- [ ] **Conferir a senha do banco** — a de `appsettings.Development.json` parece ser só um exemplo. Se for real, trocar, pois está no histórico do Git.
- [ ] **Conferir o acesso à porta 5432** — na máquina de desenvolvimento ela escuta em todas as interfaces de rede. Confirmar se o firewall bloqueia acesso externo.

### 3. Obrigatório antes de publicar ou guardar dados reais

- [ ] 🔁 **SEC-01 (crítica): autenticação JWT** — hoje nenhum endpoint exige login, e as transações usam `UsuarioIdFixo = 1`.
  **Correção:** criar o login, exigir autenticação por padrão (`FallbackPolicy`), liberar só login e cadastro com `[AllowAnonymous]` e ler o Id do usuário pelo token.
- [ ] 🔁 **SEC-01 (crítica): autorização por usuário** — hoje qualquer pessoa pode ver, alterar ou apagar qualquer conta, e apagar a conta remove também as transações dela.
  **Correção:** permitir acesso somente à própria conta.
- [ ] **Definir quem pode alterar categorias** — elas são compartilhadas por todos os usuários.
- [ ] **SEC-02 (média): limite de requisições** — cadastro (e o futuro login) sem proteção contra abuso e força bruta.
  **Correção:** `AddRateLimiter`, com limite por IP.
- [ ] **SEC-03 (média): cadastro revela e-mails existentes** — a resposta `409` permite descobrir quem tem conta.
  **Correção:** aplicar o limite do SEC-02 e, no login, usar a mesma mensagem para e-mail ou senha errados.
- [ ] **Testes automatizados** — cobrir validações, acesso sem token (`401`) e acesso aos dados de outro usuário (`403` ou `404`).

### 4. Melhorias

- [ ] **Paginação e ordenação** nas listagens de transações e categorias.
- [ ] **Formato único de erro** — hoje alguns erros usam `{ erro }`, outros `ProblemDetails`, e o erro 500 vem vazio.
- [ ] 🔁 **Atualizar o README** — ele afirma que os endpoints exigem JWT, o que ainda não é verdade, e cita `dotnet test`, mas não há testes.
