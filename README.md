# HomeTask

Aplicação web para organização de tarefas domésticas e familiares. O projeto reúne uma API REST desenvolvida em ASP.NET Core e uma interface web em ASP.NET Core MVC, permitindo cadastrar integrantes da família, organizar listas de tarefas, realizar atribuições, acompanhar prazos e visualizar informações em um dashboard.

A aplicação utiliza PostgreSQL como banco de dados nos ambientes de desenvolvimento e produção. O SQLite é utilizado exclusivamente nos testes automatizados.

## Tecnologias

| Tecnologia | Utilização |
|---|---|
| C# | Linguagem principal |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core Web API | Construção da API REST |
| ASP.NET Core MVC | Desenvolvimento da interface web |
| Entity Framework Core 10 | Mapeamento objeto-relacional (ORM) |
| PostgreSQL 16 | Banco de dados para desenvolvimento e produção |
| Npgsql | Provider do Entity Framework Core para PostgreSQL |
| SQLite | Banco de dados isolado para testes automatizados |
| Swagger / OpenAPI | Documentação e testes dos endpoints |
| xUnit | Testes automatizados |
| Coverlet | Coleta de cobertura de código |
| Git e GitHub | Versionamento e colaboração |

## Arquitetura do projeto

O HomeTask utiliza uma arquitetura em camadas, separando as responsabilidades da aplicação para facilitar a manutenção, os testes e a evolução do sistema.

### Estrutura da solução

```text
HomeTask/
│
├── HomeTask.Api/
│   ├── Controllers/
│   ├── Middlewares/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── HomeTask.Core/
│   ├── Domain/
│   │   └── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   ├── Models/
│   └── Services/
│
├── HomeTask.Infra/
│   ├── Data/
│   │   ├── Migrations/
│   │   ├── MigraPostgreSQL/
│   │   └── Repositories/
│   └── ...
│
├── HomeTask.PostgreSqlMigrations/
│   └── Migrations/
│
├── HomeTask.Front/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   ├── wwwroot/
│   └── Program.cs
│
├── HomeTask.Tests/
│   ├── Api/
│   ├── Core/
│   ├── Infra/
│   ├── TestDoubles/
│   └── ...
│
├── HomeTask.slnx
└── README.md
```

### Responsabilidades das camadas

- **HomeTask.Api:** disponibiliza os endpoints REST, recebe as requisições HTTP, realiza a comunicação com os serviços e contém o middleware de logging.
- **HomeTask.Core:** concentra as entidades de domínio, interfaces, modelos, enums e regras de negócio.
- **HomeTask.Infra:** implementa a persistência de dados, o acesso ao banco e os repositórios utilizando Entity Framework Core.
- **HomeTask.PostgreSqlMigrations:** mantém as migrations específicas do PostgreSQL, separadas das migrations do SQLite.
- **HomeTask.Front:** disponibiliza a interface web em ASP.NET Core MVC e consome a API por meio de serviços HTTP.
- **HomeTask.Tests:** reúne os testes automatizados das camadas da aplicação, utilizando xUnit e banco SQLite isolado.

### Diagrama da arquitetura

```mermaid
flowchart TB
    User[Usuário]
    Front[HomeTask.Front<br/>ASP.NET Core MVC]
    Api[HomeTask.Api<br/>Controllers e Middleware]
    Core[HomeTask.Core<br/>Entidades e Serviços]
    Infra[HomeTask.Infra<br/>Repositories e EF Core]
    PG[(PostgreSQL<br/>Development e Production)]
    SQLite[(SQLite<br/>Testes)]
    Tests[HomeTask.Tests<br/>xUnit e Coverlet]
    Migrations[HomeTask.PostgreSqlMigrations]

    User --> Front
    Front <-->|HTTP / JSON| Api
    Api --> Core
    Core --> Infra
    Infra --> PG
    Tests -.-> Api
    Tests -.-> Core
    Tests -.-> Infra
    Tests -.-> SQLite
    Migrations --> PG
```

## Funcionalidades

