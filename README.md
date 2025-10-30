# NotesApp

Aplicação para criar, listar, editar e excluir notas de texto.

## Funcionalidades

- Cadastro de nota (Create)
- Edição de nota (Edit)
- Exclusão de nota com confirmação (Delete)
- Listagem de notas com ações (Index)
- Persistência em banco de dados via EF Core
- Testes unitários dos serviços de aplicação

## Arquitetura

- **NotesApp.Domain**: Entidades de domínio e contratos (ex.: `Note`, `INoteRepository`).
- **NotesApp.Application**: DTOs, validações e serviços de aplicação (ex.: `NoteService`, `NoteValidator`).
- **NotesApp.Infrastructure**: Acesso a dados com Entity Framework Core (`NotesDbContext`, repositórios, migrações).
- **NotesApp.WebUI**: Interface web (Razor Pages) e composição (DI, configurações, pipeline).
- **NotesApp.Tests**: Testes unitários do domínio/aplicação (xUnit/FluentAssertions, etc.).

## Stack técnica

- **Linguagem**: C# (.NET 9)
- **Framework Web**: ASP.NET Core Razor Pages
- **ORM**: Entity Framework Core
- **Banco de dados**: PostgreSQL
- **Testes**: xUnit 

## Pré-requisitos

- .NET SDK 9 instalado
- Conection String PostgreSQL 
- Opcional: `dotnet-ef` (CLI EF Core) para gerenciar migrações

Instale a CLI do EF Core caso necessário:

```bash
dotnet tool install --global dotnet-ef
```

## Configuração da connection string

Defina a connection string sob a chave `ConnectionStrings:DefaultConnection`.


- User Secrets — recomendado para ambiente local sem versionar segredo:

```bash
cd NotesApp.WebUI
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=NotesAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

A WebUI injeta o `NotesDbContext` usando essa connection string.

## Preparando o banco (migração inicial)

Antes de rodar a aplicação, aplique a migração inicial no banco de dados:

```bash
# na raiz do repositório
cd NotesApp.Infrastructure

# irá aplicar migrações pendentes 
dotnet ef database update
```


Observação: O projeto já inclui migrações (ex.: `Migrations/20251030161954_InitialCreate.cs`). Se a sua base estiver vazia, apenas o `database update` é suficiente.

## Como executar a aplicação WebUI

```bash
# restaurar dependências
dotnet restore

# executar a WebUI (Razor Pages)
dotnet run --project NotesApp.WebUI
```

A aplicação iniciará (por padrão) em `http://localhost:5000` ou `https://localhost:5001`.

## Como rodar os testes unitários

```bash
# executar todos os testes
dotnet test

# ou apenas o projeto de testes
dotnet test NotesApp.Tests/NotesApp.Tests.csproj
```

Opcionalmente, gerar relatório TRX:

```bash
dotnet test NotesApp.Tests/NotesApp.Tests.csproj -l trx
```

## Telas do sistema

- Tela inicial (Index): o sistema possui a tela inicial, na qual é exibida a listagem das notas com ações para editar e excluir, além do botão para incluir uma nova nota.

  ![Index](docs/screenshots/Lista%20de%20Registros.png)

- Incluir (Create): ao selecionar o botão de incluir, abre-se a tela de cadastro para informar a nota. Após salvar, a aplicação retorna à listagem.

  ![Create](docs/screenshots/Input.png)

- Editar (Edit): na listagem, ao clicar em editar para uma nota específica, é aberta a tela de edição permitindo alterar a nota e salvar as mudanças.

  ![Edit](docs/screenshots/Edit.png)

- Excluir (Delete): na listagem, ao clicar em excluir, é apresentada uma tela de confirmação. Confirmando, a nota é removida e a listagem é atualizada.

  ![Delete](docs/screenshots/Delete.png)

## Screenshot dos testes unitários

A seguir, captura da execução dos testes unitários com sucesso (resultado esperado ao rodar `dotnet test`):

![Tests](docs/screenshots/Testes%20Unit%C3%A1rios.png)

## Screenshot da tabela no banco de dados

A seguir, captura da tabela de notas criada no banco de dados (visualização no client de sua preferência):

![DB Table](docs/screenshots/DataBase.png)
