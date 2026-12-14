# HomeTask

Aplicação web para organização de tarefas domésticas e familiares. O projeto reúne uma API REST em ASP.NET Core e uma interface web em ASP.NET Core MVC, permitindo cadastrar integrantes da família, organizar tarefas e acompanhar suas atribuições.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Web API
- ASP.NET Core MVC (frontend)
- Entity Framework Core 10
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
├── HomeTask.Api/       # API REST, controllers e middleware
├── HomeTask.Core/      # entidades, contratos, DTOs e regras de negócio
├── HomeTask.Front/     # aplicação web MVC, views e integração com a API
├── HomeTask.Infra/     # DbContext, migrations e repositórios
├── HomeTask.Tests/     # testes automatizados
└── HomeTask.slnx
```

### Responsabilidades

- **HomeTask.Api:** expõe os endpoints HTTP, configura a aplicação e registra o middleware de logging.
- **HomeTask.Core:** concentra entidades, interfaces, DTOs e serviços com as regras de negócio.
- **HomeTask.Infra:** implementa a persistência SQLite com Entity Framework Core, migrations e repositórios.
- **HomeTask.Front:** disponibiliza a interface web em ASP.NET Core MVC e consome a API por meio de serviços HTTP.
- **HomeTask.Tests:** contém testes automatizados para controllers, middleware, serviços e repositórios.

## Funcionalidades

- Cadastro, consulta, edição e exclusão de membros da família.
- Cadastro, consulta, edição e exclusão de tarefas.
- Atribuição de tarefas aos membros da família.
- Consulta e gerenciamento das atribuições.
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

O projeto utiliza SQLite com Entity Framework Core. O contexto `HomeTaskDbContext` configura as entidades, relacionamentos, índices e restrições de integridade.

A migration inicial foi criada e aplicada ao banco de desenvolvimento. Para atualizar o banco a partir das migrations, execute na raiz da solução:

```bash
dotnet ef database update --project HomeTask.Infra --startup-project HomeTask.Api
```

O banco legado foi preservado durante a adoção das migrations, com cópias locais de segurança. Arquivos de banco locais e resultados gerados não devem ser versionados.

## Como executar

Pré-requisito: .NET SDK 10.

Na raiz do repositório, restaure e compile a solução:

```bash
dotnet restore
dotnet build HomeTask.slnx
```

Inicie a API em um terminal:

```bash
dotnet run --project HomeTask.Api/HomeTask.Api.csproj --no-launch-profile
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

- **API:** controllers e middleware de logging.
- **Core:** serviços e regras de negócio.
- **Infra:** repositórios, contexto e persistência com SQLite.

Para executar todos os testes:

```bash
dotnet test HomeTask.slnx
```

**Resultado validado em 14/12/2026:** 196 testes aprovados, 0 falhas e 0 testes ignorados.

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

**Resultado validado em 14/12/2026:**

| Indicador | Resultado |
|---|---:|
| Cobertura de linhas | **97,1%** |
| Cobertura de branches | **100%** |
| Linhas cobertas | 2.011 de 2.069 |
| Branches cobertos | 158 de 158 |

Cobertura de linhas por projeto:

| Projeto | Cobertura |
|---|---:|
| HomeTask.Api | 91,1% |
| HomeTask.Core | 99,5% |
| HomeTask.Infra | 98,6% |

No relatório, observe principalmente:

- **Line Coverage:** percentual de linhas executadas pelos testes.
- **Branch Coverage:** percentual de caminhos de decisão executados (por exemplo, condições `if/else`).

A cobertura indica quais partes do código foram executadas durante os testes; não representa, isoladamente, uma garantia de ausência de defeitos. Os percentuais são um retrato da execução indicada acima e podem mudar conforme o código e os testes forem atualizados.

A pasta `TestResults/` contém artefatos gerados e deve permanecer fora do controle de versão. Para evitar misturar resultados de execuções anteriores, remova a pasta antes de gerar uma nova coleta:

```bash
rm -rf TestResults
```

## Próximas evoluções

Consulte as issues e o planejamento do repositório para acompanhar as próximas melhorias.