### Gestão de integrantes da família

- Cadastro de integrantes.
- Consulta de integrantes cadastrados.
- Atualização de informações.
- Exclusão ou desativação conforme as regras da aplicação.
- Validação de dados.
- Controle de informações de contato, incluindo telefone/WhatsApp.
- Verificação de duplicidade de dados quando aplicável.

### Gestão de tarefas

- Cadastro de tarefas.
- Consulta de tarefas.
- Atualização de informações.
- Controle de prazo e status.
- Organização das tarefas em listas.
- Consulta e acompanhamento das tarefas cadastradas.

### Atribuição de tarefas

- Associação de tarefas aos integrantes da família.
- Consulta das atribuições.
- Acompanhamento de tarefas atribuídas.
- Registro de conclusão e data correspondente.
- Validação da existência de tarefas e integrantes relacionados.

### Dashboard

A interface disponibiliza um dashboard para facilitar o acompanhamento das informações da aplicação, apresentando dados relacionados às tarefas e à organização familiar.

### Paginação, filtros, pesquisa e ordenação

As consultas paginadas permitem trabalhar com conjuntos maiores de registros, oferecendo recursos de:

- Paginação de resultados.
- Controle da quantidade de registros por página.
- Pesquisa por critérios disponíveis.
- Filtragem de informações.
- Ordenação dos resultados.
- Retorno de metadados de paginação.

### Integração com WhatsApp

A aplicação disponibiliza integração por meio do recurso WhatsApp Click to Chat, permitindo iniciar uma conversa com o contato associado ao integrante da família.

A funcionalidade utiliza o mecanismo de abertura de conversa do WhatsApp, sem depender de n8n ou de uma integração com API oficial do WhatsApp Business.

## Backend e API REST

A API foi desenvolvida com ASP.NET Core Web API e organiza as operações por meio de controllers, serviços e repositórios.

Os controllers recebem as requisições HTTP, os serviços executam as regras de negócio e os repositórios realizam o acesso aos dados.

### Principais recursos

| Recurso | Rota base | Responsabilidade |
|---|---|---|
| Integrantes | `/api/FamilyMember` | Gerenciamento dos integrantes da família |
| Listas de tarefas | `/api/TaskList` | Gerenciamento das tarefas |
| Atribuições | `/api/TaskAssignment` | Associação de tarefas aos integrantes |

### Endpoints

#### FamilyMember

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/FamilyMember` | Consulta os integrantes |
| GET | `/api/FamilyMember/paged` | Consulta paginada dos integrantes |
| GET | `/api/FamilyMember/{id}` | Consulta um integrante pelo identificador |
| POST | `/api/FamilyMember` | Cadastra um integrante |
| PUT | `/api/FamilyMember/{id}` | Atualiza um integrante |
| DELETE | `/api/FamilyMember/{id}` | Remove um integrante |

#### TaskList

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskList` | Consulta as tarefas |
| GET | `/api/TaskList/paged` | Consulta paginada das tarefas |
| GET | `/api/TaskList/{id}` | Consulta uma tarefa pelo identificador |
| POST | `/api/TaskList` | Cadastra uma tarefa |
| PUT | `/api/TaskList/{id}` | Atualiza uma tarefa |
| DELETE | `/api/TaskList/{id}` | Remove uma tarefa |
| PATCH | `/api/TaskList/{id}/status` | Atualiza o status da tarefa |

