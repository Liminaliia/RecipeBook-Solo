# Книга рецептов (RecipeBook)

Консольное приложение на C# (.NET) для управления коллекцией рецептов.

## Автор

ФИО: Арина [Фамилия Отчество]
GitHub: [@Liminaliia](https://github.com/Liminaliia)

## Описание

Приложение хранит рецепты в оперативной памяти (List<Recipe>).
Каждый рецепт имеет уникальный ID, название и описание приготовления.
Данные не сохраняются между запусками.

## Реализованный функционал (Блок 1)

| № | Операция | Метод |
|---|----------|-------|
| 1 | Добавить рецепт | RecipeService.Add |
| 2 | Показать список | RecipeService.GetAll |
| 3 | Изменить описание | RecipeService.UpdateDescription |
| 4 | Найти по названию | RecipeService.FindByName |
| 5 | Удалить рецепт | RecipeService.Delete |

## Структура проекта

    RecipeBook-Solo/
    ├── README.md
    └── RecipeBook/
        ├── Models/Recipe.cs
        ├── Services/RecipeService.cs
        └── Program.cs

## Сборка и запуск

    dotnet build RecipeBook/RecipeBook.csproj
    dotnet run --project RecipeBook/RecipeBook.csproj

## Связанные задачи

- Issue #1 → PR #1 → ветка feature/recipe-create-list
- Issue #2 → PR #2 → ветка feature/recipe-edit-search-delete
