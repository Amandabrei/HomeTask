# HomeTask

Aplicação web para organização de tarefas domésticas e familiares. O projeto reúne uma API REST em ASP.NET Core e uma interface web em ASP.NET Core MVC, permitindo cadastrar integrantes da família, organizar tarefas e acompanhar suas atribuições.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Web API
- ASP.NET Core MVC (frontend)
- Entity Framework Core 10
- PostgreSQL 16
- Npgsql (provedor PostgreSQL para Entity Framework Core)
- SQLite
- Swagger / OpenAPI
- Bootstrap
- xUnit
- Coverlet
- ReportGenerator

## Arquitetura e estrutura

A solução está organizada em projetos com responsabilidades separadas:

```text
HomeTask/
├── HomeTask.Api/                    # API REST, controllers e middleware
├── HomeTask.Core/                   # entidades, contratos, DTOs e regras de negócio
├── HomeTask.Front/                  # aplicação web MVC, views e integração com a API
├── HomeTask.Infra/                  # DbContext, migrations SQLite e repositórios
├── HomeTask.PostgreSqlMigrations/   # migrations específicas do PostgreSQL
├── HomeTask.Tests/                  # testes automatizados
└── HomeTask.slnx
```

### Responsabilidades

- **HomeTask.Api:** expõe os endpoints HTTP, configura a aplicação e registra o middleware de logging.
- **HomeTask.Core:** concentra entidades, interfaces, DTOs e serviços com as regras de negócio.
- **HomeTask.Infra:** implementa persistência com Entity Framework Core, migrations SQLite e repositórios.
- **HomeTask.PostgreSqlMigrations:** mantém as migrations específicas do PostgreSQL, separadas das migrations SQLite.
- **HomeTask.Front:** disponibiliza a interface web em ASP.NET Core MVC e consome a API por meio de serviços HTTP.
- **HomeTask.Tests:** contém testes automatizados para controllers, middleware, serviços, repositórios e persistência.

## Funcionalidades

- Cadastro, consulta, edição e exclusão de membros da família.
- Cadastro, consulta, edição e exclusão de tarefas.
- Atribuição de tarefas aos membros da família.
- Consulta e gerenciamento das atribuições.
- Dashboard para acompanhamento das informações e atividades.
- Paginação de listagens, com informações de total de registros e páginas.
- Busca, filtros e ordenação nas listagens em que estão disponíveis.
- Validações de dados, incluindo e-mail e número de WhatsApp dos membros.
- Interface responsiva com Bootstrap, incluindo ações, ícones e controles de paginação.
- Exibição e tratamento de datas considerando o horário de Brasília na interface.
- Compartilhamento de uma atribuição pelo WhatsApp.

### Compartilhamento pelo WhatsApp

O compartilhamento utiliza o recurso **WhatsApp Click to Chat**. Na tela de atribuições, a ação “Enviar pelo WhatsApp” abre o endereço `https://wa.me/` com o número do familiar e uma mensagem pré-preenchida com informações da tarefa.

O número é normalizado para conter apenas dígitos, e a mensagem é codificada para uso seguro na URL. A pessoa usuária revisa e confirma o envio no próprio WhatsApp.

**Não utilizamos n8n, API oficial do WhatsApp ou serviço externo de automação.** O recurso apenas abre a conversa com o texto preenchido; o envio não é automático.

## API REST

Base URL local: `http://localhost:5000`

| Recurso | Endpoints principais |
|---|---|
| FamilyMember | `/api/FamilyMember` — operações CRUD de membros |
| TaskList | `/api/TaskList` — operações CRUD de tarefas |
| TaskAssignment | `/api/TaskAssignment` — operações CRUD de atribuições |
| Atribuições por tarefa | `/api/TaskAssignment/task/{taskId}` |
| Atribuições por membro | `/api/TaskAssignment/member/{familyMemberId}` |

As operações de listagem também oferecem paginação, filtros e ordenação conforme implementado em cada endpoint.

## Persistência e migrations

O contexto `HomeTaskDbContext` configura as entidades, relacionamentos, índices e restrições de integridade. O provedor é selecionado explicitamente pelo ambiente:

