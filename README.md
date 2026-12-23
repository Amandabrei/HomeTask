# HomeTask

Aplicação web para gerenciamento de tarefas domésticas, permitindo cadastrar integrantes da família, organizar tarefas, atribuí-las às pessoas responsáveis e acompanhar sua execução por meio de um dashboard.

O projeto foi desenvolvido com **ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core e PostgreSQL**, utilizando uma arquitetura em camadas para separar as responsabilidades da aplicação.

<p align="center">
  <strong>Aplicação em produção:</strong>
  <a href="https://hometask-api.runasp.net">Acessar HomeTask</a>
</p>

---

## Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core MVC | Interface web |
| ASP.NET Core Web API | Endpoints REST |
| Razor Views | Renderização das páginas |
| Bootstrap | Layout responsivo e componentes visuais |
| CSS | Estilização personalizada |
| Entity Framework Core 10 | Mapeamento objeto-relacional |
| PostgreSQL 16 | Banco de dados de desenvolvimento e produção |
| Npgsql | Provedor PostgreSQL para EF Core |
| SQLite | Banco utilizado nos testes automatizados |
| Swagger / OpenAPI | Documentação e testes dos endpoints |
| xUnit | Testes automatizados |
| Coverlet | Análise de cobertura de testes |
| Git / GitHub | Controle de versão |

---

## Arquitetura do projeto

O HomeTask utiliza uma arquitetura em camadas, separando a interface, as regras de negócio e o acesso aos dados.

A aplicação **HomeTask.Front é o projeto de inicialização e o host principal**. A interface MVC e os endpoints da API são executados dentro da mesma aplicação, sem a necessidade de iniciar dois processos separados.

### Fluxo da aplicação

```mermaid
flowchart TD
    U[Usuário] --> F[HomeTask.Front - Host principal]

    F --> MVC[Controllers MVC]
    F --> API[Controllers da API]

    MVC --> FS[Serviços do Front]
    FS --> CS[Serviços do Core]

    API --> CS

    CS --> RI[Interfaces dos Repositórios]
    RI --> IR[HomeTask.Infra]

    IR --> DB[Entity Framework Core]
    DB --> PG[(PostgreSQL)]

    F --> SW[Swagger / OpenAPI]
```

Os serviços do Front funcionam como adaptadores entre os Controllers MVC e os serviços do Core. Eles não precisam realizar chamadas HTTP para uma segunda aplicação: as operações são executadas diretamente na mesma aplicação.

Os Controllers da API também utilizam os serviços do Core, mantendo as regras de negócio centralizadas.

### Projetos da solução

| Projeto | Responsabilidade |
|---|---|
| `HomeTask.Core` | Entidades, enums, interfaces, modelos e regras de negócio |
| `HomeTask.Infra` | Contexto do Entity Framework, repositórios e persistência |
| `HomeTask.PostgreSqlMigrations` | Migrations específicas do PostgreSQL |
| `HomeTask.Api` | Controllers REST, middleware e extensões de configuração da API |
| `HomeTask.Front` | Aplicação MVC, interface web e host principal |
| `HomeTask.Tests` | Testes automatizados da solução |

---

## Organização das camadas

### HomeTask.Core

Contém o núcleo da aplicação, sem depender diretamente da interface ou do banco de dados.

Responsabilidades:

- Definição das entidades do domínio.
- Definição dos enums e estados das tarefas.
- Interfaces dos repositórios.
- Modelos de requisição e resposta.
- Serviços com as regras de negócio.
- Validações e operações relacionadas aos integrantes, tarefas e atribuições.

### HomeTask.Infra

Responsável pela implementação do acesso aos dados.

Responsabilidades:

- `HomeTaskDbContext`, responsável pelo mapeamento das entidades.
- Implementação dos repositórios.
- Configurações do Entity Framework Core.
- Persistência e consultas ao banco de dados.
- Configuração dos provedores de banco de dados.

Os serviços do Core dependem das interfaces dos repositórios. A camada de infraestrutura implementa essas interfaces.

### HomeTask.Api

Contém os recursos relacionados à API REST.

Responsabilidades:

- Controllers dos recursos da aplicação.
- Recebimento e processamento das requisições HTTP.
- Retorno dos códigos de status e respostas HTTP.
- Integração com os serviços do Core.
- Middleware de logging.
- Extensões de configuração e integração com o host principal.

Os endpoints da API são disponibilizados pelo host principal, iniciado pelo projeto `HomeTask.Front`.

### HomeTask.Front

É a aplicação principal e responsável pela interface web.

Responsabilidades:

