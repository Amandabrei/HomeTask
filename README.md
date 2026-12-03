# HomeTask

API REST desenvolvida com **C# e ASP.NET Core** para gerenciamento de tarefas e organização familiar.

A aplicação permite cadastrar membros da família, criar tarefas e atribuí-las aos integrantes.

## Tecnologias

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger / OpenAPI
- Injeção de dependência

## Estrutura da solução

```text
HomeTask/
├── HomeTask.Api/
│   ├── Controllers/
│   ├── Middlewares/
│   ├── Properties/
│   ├── Program.cs
│   └── HomeTask.Api.csproj
├── HomeTask.Core/
│   ├── Domain/
│   │   └── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   ├── Models/
│   │   ├── Requests/
│   │   └── Responses/
│   └── Services/
├── HomeTask.Infra/
│   ├── Data/
│   │   └── HomeTaskDbContext.cs
│   └── Repositories/
├── HomeTask.slnx
└── .gitignore
```

### Responsabilidades

- **HomeTask.Api:** endpoints HTTP, controllers, middleware e configuração da aplicação.
- **HomeTask.Core:** entidades de domínio, enums, interfaces, modelos de requisição/resposta e regras de negócio.
- **HomeTask.Infra:** persistência com Entity Framework Core e implementação dos repositórios.

## Funcionalidades

- Cadastro, consulta, atualização e exclusão de membros da família.
- Cadastro, consulta, atualização e exclusão de tarefas.
- Associação de tarefas aos membros da família.
- Consulta de atribuições por tarefa e por membro.
- Validação e unicidade de e-mail.
- Logging de requisições HTTP e operações dos serviços.

## Endpoints

Base URL: `http://localhost:5000`

### FamilyMember

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/FamilyMember` | Lista os membros |
| GET | `/api/FamilyMember/{id}` | Consulta um membro |
| POST | `/api/FamilyMember` | Cadastra um membro |
| PUT | `/api/FamilyMember/{id}` | Atualiza um membro |
| DELETE | `/api/FamilyMember/{id}` | Exclui um membro |

### TaskList

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskList` | Lista as tarefas |
| GET | `/api/TaskList/{id}` | Consulta uma tarefa |
| POST | `/api/TaskList` | Cria uma tarefa |
| PUT | `/api/TaskList/{id}` | Atualiza uma tarefa |
| DELETE | `/api/TaskList/{id}` | Exclui uma tarefa |

### TaskAssignment

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskAssignment` | Lista as atribuições |
| GET | `/api/TaskAssignment/{id}` | Consulta uma atribuição |
| GET | `/api/TaskAssignment/task/{taskId}` | Lista atribuições por tarefa |
| GET | `/api/TaskAssignment/member/{familyMemberId}` | Lista atribuições por membro |
| POST | `/api/TaskAssignment` | Cria uma atribuição |
| PUT | `/api/TaskAssignment/{id}` | Atualiza uma atribuição |
| DELETE | `/api/TaskAssignment/{id}` | Exclui uma atribuição |

## Persistência

A aplicação utiliza SQLite com Entity Framework Core. O contexto `HomeTaskDbContext` configura as entidades `FamilyMember`, `TaskList` e `TaskAssignment`, incluindo seus relacionamentos e restrições de integridade.

O banco `HomeTask.db` é criado na inicialização da aplicação. O arquivo local do banco é ignorado pelo Git.

## Como executar

Pré-requisito: .NET SDK 10.

Na raiz do repositório:

```bash
dotnet restore
dotnet build HomeTask.slnx
dotnet run --project HomeTask.Api/HomeTask.Api.csproj --no-launch-profile
```

A API será disponibilizada em `http://localhost:5000`.

## Swagger

- Interface: [http://localhost:5000/swagger](http://localhost:5000/swagger)
- OpenAPI: [http://localhost:5000/swagger/v1/swagger.json](http://localhost:5000/swagger/v1/swagger.json)

## Testes

As validações atuais incluem build da solução e testes manuais dos endpoints pelo Swagger e Insomnia. A criação de um projeto de testes automatizados está prevista como próxima evolução.

## Próximas evoluções

- Criar testes automatizados.
- Implementar migrations do Entity Framework Core.
- Aprimorar o tratamento de erros e as regras de integridade referencial.