| Ambiente | Provedor | Connection string |
|---|---|---|
| `Testing` | SQLite | Caminho temporário/local usado pelos testes; não requer segredo |
| `Development` | PostgreSQL local | `ConnectionStrings:PostgreSqlLocal` |
| `Production` | PostgreSQL da MonsterASP.NET, acessado pela API hospedada no Azure | `ConnectionStrings:PostgreSqlProduction` |

As migrations SQLite permanecem em `HomeTask.Infra`; as migrations PostgreSQL ficam em `HomeTask.PostgreSqlMigrations`. A API seleciona o assembly PostgreSQL somente com Npgsql. Não use migrations de um provedor no outro.

A API **não aplica nem cria migrations no startup**. Alterações de esquema devem ser feitas explicitamente com `dotnet ef`.

### Criar migrations PostgreSQL

Configure o ambiente antes de executar os comandos. Em Development, a connection string é lida dos User Secrets ou da variável `ConnectionStrings__PostgreSqlLocal`. Em Production, defina `ConnectionStrings__PostgreSqlProduction` no ambiente do processo por uma fonte segura, como Azure Key Vault ou um gestor de segredos do pipeline. A connection string nunca deve ser colocada no comando ou em arquivo versionado.

Em PowerShell, selecione Development e crie uma migration no projeto PostgreSQL:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef migrations add <NomeDaMigration> --project .\HomeTask.PostgreSqlMigrations\HomeTask.PostgreSqlMigrations.csproj --startup-project .\HomeTask.Api\HomeTask.Api.csproj --context HomeTaskDbContext --output-dir Migrations
```

Para criar uma migration destinada à configuração de Production, selecione o ambiente e disponibilize sua connection string por variável de ambiente segura antes de executar:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
dotnet ef migrations add <NomeDaMigration> --project .\HomeTask.PostgreSqlMigrations\HomeTask.PostgreSqlMigrations.csproj --startup-project .\HomeTask.Api\HomeTask.Api.csproj --context HomeTaskDbContext --output-dir Migrations
```

### Aplicar migrations PostgreSQL manualmente

Os comandos abaixo conectam ao banco e alteram o esquema. Confira o ambiente e a connection string antes de executá-los. A factory PostgreSQL usa `PostgreSqlLocal` em Development (User Secrets ou `ConnectionStrings__PostgreSqlLocal`) e `PostgreSqlProduction` em Production (`ConnectionStrings__PostgreSqlProduction` fornecida por configuração segura):

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project .\HomeTask.PostgreSqlMigrations\HomeTask.PostgreSqlMigrations.csproj --startup-project .\HomeTask.Api\HomeTask.Api.csproj --context HomeTaskDbContext
```

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
# Disponibilize ConnectionStrings__PostgreSqlProduction por uma fonte segura antes deste comando.
dotnet ef database update --project .\HomeTask.PostgreSqlMigrations\HomeTask.PostgreSqlMigrations.csproj --startup-project .\HomeTask.Api\HomeTask.Api.csproj --context HomeTaskDbContext
```

### Configuração local

A API carrega User Secrets em `Development`. O identificador já está configurado nos projetos da API e da Infra para que a API e as ferramentas de design-time compartilhem o mesmo armazenamento. Configure a connection string fornecida pelo PostgreSQL local sem colocá-la em arquivos versionados:

```powershell
dotnet user-secrets set "ConnectionStrings:PostgreSqlLocal" "<connection-string-do-PostgreSQL-local>" --project .\HomeTask.Api\HomeTask.Api.csproj
```

A factory de design-time PostgreSQL lê essa mesma chave do User Secrets ou da variável de ambiente `ConnectionStrings__PostgreSqlLocal`.

### Configuração de produção

No Azure App Service, crie o App Setting `ConnectionStrings__PostgreSqlProduction` com a connection string fornecida pela MonsterASP.NET. Para evitar armazenar o segredo diretamente no App Setting, configure-o como uma referência do Azure Key Vault; o valor resolvido é lido pela configuração padrão do ASP.NET Core. Não configure a connection string de produção em `appsettings*.json`, `launchSettings.json` ou no código.