#### TaskAssignment

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskAssignment` | Consulta as atribuições |
| GET | `/api/TaskAssignment/paged` | Consulta paginada das atribuições |
| GET | `/api/TaskAssignment/{id}` | Consulta uma atribuição pelo identificador |
| GET | `/api/TaskAssignment/task/{taskId}` | Consulta atribuições de uma tarefa |
| GET | `/api/TaskAssignment/member/{familyMemberId}` | Consulta atribuições de um integrante |
| POST | `/api/TaskAssignment` | Cria uma atribuição |
| PUT | `/api/TaskAssignment/{id}` | Atualiza uma atribuição |
| DELETE | `/api/TaskAssignment/{id}` | Remove uma atribuição |

### Códigos HTTP

A API utiliza os códigos HTTP de acordo com o resultado das operações:

| Código | Significado | Utilização |
|---|---|---|
| 200 | OK | Consulta ou atualização realizada com sucesso |
| 201 | Created | Registro criado com sucesso |
| 204 | No Content | Operação concluída sem conteúdo de retorno |
| 400 | Bad Request | Dados inválidos ou requisição incorreta |
| 404 | Not Found | Registro não encontrado |
| 500 | Internal Server Error | Erro interno inesperado |

Os controllers documentam os possíveis retornos utilizando atributos como `ProducesResponseType`, informando os tipos de resposta e os respectivos códigos HTTP.

### Documentação Swagger

A documentação da API é disponibilizada pelo Swagger durante a execução em ambiente de desenvolvimento:

`http://localhost:5000/swagger`

O Swagger permite visualizar os endpoints, os parâmetros, os modelos de entrada e saída e realizar requisições para validar o comportamento da API.

## Frontend

O frontend foi desenvolvido utilizando ASP.NET Core MVC e realiza a comunicação com o backend por meio de requisições HTTP.

### Organização

- **Controllers:** recebem as requisições da interface e coordenam as operações.
- **Models:** representam os dados utilizados nas telas.
- **Services:** encapsulam a comunicação HTTP com a API.
- **Views:** disponibilizam as páginas e os componentes da interface.
- **wwwroot:** concentra os arquivos estáticos, como CSS, JavaScript e imagens.

A URL da API é configurada por meio da propriedade `ApiSettings:BaseUrl`, permitindo separar a configuração local da configuração de produção.

## Persistência de dados

A aplicação utiliza Entity Framework Core para o mapeamento das entidades e o gerenciamento da persistência.

O provider utilizado depende do ambiente de execução.

| Ambiente | Banco de dados | Connection string |
|---|---|---|
| Testing | SQLite | Configuração isolada dos testes |
| Development | PostgreSQL local | `ConnectionStrings:PostgreSqlLocal` |
| Production | PostgreSQL hospedado na MonsterASP.NET | `ConnectionStrings:PostgreSqlProduction` |

### PostgreSQL

O PostgreSQL é utilizado como banco principal nos ambientes de desenvolvimento e produção.

No ambiente local, o banco é executado em um container próprio no Rancher Desktop, utilizando PostgreSQL 16.

A aplicação utiliza o provider Npgsql para Entity Framework Core.

O banco local utiliza:

- Database: `hometask`
- Usuário: `hometask_user`
- Porta externa: `5436`
- Porta interna do PostgreSQL: `5432`

A senha é armazenada fora do repositório, por meio de User Secrets.

Na produção, a aplicação utiliza uma connection string específica para o PostgreSQL hospedado na MonsterASP.NET. A configuração deve ser fornecida por um mecanismo seguro de configuração, sem inserir credenciais no código ou no repositório.

### SQLite

O SQLite permanece disponível exclusivamente para os testes automatizados.

Cada cenário de teste utiliza uma base isolada, evitando dependência do banco PostgreSQL local ou de produção.

O banco SQLite original e seus backups são preservados separadamente. Não existe migração automática dos registros do SQLite para o PostgreSQL.

### Migrations

As migrations são separadas por provider para evitar incompatibilidades entre SQLite e PostgreSQL.

- **SQLite:** migrations mantidas em `HomeTask.Infra/Data/Migrations`.
- **PostgreSQL:** migrations mantidas no projeto `HomeTask.PostgreSqlMigrations`.

A API não executa migrations automaticamente durante sua inicialização. A aplicação do esquema é realizada manualmente e de forma controlada.

#### Criar uma migration para PostgreSQL

No ambiente Development, com a connection string `PostgreSqlLocal` configurada:

```bash
dotnet ef migrations add NomeDaMigration \
  --project HomeTask.PostgreSqlMigrations/HomeTask.PostgreSqlMigrations.csproj \
  --startup-project HomeTask.Api/HomeTask.Api.csproj \
  --context HomeTaskDbContext
```

