# FinanceControl (C# / .NET 8 / EF Core / SQLite)

Aplicação Console para controle de despesas, desenvolvida em C#, como parte da Sprint 3.

## Alunos Participantes
Júlio César Zampieri RM98772 <br>
Gustavo Melo RM98809 <br>
Carlos Augusto Campos Ganzerli RM99840 <br>
Lucas Carlos Bandeira Teixeira RM98640 <br>
João Gabriel Dias RM99092 <br>



## Funcionalidades

* **Estrutura de classes** (Category, Expense) organizadas em camadas (Domain, Services, Infrastructure).
* **CRUD completo** usando Entity Framework Core com SQLite.
* **Manipulação de arquivos**:

  * Exportação de despesas em formato **JSON**.
  * Exportação de resumo em formato **TXT**.
* **Interface de console** com menu interativo.
* **Documentação** (README + diagrama em `/Docs`).
* **Arquitetura em diagramas** (Mermaid).

## Requisitos

* .NET 8 SDK instalado.
* Visual Studio 2022 (ou superior) ou Visual Studio Code.

## Como executar

1. Clone ou baixe este repositório.
2. Abra a solução no Visual Studio.
3. Restaure pacotes NuGet (isso ocorre automaticamente ao abrir).
4. Compile e rode o projeto:

   * `Ctrl + F5` no Visual Studio, ou
   * `dotnet run` via terminal, na pasta do `.csproj`.
5. O banco de dados `finance.db` será criado automaticamente na primeira execução.

## Estrutura de pastas

```
/Domain         -> Entidades (Category, Expense)
/Infrastructure -> DbContext (SQLite), Exportação de arquivos
/Services       -> Serviços e regras de negócio (CRUD)
/UI             -> Interface (console, Program.cs)
/Files          -> Saídas exportadas (JSON, TXT)
/Docs           -> Diagramas e documentação
```

## Menu de opções (console)

1. Listar categorias
2. Nova categoria
3. Editar categoria
4. Excluir categoria
5. Listar despesas
6. Nova despesa
7. Editar despesa
8. Excluir despesa
9. Exportar despesas (JSON)
10. Exportar resumo (TXT)
11. Sair

## Exportações

* Arquivo **despesas.json**: lista completa das despesas.
* Arquivo **resumo.txt**: relatório textual com totalizador.

Ambos ficam na pasta `/Files` criada automaticamente.

## Diagrama de arquitetura

Arquivo em `/Docs/architecture.md` com o diagrama em Mermaid:

```mermaid
classDiagram
    class Category {
        +int Id
        +string Name
        +string Description
    }

    class Expense {
        +int Id
        +DateTime Date
        +decimal Amount
        +string Description
        +int CategoryId
    }

    Category "1" -- "many" Expense : contém

    class AppDbContext {
        +DbSet<Category> Categories
        +DbSet<Expense> Expenses
    }

    class CategoryService {
        +GetAllAsync()
        +GetByIdAsync()
        +CreateAsync()
        +UpdateAsync()
        +DeleteAsync()
    }

    class ExpenseService {
        +GetAllAsync()
        +GetByIdAsync()
        +CreateAsync()
        +UpdateAsync()
        +DeleteAsync()
        +GetByCategoryAsync()
    }

    AppDbContext --> Category
    AppDbContext --> Expense
    CategoryService --> AppDbContext
    ExpenseService --> AppDbContext
```
