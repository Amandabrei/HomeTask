# HomeTask

Aplicação web para organização de tarefas domésticas e familiares. O HomeTask permite cadastrar integrantes da família, organizar tarefas, atribuir responsabilidades e acompanhar o andamento das atividades.

A solução é composta por uma API REST em ASP.NET Core e uma aplicação web em ASP.NET Core MVC, com persistência em SQLite. O projeto também contempla testes automatizados, coleta de cobertura de código e logging para acompanhamento das requisições e operações de negócio.

## Sumário

- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Arquitetura da solução](#arquitetura-da-solução)
- [Fluxo de comunicação](#fluxo-de-comunicação)
- [Backend e API REST](#backend-e-api-rest)
- [Frontend MVC](#frontend-mvc)
- [Persistência de dados](#persistência-de-dados)
- [Logging e observabilidade](#logging-e-observabilidade)
- [Paginação, filtros e ordenação](#paginação-filtros-e-ordenação)
- [Compartilhamento pelo WhatsApp](#compartilhamento-pelo-whatsapp)
- [Testes automatizados](#testes-automatizados)
- [Cobertura de código](#cobertura-de-código)
- [Como executar](#como-executar)
- [Próximas evoluções](#próximas-evoluções)

## Funcionalidades

- Cadastro, consulta, edição e exclusão de integrantes da família.
- Cadastro, consulta, edição e exclusão de tarefas.
- Atualização do status de uma tarefa.
- Atribuição de tarefas aos integrantes da família.
- Consulta, edição e exclusão de atribuições.
- Consulta de atribuições por tarefa ou por integrante.
- Paginação de listagens, com informações sobre total de registros e páginas, nos recursos que disponibilizam esse endpoint.
- Busca, filtros e ordenação nas listagens em que estão disponíveis.
- Validações de dados, incluindo e-mail e número de WhatsApp dos integrantes.
- Interface web responsiva com Bootstrap e CSS próprio.
- Exibição e tratamento de datas considerando o horário de Brasília na interface.
- Compartilhamento de uma atribuição pelo WhatsApp.

## Tecnologias

| Tecnologia | Utilização |
|---|---|
| C# / .NET 10 | Linguagem e plataforma de desenvolvimento |
| ASP.NET Core Web API | Construção dos endpoints REST |
| ASP.NET Core MVC | Aplicação web e renderização das páginas |
| Entity Framework Core 10 | Mapeamento objeto-relacional e acesso a dados |
| SQLite | Banco de dados relacional |
| Swagger / OpenAPI | Documentação e exploração da API |
| Bootstrap | Componentes e estrutura responsiva da interface |
| CSS | Personalização visual do frontend |
| HttpClient / IHttpClientFactory | Comunicação HTTP entre frontend e API |
| xUnit | Escrita e execução dos testes automatizados |
| Coverlet | Coleta de métricas de cobertura de código |
| ReportGenerator | Geração de relatório HTML de cobertura |

## Arquitetura da solução

A solução está organizada em projetos com responsabilidades separadas, seguindo os princípios de separação de responsabilidades e uma organização inspirada em Clean Architecture.

```text
HomeTask/
├── HomeTask.Api/       # API REST, controllers e middleware
├── HomeTask.Core/      # entidades, contratos, DTOs e regras de negócio
├── HomeTask.Front/     # aplicação web MVC, views e integração com a API
├── HomeTask.Infra/     # DbContext, migrations e repositórios
├── HomeTask.Tests/     # testes automatizados
└── HomeTask.slnx
```

### Responsabilidades dos projetos

- **HomeTask.Api:** disponibiliza os endpoints HTTP, configura a aplicação, registra as dependências e executa o middleware de logging.
- **HomeTask.Core:** concentra as entidades de domínio, interfaces, DTOs e serviços que implementam as regras de negócio.
- **HomeTask.Infra:** implementa o acesso e a persistência dos dados com Entity Framework Core e SQLite, incluindo contexto, migrations e repositórios.
- **HomeTask.Front:** disponibiliza a interface web em ASP.NET Core MVC e consome os recursos da API por meio de serviços HTTP.
- **HomeTask.Tests:** reúne testes automatizados das camadas da aplicação, incluindo controllers, middleware, serviços e repositórios.

### Diagrama da arquitetura

```mermaid
flowchart TB
    User[Usuário]
    Front[HomeTask.Front<br/>ASP.NET Core MVC<br/>Razor Views, Bootstrap e CSS]
    Api[HomeTask.Api<br/>Controllers, DTOs e Middleware]
    Core[HomeTask.Core<br/>Entidades, Interfaces e Serviços]
    Infra[HomeTask.Infra<br/>Repositories e EF Core]
    DB[(SQLite)]
    Tests[HomeTask.Tests<br/>xUnit e Coverlet]

    User --> Front
    Front <-->|HTTP / JSON - HttpClient| Api
    Api --> Core
    Core --> Infra
    Infra --> DB
    Tests -.-> Api
    Tests -.-> Core
    Tests -.-> Infra
```

O frontend não acessa o banco de dados diretamente. As operações de leitura e gravação são solicitadas à API, que aplica as regras de negócio e utiliza a camada de infraestrutura para persistir os dados.

## Fluxo de comunicação

O fluxo de uma operação realizada pela interface segue, de forma simplificada, estas etapas:

1. O usuário realiza uma ação em uma página do frontend.
2. O Controller MVC recebe a requisição e valida o modelo recebido quando aplicável.
3. O Controller utiliza um serviço específico do frontend para chamar a API.
4. O serviço utiliza `HttpClient` para enviar a requisição HTTP e tratar a resposta.
5. A API recebe a solicitação por meio do Controller correspondente.
6. O serviço da camada Core executa as regras de negócio e utiliza os contratos de repositório.
7. A implementação do repositório, na camada Infra, acessa o SQLite por meio do Entity Framework Core.
8. A resposta percorre o caminho de volta até o frontend, que apresenta o resultado ao usuário.

## Backend e API REST

A API foi desenvolvida com ASP.NET Core Web API e organizada em controllers responsáveis pelos recursos do sistema.

| Recurso | Responsabilidade |
|---|---|
| `FamilyMemberController` | Operações de integrantes da família |
| `TaskListController` | Operações de tarefas e atualização de status |
| `TaskAssignmentController` | Operações de atribuições e consultas relacionadas |

### Endpoints principais

Base URL local: `http://localhost:5000`

| Recurso | Endpoint | Descrição |
|---|---|---|
| Integrantes | `/api/FamilyMember` | Operações CRUD de integrantes |
| Integrantes paginados | `/api/FamilyMember/paged` | Consulta paginada, com filtro e ordenação |
| Tarefas | `/api/TaskList` | Operações CRUD de tarefas |
| Status da tarefa | `/api/TaskList/{id}/status` | Atualização específica do status via PATCH |
| Atribuições | `/api/TaskAssignment` | Operações de atribuições |
| Atribuições paginadas | `/api/TaskAssignment/paged` | Consulta paginada, com filtro e ordenação |
| Atribuições por tarefa | `/api/TaskAssignment/task/{taskId}` | Consulta atribuições de uma tarefa |
| Atribuições por integrante | `/api/TaskAssignment/member/{familyMemberId}` | Consulta atribuições de um integrante |

A documentação interativa dos endpoints está disponível pelo Swagger em `http://localhost:5000/swagger`.

### Contratos, validações e respostas HTTP

Os DTOs de Request e Response definem os dados recebidos e devolvidos pela API, evitando expor diretamente as entidades de domínio como contrato HTTP.

Os controllers documentam os tipos de resposta e os códigos HTTP esperados por meio de `ProducesResponseType`. Entre os retornos utilizados estão:

| Código | Significado | Exemplo de utilização |
|---|---|---|
| 200 OK | Operação concluída com retorno | Consulta ou atualização com conteúdo |
| 201 Created | Recurso criado | Cadastro de integrante ou tarefa |
| 204 No Content | Operação concluída sem conteúdo | Exclusão ou atualização sem corpo de resposta |
| 400 Bad Request | Dados ou parâmetros inválidos | Falha de validação |
| 404 Not Found | Recurso não encontrado | Consulta ou alteração de identificador inexistente |
| 409 Conflict | Conflito com dado existente | E-mail ou WhatsApp duplicado |

Em situações de erro de validação ou conflito, a API utiliza respostas com informações de problema, incluindo `ProblemDetails` em endpoints nos quais esse tratamento foi implementado.

O Swagger/OpenAPI é configurado com título, versão e comentários XML para facilitar a consulta dos contratos e a exploração dos endpoints.

## Frontend MVC

A interface foi desenvolvida com ASP.NET Core MVC, utilizando a separação entre Controllers, Models e Views.

- **Controllers:** recebem as ações da interface, validam os modelos e coordenam a chamada aos serviços.
- **Models:** representam os dados utilizados nas telas e nos formulários, incluindo modelos específicos para operações de criação, atualização e resposta.
- **Views:** páginas Razor responsáveis por renderizar as informações e os formulários apresentados ao usuário.

### Comunicação com a API

A comunicação entre o frontend e o backend é feita por HTTP, utilizando `IHttpClientFactory` e `HttpClient`.

O cliente nomeado `HomeTaskApi` é configurado no `Program.cs` do frontend, com a URL base definida pela configuração `ApiSettings:BaseUrl`. Serviços como `FamilyMemberApiService`, `TaskListApiService` e `TaskAssignmentApiService` centralizam as chamadas aos endpoints.

Essa organização evita espalhar chamadas HTTP pelos Controllers MVC e mantém a integração com a API em classes específicas.

### Interface e experiência de uso

- Bootstrap é utilizado como base para componentes e estrutura responsiva.
- CSS próprio complementa e personaliza a identidade visual.
- Razor Views apresentam formulários, tabelas, ações e mensagens de retorno.
- A validação de formulários utiliza o estado de validação do MVC (`ModelState`).
- As operações POST dos formulários utilizam `ValidateAntiForgeryToken` para proteção contra requisições forjadas.
- Mensagens de sucesso e erro são apresentadas ao usuário após as operações.

## Persistência de dados

O projeto utiliza SQLite com Entity Framework Core. O contexto `HomeTaskDbContext` configura as entidades, relacionamentos, índices e restrições de integridade.

Os repositórios implementam os contratos definidos na camada Core e encapsulam as operações de acesso aos dados. Os serviços da camada Core utilizam essas interfaces, mantendo as regras de negócio separadas dos detalhes de persistência.

Entre as configurações do modelo estão índices para dados como e-mail e WhatsApp dos integrantes e relacionamentos entre tarefas, integrantes e atribuições. As exclusões relacionadas são configuradas com comportamento restritivo para proteger a integridade dos relacionamentos.

### Migrations

A estrutura do banco é versionada por migrations do Entity Framework Core. A API aplica as migrations pendentes durante sua inicialização.

Para atualizar o banco manualmente a partir das migrations, execute na raiz da solução:

```bash
dotnet ef database update --project HomeTask.Infra --startup-project HomeTask.Api
```

O caminho do banco SQLite é configurado pela API para utilizar o arquivo `HomeTask.db` na raiz do repositório. Arquivos de banco locais e resultados gerados não devem ser versionados.

## Logging e observabilidade

A API utiliza o sistema de logging do ASP.NET Core por meio de `ILogger<T>`. Os registros são distribuídos entre o middleware, controllers e serviços para acompanhar as requisições HTTP e operações relevantes do negócio.

### Middleware de requisições

O `RequestLoggingMiddleware` envolve o processamento da requisição e registra, ao final:

- Método HTTP.
- Caminho solicitado.
- Código de status HTTP retornado.
- Tempo de execução em milissegundos.
- Identificador de rastreamento (`TraceId`).

Se uma exceção não tratada ocorrer durante o processamento, o middleware registra o erro com os dados da requisição e relança a exceção para que o pipeline da aplicação continue o tratamento apropriado.

O console é configurado para exibir data e hora nos registros.

### Logs durante as operações

Os controllers e serviços também registram eventos relevantes ao longo das operações, como:

- Início e conclusão de operações.
- Entrada e retorno de chamadas aos repositórios, quando instrumentadas.
- Validações e parâmetros inválidos.
- Recursos não encontrados e conflitos de negócio.
- Exceções e falhas inesperadas.

São utilizados níveis de log adequados ao tipo de evento, como `Debug`, `Information`, `Warning` e `Error`. Os registros estruturados utilizam parâmetros nomeados, facilitando a identificação de valores como IDs e parâmetros de consulta.

Essa instrumentação ajuda a acompanhar o ciclo de vida das operações, diagnosticar falhas e compreender o comportamento da aplicação durante a execução.

## Paginação, filtros e ordenação

Os endpoints de consulta paginada de integrantes e atribuições recebem parâmetros pela query string:

| Parâmetro | Finalidade |
|---|---|
| `page` | Número da página solicitada |
| `pageSize` | Quantidade de registros por página |
| `sortBy` | Campo utilizado para ordenação |
| `sortDirection` | Direção da ordenação: ascendente ou descendente |
| `filter` | Texto utilizado para filtrar os registros |

Os serviços validam os parâmetros de paginação e ordenação antes de solicitar os dados aos repositórios. O tamanho da página deve estar dentro do limite aceito pela aplicação e a direção da ordenação deve ser válida.

As respostas utilizam o DTO genérico `PagedResponse<T>`, que reúne:

- Página atual.
- Tamanho da página.
- Total de registros encontrados.
- Total de páginas.
- Registros retornados na página atual.

A interface utiliza essas informações para apresentar os controles de navegação e os resultados das consultas. A disponibilidade dos recursos varia conforme a listagem: nesta versão, a API oferece endpoints paginados para integrantes e atribuições; a listagem de tarefas utiliza seu endpoint de consulta geral.

## Compartilhamento pelo WhatsApp

O compartilhamento utiliza o recurso **WhatsApp Click to Chat**. Na tela de atribuições, a ação “Enviar pelo WhatsApp” abre o endereço `https://wa.me/` com o número do familiar e uma mensagem pré-preenchida com informações da tarefa.

O número é normalizado para conter apenas dígitos, e a mensagem é codificada para uso seguro na URL. A pessoa usuária revisa e confirma o envio no próprio WhatsApp.

**Não utilizamos n8n, API oficial do WhatsApp ou serviço externo de automação.** O recurso apenas abre a conversa com o texto preenchido; o envio não é automático.

## Testes automatizados

Os testes são implementados com xUnit e cobrem diferentes camadas da solução:

- **API:** controllers e middleware de logging.
- **Core:** serviços e regras de negócio.
- **Infra:** repositórios, contexto e persistência com SQLite.

A suíte inclui testes de operações, validações, respostas HTTP, comportamentos de erro e persistência. Também são utilizados repositórios em memória e uma base SQLite de teste conforme a necessidade de cada cenário.

Para executar todos os testes a partir da raiz do repositório:

```bash
dotnet test HomeTask.slnx
```

**Resultado validado em 14/12/2026:** 196 testes aprovados, 0 falhas e 0 testes ignorados.

## Cobertura de código

O projeto de testes utiliza o pacote `coverlet.collector` para coletar a cobertura durante a execução dos testes. O ReportGenerator transforma o arquivo de cobertura em um relatório HTML.

### Coletar cobertura com Coverlet

```bash
dotnet test HomeTask.slnx --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

O comando gera o arquivo `coverage.cobertura.xml` dentro de uma subpasta de `TestResults`.

### Gerar relatório HTML com ReportGenerator

Instale a ferramenta global uma única vez:

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

Gere o relatório:

```bash
reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:TestResults/CoverageReport" "-reporttypes:Html"
```

Abra o relatório no Windows:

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

No relatório:

- **Line Coverage:** percentual de linhas executadas pelos testes.
- **Branch Coverage:** percentual de caminhos de decisão executados, como condições `if/else`.

A cobertura indica quais partes do código foram executadas durante os testes; não representa, isoladamente, uma garantia de ausência de defeitos. Os percentuais são um retrato da execução indicada acima e podem mudar conforme o código e os testes forem atualizados.

A pasta `TestResults/` contém artefatos gerados e deve permanecer fora do controle de versão. Para evitar misturar resultados de execuções anteriores, remova a pasta antes de gerar uma nova coleta:

```bash
rm -rf TestResults
```

## Como executar

### Pré-requisitos

- .NET SDK 10.
- Git para clonar o repositório.

### Restaurar e compilar

Na raiz do repositório:

```bash
dotnet restore
dotnet build HomeTask.slnx
```

### Iniciar a API

Em um terminal:

```bash
dotnet run --project HomeTask.Api/HomeTask.Api.csproj --no-launch-profile
```

### Iniciar o frontend

Em outro terminal:

```bash
dotnet run --project HomeTask.Front/HomeTask.Front.csproj
```

### Endereços locais

- **Frontend:** http://localhost:5095
- **API:** http://localhost:5000
- **Swagger:** http://localhost:5000/swagger

O frontend utiliza a configuração `ApiSettings:BaseUrl` em `HomeTask.Front/appsettings.json` para localizar a API. Caso as portas sejam alteradas no ambiente local, atualize essa configuração de acordo.

## Próximas evoluções

Consulte as issues e o planejamento do repositório para acompanhar as próximas melhorias.