A API não aplica migrations automaticamente no startup. Os testes automatizados usam bancos SQLite temporários e isolados; quando for necessário atualizar o esquema SQLite, os testes de infraestrutura aplicam migrations explicitamente somente aos bancos temporários. Antes de qualquer atualização PostgreSQL, confirme o ambiente e use exclusivamente as migrations do provedor correspondente. Arquivos de banco locais e resultados gerados não devem ser versionados.

## Como executar

Pré-requisito: .NET SDK 10 e PostgreSQL local configurado para Development.

Na raiz do repositório, restaure e compile a solução:

```bash
dotnet restore
dotnet build HomeTask.slnx
```

Inicie a API em um terminal, selecionando explicitamente o ambiente Development:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run \
  --project HomeTask.Api/HomeTask.Api.csproj \
  --no-launch-profile
```

Inicie o frontend em outro terminal:

```bash
dotnet run --project HomeTask.Front/HomeTask.Front.csproj
```

Endereços locais configurados:

- **Frontend:** http://localhost:5095
- **API:** http://localhost:5000
- **Swagger:** http://localhost:5000/swagger

O frontend utiliza a configuração `ApiSettings:BaseUrl` em `HomeTask.Front/appsettings.json` para localizar a API.

## Logging e observabilidade

A API utiliza `ILogger` nos serviços para registrar operações relevantes, como execução de regras de negócio, validações e situações de erro. O `RequestLoggingMiddleware` registra informações das requisições HTTP, incluindo método, caminho, status, duração e identificador de rastreamento (TraceId).

Os controllers também documentam os tipos de resposta e os respectivos códigos HTTP por meio de `ProducesResponseType`.

## Testes automatizados

Os testes são implementados com xUnit e cobrem diferentes camadas da solução:

- **API:** controllers, inicialização da aplicação e middleware de logging.
- **Core:** serviços e regras de negócio.
- **Infra:** repositórios, contexto e persistência com SQLite.
- **PostgreSQL:** migrations e configuração de persistência.

Para executar todos os testes:

```bash
dotnet test HomeTask.slnx
```

**Resultado validado em 17/12/2026:** 249 testes aprovados, 0 falhas e 0 testes ignorados.

## Cobertura de código (Coverlet)

O projeto de testes utiliza o pacote `coverlet.collector`. Para executar os testes e coletar a cobertura no formato Cobertura, use:

```bash
dotnet test HomeTask.slnx --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

O comando gera o arquivo `coverage.cobertura.xml` dentro de uma subpasta de `TestResults`.

### Relatório HTML com ReportGenerator

Instale a ferramenta global uma única vez:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Gere o relatório HTML:

```bash
reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:TestResults/CoverageReport" "-reporttypes:Html"
```

Abra o relatório:

```bash
start TestResults/CoverageReport/index.html
```

### Resultados de cobertura

**Resultado validado em 17/12/2026:**

| Indicador | Resultado |
|---|---:|
| Cobertura de linhas | **97,97%** |
| Cobertura de branches | **93,85%** |
| Linhas cobertas | 2.808 de 2.866 |
| Branches cobertos | 229 de 244 |

A cobertura considera a execução completa da suíte de testes da solução, sem filtros ou exclusões.

No relatório, observe principalmente:

- **Line Coverage:** percentual de linhas executadas pelos testes.
- **Branch Coverage:** percentual de caminhos de decisão executados (por exemplo, condições `if/else`).

A cobertura indica quais partes do código foram executadas durante os testes; não representa, isoladamente, uma garantia de ausência de defeitos. Os percentuais são um retrato da execução indicada acima e podem mudar conforme o código e os testes forem atualizados.

A pasta `TestResults/` contém artefatos gerados e deve permanecer fora do controle de versão. Para evitar misturar resultados de execuções anteriores, remova a pasta antes de gerar uma nova coleta:

```bash
rm -rf TestResults
```

## Próximas evoluções

Anotadas no meu caderno, rs. Em busca de melhorias, aceito sugestões.