- Controllers MVC.
- Models e ViewModels.
- Serviços que conectam as operações da interface aos serviços do Core.
- Views Razor.
- Layout e navegação.
- Integração com Bootstrap.
- CSS e JavaScript personalizados.

### HomeTask.PostgreSqlMigrations

Projeto separado para manter as migrations específicas do PostgreSQL.

Essa separação permite manter as configurações e o histórico de migrações do PostgreSQL organizados, sem misturá-los com as configurações utilizadas pelo SQLite nos testes.

### HomeTask.Tests

Contém os testes automatizados da solução, cobrindo regras de negócio, Controllers, repositórios, persistência, configurações e cenários de integração.

---

## Modelo de domínio

O sistema possui três entidades principais:

### FamilyMember

Representa um integrante da família.

Principais informações:

- Nome.
- E-mail, opcional.
- WhatsApp, opcional.
- Identificador.

O sistema realiza validações para evitar cadastros duplicados de nome, e-mail ou WhatsApp.

O número de WhatsApp é normalizado para armazenar somente os dígitos, respeitando o formato esperado.

### TaskList

Representa o cadastro de uma tarefa reutilizável.

Principais informações:

- Nome da tarefa.
- Descrição.
- Data de criação.
- Indicador de atividade.

Uma tarefa cadastrada pode ser utilizada em várias atribuições.

O cadastro da tarefa não determina o prazo nem o status de sua execução.

### TaskAssignment

Representa uma atribuição concreta de uma tarefa a um integrante da família.

Principais informações:

- Tarefa relacionada (`TaskListId`).
- Integrante responsável (`FamilyMemberId`).
- Data da atribuição (`AssignedAt`).
- Prazo (`DueDate`).
- Status (`Status`).
- Data de conclusão (`CompletedAt`).

O prazo e o status pertencem à atribuição, permitindo que uma mesma tarefa seja atribuída a pessoas diferentes, com prazos e situações independentes.

### Relacionamentos

```mermaid
erDiagram
    FamilyMember ||--o{ TaskAssignment : recebe
    TaskList ||--o{ TaskAssignment : possui

    FamilyMember {
        int Id
        string Name
        string Email
        string Whatsapp
    }

    TaskList {
        int Id
        string NameTask
        string Description
        datetime CreatedAt
        bool IsActive
    }

    TaskAssignment {
        int Id
        int TaskListId
        int FamilyMemberId
        datetime AssignedAt
        date DueDate
        int Status
        datetime CompletedAt
    }
```

---

## Funcionalidades

### Integrantes da família

- Cadastro de integrantes.
- Edição de dados.
- Consulta dos integrantes cadastrados.
- Exclusão de integrantes, respeitando os relacionamentos existentes.
- Validação de nomes, e-mails e números de WhatsApp duplicados.

### Cadastro de tarefas

- Cadastro de tarefas reutilizáveis.
- Edição de nome e descrição.
- Ativação e desativação de tarefas.
- Consulta de tarefas cadastradas.
- Paginação, filtros e ordenação.

### Atribuições de tarefas

- Atribuição de uma tarefa a um integrante.
- Definição de prazo individual.
- Acompanhamento do status de execução.
- Conclusão e reabertura de atribuições.
- Cancelamento de atribuições.
- Consulta das atribuições cadastradas.

Os status disponíveis são:

| Status | Descrição |
|---|---|
| Pending | Tarefa pendente |
| InProgress | Tarefa em andamento |
| Completed | Tarefa concluída |
| Canceled | Tarefa cancelada |

### Dashboard

O dashboard apresenta uma visão geral da organização das tarefas.

Indicadores:

- Total de tarefas.
- Tarefas concluídas.
- Tarefas pendentes.
- Tarefas em andamento.
- Tarefas canceladas.
- Total de integrantes.

Também apresenta informações percentuais e agrupamentos para facilitar o acompanhamento da distribuição das tarefas.

### WhatsApp Click-to-Chat

Na tela de atribuições, existe a opção de iniciar uma conversa pelo WhatsApp com o integrante responsável.

A funcionalidade utiliza o link `wa.me`, com uma mensagem previamente preenchida.

Não existe integração com a API oficial do WhatsApp nem dependência de serviços externos de automação, como n8n.

A opção fica indisponível quando o integrante não possui número de WhatsApp cadastrado.

---

## Interface web

A interface foi desenvolvida utilizando ASP.NET Core MVC e Razor Views.

A organização segue a separação de responsabilidades do MVC:

- **Controllers:** recebem as ações realizadas pelo usuário e coordenam as operações.
- **Models / ViewModels:** transportam e organizam os dados apresentados nas páginas.
- **Views:** renderizam as telas utilizando Razor.