#### Aplicar migrations no PostgreSQL local

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update \
  --project HomeTask.PostgreSqlMigrations/HomeTask.PostgreSqlMigrations.csproj \
  --startup-project HomeTask.Api/HomeTask.Api.csproj \
  --context HomeTaskDbContext
```

#### Criar uma migration para SQLite

As migrations do SQLite devem ser criadas utilizando o projeto `HomeTask.Infra` e sua configuração específica:

```bash
dotnet ef migrations add NomeDaMigration \
  --project HomeTask.Infra/HomeTask.Infra.csproj \
  --startup-project HomeTask.Api/HomeTask.Api.csproj \
  --context HomeTaskDbContext \
  --output-dir Data/Migrations
```

As migrations de um provider não devem ser aplicadas no outro.

### Configuração de segredos

No ambiente Development, as credenciais do PostgreSQL são armazenadas com .NET User Secrets.

Exemplo de configuração:

```bash
dotnet user-secrets set "ConnectionStrings:PostgreSqlLocal" \
  "Host=localhost;Port=5436;Database=hometask;Username=hometask_user;Password=SUA_SENHA;SSL Mode=Disable" \
  --project HomeTask.Api/HomeTask.Api.csproj
```

Substitua `SUA_SENHA` localmente pela senha configurada no PostgreSQL. Não compartilhe nem versione esse valor.

A connection string de produção deve ser configurada diretamente no ambiente de hospedagem, utilizando configuração segura.

## Como executar localmente

### Pré-requisitos

- .NET SDK 10.
- Visual Studio 2022 ou superior com suporte ao .NET 10.
- Rancher Desktop.
- Docker CLI disponível pelo Rancher Desktop.
- PostgreSQL 16 para desenvolvimento local.

### 1. Iniciar o banco PostgreSQL

Abra o Rancher Desktop e confirme que o container `hometask-postgres` está em execução e saudável.

Para verificar:

```bash
docker ps
```

O container utilizado pelo HomeTask é independente dos containers dos demais projetos.

### 2. Configurar a connection string

Caso ainda não esteja configurada, utilize .NET User Secrets para armazenar `ConnectionStrings:PostgreSqlLocal`, conforme a seção de configuração de segredos.

### 3. Aplicar as migrations

Antes de iniciar a API pela primeira vez, aplique manualmente as migrations do PostgreSQL:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update \
  --project HomeTask.PostgreSqlMigrations/HomeTask.PostgreSqlMigrations.csproj \
  --startup-project HomeTask.Api/HomeTask.Api.csproj \
  --context HomeTaskDbContext
```

### 4. Executar a aplicação pelo Visual Studio

1. Abra o Rancher Desktop e confirme que o PostgreSQL está saudável.
2. Abra a solução `HomeTask.slnx` no Visual Studio.
3. Selecione `HomeTask.Front` como projeto de inicialização.
4. Pressione `F5` para iniciar o frontend.
5. Com o frontend em execução, clique com o botão direito no projeto `HomeTask.Api`.
6. Selecione **Depurar → Iniciar Nova Instância**.
7. A API será iniciada separadamente e disponibilizará o Swagger.

### URLs locais

| Aplicação | Endereço |
|---|---|
| Frontend HTTPS | `https://localhost:7028` |
| Frontend HTTP | `http://localhost:5095` |
| API | `http://localhost:5000` |
| Swagger | `http://localhost:5000/swagger` |

O frontend utiliza `ApiSettings:BaseUrl` para localizar a API. No ambiente local, essa configuração aponta para `http://localhost:5000/`.

### Executar pelo terminal

Também é possível executar os projetos separadamente.

API:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run \
  --project HomeTask.Api/HomeTask.Api.csproj \
  --no-launch-profile
