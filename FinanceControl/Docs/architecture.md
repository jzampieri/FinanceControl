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