O Bootstrap é utilizado para estruturar os componentes visuais e facilitar a responsividade.

Também foi desenvolvido um conjunto de estilos próprios, utilizando classes com o prefixo `ht-`, para personalizar a identidade visual do HomeTask.

Os arquivos estáticos, como CSS e JavaScript, ficam organizados em `wwwroot`.

---

## API REST

A aplicação disponibiliza endpoints REST para os principais recursos do sistema.

Os Controllers da API recebem as requisições HTTP e encaminham as operações aos serviços do Core.

| Recurso | Operações |
|---|---|
| FamilyMember | Cadastro, consulta, atualização e exclusão de integrantes |
| TaskList | Cadastro, consulta, atualização e exclusão de tarefas |
| TaskAssignment | Cadastro, consulta, atualização e exclusão de atribuições |

A documentação dos endpoints pode ser consultada pelo Swagger, disponibilizado pelo mesmo host da aplicação.

### Tratamento de respostas HTTP

A API utiliza códigos HTTP para representar os resultados das operações.

| Código | Significado |
|---|---|
| 200 | Operação realizada com sucesso |
| 201 | Recurso criado |
| 204 | Operação concluída sem conteúdo de resposta |
| 400 | Requisição inválida |
| 404 | Recurso não encontrado |
| 409 | Conflito com o estado atual dos dados |
| 500 | Erro interno do servidor |

Exemplo de conflito: uma tarefa que possui atribuições não pode ser excluída antes da remoção dessas atribuições.

As respostas de erro utilizam ProblemDetails quando aplicável, permitindo apresentar informações estruturadas sobre o problema ocorrido.

---

## Banco de dados e persistência

O projeto utiliza Entity Framework Core para realizar o mapeamento entre as entidades C# e as tabelas do banco de dados.

### Provedores por ambiente

| Ambiente | Banco de dados |
|---|---|
| Testing | SQLite |
| Development | PostgreSQL local |
| Production | PostgreSQL configurado para produção |

O SQLite é utilizado exclusivamente nos testes automatizados. Os ambientes de desenvolvimento e produção utilizam PostgreSQL.

### PostgreSQL local

O banco de desenvolvimento é executado em um container Docker gerenciado pelo Rancher Desktop.

Configuração utilizada:

| Propriedade | Valor |
|---|---|
| Container | `hometask-postgres` |
| Porta externa | `5436` |
| Porta interna | `5432` |
| Banco de dados | `hometask` |
| Usuário | `hometask_user` |
| Volume | `hometask-postgres-data` |

O volume mantém os dados persistidos mesmo quando o container é reiniciado.

### Connection Strings

As connection strings são configuradas por ambiente.

No desenvolvimento local, são utilizadas as chaves:

- `ConnectionStrings:PostgreSqlLocal`
- `ConnectionStrings:PostgreSqlProduction`

Os valores locais devem ser armazenados com .NET User Secrets, evitando que credenciais sejam incluídas no repositório.

Em produção, a connection string deve ser fornecida por variável de ambiente ou pelo mecanismo de configuração seguro da hospedagem.

Não armazenar senhas ou connection strings com credenciais no Git.

---

## Migrations

As migrations são utilizadas para versionar a estrutura do banco de dados.

O projeto mantém separadas as migrations utilizadas para SQLite e PostgreSQL.

- `HomeTask.Infra`: migrations e configurações relacionadas ao SQLite.
- `HomeTask.PostgreSqlMigrations`: migrations específicas do PostgreSQL.

As migrations são aplicadas manualmente por meio do Entity Framework Core. A aplicação não executa automaticamente `Database.MigrateAsync()` ao iniciar.

Exemplo para atualizar o banco PostgreSQL local:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update \
  --project HomeTask.PostgreSqlMigrations/HomeTask.PostgreSqlMigrations.csproj \
  --startup-project HomeTask.Api/HomeTask.Api.csproj