```

Frontend, em outro terminal:

```bash
dotnet run --project HomeTask.Front/HomeTask.Front.csproj
```

## Logging e observabilidade

O projeto possui logging implementado para facilitar o acompanhamento da execução e a identificação de problemas.

### Middleware de requisições

O `RequestLoggingMiddleware` registra informações das requisições HTTP, incluindo:

- Método HTTP.
- Caminho acessado.
- Código de status da resposta.
- Duração da requisição.
- TraceId para rastreabilidade.
- Data e horário do registro.

### Logs nas camadas

Os serviços utilizam `ILogger` para registrar informações relevantes durante a execução das regras de negócio e operações.

Os registros contemplam eventos de execução, validações, resultados, advertências e erros, conforme o contexto de cada operação.

### Níveis de log

| Nível | Finalidade |
|---|---|
| Debug | Detalhes úteis para investigação durante o desenvolvimento |
| Information | Eventos relevantes e operações realizadas |
| Warning | Situações inesperadas ou condições que exigem atenção |
| Error | Falhas e exceções durante a execução |

A configuração dos níveis de logging é realizada nos arquivos de configuração de cada ambiente.

O objetivo é proporcionar rastreabilidade das requisições e facilitar a análise de falhas sem expor senhas, tokens ou outros dados sensíveis.

## Testes automatizados

O projeto possui um conjunto de testes automatizados implementado com xUnit.

Os testes abrangem as principais camadas da aplicação:

- **API:** controllers, respostas HTTP, validações e middleware.
- **Core:** serviços e regras de negócio.
- **Infra:** repositórios e persistência.
- **Banco de dados:** cenários com SQLite isolado.
- **Inicialização:** validações relacionadas à configuração dos ambientes.

Os testes utilizam doubles e bancos isolados quando necessário, evitando dependência de uma instância real do PostgreSQL.

### Executar os testes

Na raiz do repositório:

```bash
dotnet test HomeTask.slnx
```

### Executar os testes com cobertura

```bash
dotnet test HomeTask.slnx \
  --collect:"XPlat Code Coverage" \
  --results-directory TestResults/FinalValidation
```

Os resultados de cobertura são gerados em formato Cobertura XML dentro do diretório `TestResults`.

### Resultado da última validação

Validação executada em **17/12/2026**:

| Indicador | Resultado |
|---|---:|
| Testes executados | 249 |
| Testes aprovados | 249 |
| Testes com falha | 0 |
| Testes ignorados | 0 |
| Cobertura de linhas | 97,97% |
| Cobertura de branches | 93,85% |

Detalhamento da cobertura:

- Linhas cobertas: 2.808 de 2.866.
- Branches cobertos: 229 de 244.

Os resultados superam a meta estabelecida de 90% de cobertura de linhas e branches.

## Build e validação da solução

Para validar a compilação de todos os projetos:

```bash
dotnet build HomeTask.slnx
```

A última validação da solução foi concluída com sucesso, contemplando os seis projetos:

- HomeTask.Core
- HomeTask.Infra
- HomeTask.Front
- HomeTask.PostgreSqlMigrations
- HomeTask.Api
- HomeTask.Tests

## Segurança e boas práticas

- Credenciais armazenadas fora do código-fonte.
- Uso de .NET User Secrets no ambiente local.
- Configurações específicas por ambiente.
- Separação entre banco de desenvolvimento, produção e testes.
- Migrations separadas por provider.
- Não execução automática de migrations durante a inicialização da API.
- Validação de dados nas operações.
- Tratamento de exceções e respostas HTTP apropriadas.
- Logging para rastreabilidade e diagnóstico.
- Arquivos de banco, backups, segredos e certificados excluídos do versionamento por meio do `.gitignore`.

## Próximas evoluções

O projeto pode evoluir continuamente com melhorias de interface, experiência do usuário, segurança, monitoramento, novas funcionalidades e aprimoramentos de desempenho.

Consulte as issues e o planejamento do repositório para acompanhar as próximas melhorias.

## Autora

Projeto desenvolvido como parte da evolução prática em desenvolvimento de software, com foco em C#, .NET, arquitetura em camadas, APIs REST, persistência de dados, testes automatizados e boas práticas de engenharia de software.