# HomeTask API

API REST desenvolvida com **C# e ASP.NET Core** para gerenciamento de tarefas e organização familiar.

O HomeTask permite cadastrar membros da família, criar tarefas e atribuí-las aos integrantes, facilitando a organização e o acompanhamento das atividades do dia a dia.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- Swagger / OpenAPI
- Injeção de Dependência
- Git e GitHub

## Arquitetura do projeto

O projeto utiliza uma organização em camadas, separando as responsabilidades para facilitar a manutenção e a evolução da aplicação.

```text
HomeTask/
│
├── HomeTask.Api/
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   └── HomeTask.Api.csproj
│
├── HomeTask.Core/
│   ├── Domain/
│   │   └── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   ├── Models/
│   │   ├── Requests/
│   │   └── Responses/
│   └── Services/
│
├── HomeTask.Infra/
│   ├── Data/
│   │   └── HomeTaskDbContext.cs
│   └── Repositories/
│
├── HomeTask.slnx
└── .gitignore
```

### Responsabilidades das camadas

- **API:** recebe as requisições HTTP por meio dos Controllers, encaminha as operações para a camada de serviços e retorna as respostas HTTP ao cliente.
- **Core:** concentra as entidades, enums, interfaces, modelos de requisição e resposta e regras de negócio da aplicação.
- **Infra:** contém o contexto do Entity Framework Core e as implementações dos repositórios responsáveis pelo acesso aos dados.

## Funcionalidades

### 1. Gerenciamento de membros da família

Permite cadastrar, consultar, atualizar e excluir membros da família.

Operações disponíveis:

- Cadastrar membro.
- Listar todos os membros.
- Consultar membro por ID.
- Atualizar membro.
- Excluir membro.
- Validar formato e unicidade do e-mail.

### 2. Gerenciamento de tarefas

Permite criar e administrar tarefas da família.

Operações disponíveis:

- Criar tarefa.
- Listar todas as tarefas.
- Consultar tarefa por ID.
- Atualizar tarefa.
- Excluir tarefa.

Cada tarefa possui nome, descrição, data de criação, prazo, status e indicador de atividade.

### 3. Atribuição de tarefas

Permite associar tarefas aos membros da família.

Operações disponíveis:

- Criar atribuição.
- Listar todas as atribuições.
- Consultar atribuição por ID.
- Consultar atribuições por tarefa.
- Consultar atribuições por membro da família.
- Atualizar atribuição.
- Excluir atribuição.

## Endpoints da API

Base URL: `http://localhost:5000`

### Gerenciamento de membros da família — FamilyMember

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/FamilyMember` | Lista todos os membros. |
| GET | `/api/FamilyMember/{id}` | Consulta um membro pelo ID. |
| POST | `/api/FamilyMember` | Cadastra um novo membro. |
| PUT | `/api/FamilyMember/{id}` | Atualiza os dados de um membro. |
| DELETE | `/api/FamilyMember/{id}` | Exclui um membro. |

### Gerenciamento de tarefas — TaskList

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskList` | Lista todas as tarefas. |
| GET | `/api/TaskList/{id}` | Consulta uma tarefa pelo ID. |
| POST | `/api/TaskList` | Cria uma nova tarefa. |
| PUT | `/api/TaskList/{id}` | Atualiza uma tarefa. |
| DELETE | `/api/TaskList/{id}` | Exclui uma tarefa. |

### Atribuição de tarefas — TaskAssignment

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/TaskAssignment` | Lista todas as atribuições. |
| GET | `/api/TaskAssignment/{id}` | Consulta uma atribuição pelo ID. |
| GET | `/api/TaskAssignment/task/{taskId}` | Lista as atribuições de uma tarefa. |
| GET | `/api/TaskAssignment/member/{familyMemberId}` | Lista as atribuições de um membro. |
| POST | `/api/TaskAssignment` | Cria uma atribuição de tarefa. |
| PUT | `/api/TaskAssignment/{id}` | Atualiza uma atribuição. |
| DELETE | `/api/TaskAssignment/{id}` | Exclui uma atribuição. |

### Status das tarefas

O status de uma tarefa pode assumir os seguintes valores:

- `0` — Pending (Pendente)
- `1` — InProgress (Em andamento)
- `2` — Completed (Concluída)
- `3` — Canceled (Cancelada)

## Persistência de dados

A aplicação utiliza **SQLite** como banco de dados e **Entity Framework Core** para o mapeamento objeto-relacional e acesso aos dados.

O contexto `HomeTaskDbContext` configura as entidades:

- `FamilyMember`
- `TaskList`
- `TaskAssignment`

Os repositórios utilizam o contexto para realizar operações de consulta, inclusão, atualização e exclusão.

### Relacionamentos e integridade

- Cada atribuição referencia uma tarefa e um membro da família.
- As chaves estrangeiras garantem a integridade dos relacionamentos.
- A exclusão de tarefas ou membros que possuam atribuições vinculadas é restringida pelo banco de dados.
- O e-mail dos membros possui restrição de unicidade, sem diferenciar letras maiúsculas e minúsculas.

### Localização do banco

O arquivo `HomeTask.db` é criado automaticamente na raiz do repositório durante a inicialização da aplicação.

A configuração utiliza `EnsureCreatedAsync()` para criar o banco e suas tabelas caso ainda não existam.

**Observação:** `EnsureCreatedAsync()` não substitui o sistema de migrations do Entity Framework Core para futuras alterações de estrutura do banco.

## Como executar o projeto

### Pré-requisitos

- .NET SDK 10.
- Visual Studio ou Visual Studio Code.
- Git (opcional, para clonar o repositório).

### 1. Clonar o repositório

```bash
git clone https://github.com/Amandabrei/HomeTask.git
```

### 2. Acessar a pasta do projeto

```bash
cd HomeTask
```

### 3. Restaurar as dependências

```bash
dotnet restore
```

### 4. Executar a aplicação

```bash
dotnet run --project HomeTask.Api/HomeTask.Api.csproj --no-launch-profile
```

A API será disponibilizada em:

`http://localhost:5000`

## Documentação da API — Swagger

Após iniciar a aplicação, acesse:

[http://localhost:5000/swagger](http://localhost:5000/swagger)

O Swagger permite visualizar os endpoints disponíveis, consultar parâmetros e executar requisições HTTP diretamente pela interface.

A especificação OpenAPI pode ser acessada em:

[http://localhost:5000/swagger/v1/swagger.json](http://localhost:5000/swagger/v1/swagger.json)

## Testes manuais

As operações da API são verificadas manualmente utilizando o **Insomnia** e o **Swagger**, permitindo validar as requisições, respostas e códigos HTTP.

## Próximas evoluções

- Implementar migrations do Entity Framework Core para evolução do esquema do banco.
- Desenvolver testes automatizados.
- Aprimorar o tratamento de erros e as regras de integridade referencial.
- Evoluir as validações e a documentação da API.

---

Desenvolvido como projeto de estudo para praticar desenvolvimento de APIs REST com C#, ASP.NET Core, Entity Framework Core e SQLite.