```

A execução deve utilizar a connection string de desenvolvimento configurada nos User Secrets.

Antes de aplicar migrations em produção, é necessário revisar as alterações e garantir que exista um procedimento adequado de backup.

---

## Logging e monitoramento

O projeto utiliza `ILogger` para registrar informações relevantes durante a execução.

Foi implementado o `RequestLoggingMiddleware`, responsável por acompanhar o ciclo de vida das requisições HTTP.

O middleware registra informações como:

- Data e horário da requisição.
- Método HTTP.
- Caminho solicitado.
- Código de status da resposta.
- Duração do processamento.
- TraceId da requisição.

Os horários são registrados no formato:

`yyyy-MM-dd HH:mm:ss.fff`

O logging facilita a identificação de erros, o acompanhamento das requisições e a análise do comportamento da aplicação.

---

## Como executar localmente

### Pré-requisitos

- .NET SDK 10.
- Visual Studio ou VS Code.
- Rancher Desktop.
- PostgreSQL executado localmente pelo container configurado.
- .NET EF Core Tools.
- Git.

### 1. Iniciar o banco de dados

Abra o Rancher Desktop e aguarde a inicialização.

Verifique se o container `hometask-postgres` está em execução.

Não é necessário recriar o container se ele já estiver configurado e utilizando o volume persistente existente.

### 2. Configurar os User Secrets

Configure a connection string local utilizando a chave:

`ConnectionStrings:PostgreSqlLocal`

O valor deve apontar para o PostgreSQL local, utilizando a porta externa `5436`.

Não inclua credenciais diretamente no `appsettings.json`.

### 3. Aplicar as migrations

Caso o banco ainda não esteja atualizado, execute o comando de atualização das migrations PostgreSQL apresentado na seção anterior.

### 4. Iniciar a aplicação

Abra a solução `HomeTask.slnx` no Visual Studio.

Defina **HomeTask.Front** como projeto de inicialização.

Execute a aplicação com F5.

O Front será iniciado como host principal, disponibilizando também os endpoints da API.

**Não é necessário iniciar o HomeTask.Api como uma segunda instância.**

### 5. Acessar a aplicação e o Swagger

Utilize a URL apresentada pelo perfil de inicialização do `HomeTask.Front`.

Para acessar o Swagger, utilize o mesmo endereço da aplicação, acrescentando `/swagger`.

Exemplo:

```text
https://localhost:<porta>/swagger
```

A porta efetiva é a configurada no perfil de inicialização utilizado.

---

## Testes automatizados

A solução utiliza xUnit para validar o comportamento das principais camadas.

Os testes abrangem:

- Serviços e regras de negócio.
- Controllers da API.
- Controllers e serviços do Front.
- Repositórios.
- Persistência e integração com SQLite.
- Configurações do DbContext.
- Migrations e estrutura do modelo PostgreSQL.
- Cenários de validação e tratamento de erros.

O banco SQLite é utilizado para os testes, permitindo executar os cenários sem depender do PostgreSQL local.

### Executar os testes

Na raiz do repositório:

```bash
dotnet test HomeTask.slnx
```

### Executar os testes com cobertura

```bash
dotnet test HomeTask.slnx \
  --collect:"XPlat Code Coverage" \
  --results-directory TestResults/Coverage
```

Os relatórios de cobertura são gerados dentro da pasta `TestResults/Coverage`.

### Última validação registrada

Na última execução completa informada:

- **294 testes aprovados**
- **0 testes com falha**
- **0 testes ignorados**

Na análise consolidada de cobertura, incluindo o projeto Front, foram apresentados os seguintes resultados:

| Indicador | Cobertura |
|---|---:|
| Linhas | 74,33% |
| Branches | 29,45% |

A cobertura individual das camadas de API, Core, Infra e PostgreSqlMigrations ficou acima de 90% em linhas e branches.

A cobertura global é menor porque a interface MVC ainda possui uma quantidade menor de testes automatizados. A ampliação dos testes do Front pode ser realizada em uma etapa posterior.

Os números de cobertura são referências da última execução registrada e podem mudar conforme novos testes e alterações no código.

---

## Build

Para compilar toda a solução:

```bash
dotnet build HomeTask.slnx
```

Para executar os testes:

```bash
dotnet test HomeTask.slnx
```

Recomenda-se executar o build e os testes antes de realizar commits ou publicar alterações.

---

## Segurança e boas práticas

- Connection strings e credenciais não devem ser versionadas.
- Utilizar User Secrets no desenvolvimento local.
- Utilizar variáveis de ambiente ou configurações seguras em produção.
- Validar dados recebidos pela API.
- Centralizar as regras de negócio nos serviços do Core.
- Utilizar interfaces para desacoplar as regras de negócio da infraestrutura.
- Preservar os relacionamentos entre as entidades.
- Revisar migrations antes de aplicá-las em produção.

---

## Possíveis evoluções

- Ampliar a cobertura de testes do Front.
- Melhorar os recursos de acompanhamento e visualização do dashboard.
- Evoluir os recursos de notificação.
- Aprimorar a experiência da interface em dispositivos móveis.
- Evoluir o processo de publicação e hospedagem da aplicação.

---

## Autor e repositório

Projeto desenvolvido para gerenciamento de tarefas domésticas, com foco em organização, separação de responsabilidades, boas práticas de desenvolvimento e testes automatizados.

**GitHub:** https://github.com/Amandabrei/HomeTask
