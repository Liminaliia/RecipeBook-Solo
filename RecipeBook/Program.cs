using System;
using RecipeBook.Services;

namespace RecipeBook
{
    class Program
    {
        static void Main(string[] args)
        {
            var service = new RecipeService();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Книга рецептов ===");
                Console.WriteLine("1. Добавить рецепт");
                Console.WriteLine("2. Показать все рецепты");
                Console.WriteLine("3. Изменить описание");
                Console.WriteLine("4. Найти по названию");
                Console.WriteLine("5. Удалить рецепт");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AddRecipe(service);
                        break;
                    case "2":
                        ShowAll(service);
                        break;
                    case "3":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "4":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "5":
                        Console.WriteLine("Функция ещё не реализована");
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
        }

        static void AddRecipe(RecipeService service)
        {
            Console.Write("Название рецепта: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("✗ Название не может быть пустым.");
                return;
            }

            Console.Write("Описание приготовления: ");
            string? description = Console.ReadLine() ?? string.Empty;

            var recipe = service.Add(name, description);
            Console.WriteLine($"✓ Рецепт добавлен с ID {recipe.Id}.");
        }

        static void ShowAll(RecipeService service)
        {
            var recipes = service.GetAll();
            if (recipes.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            Console.WriteLine("\n--- Рецепты ---");
            foreach (var r in recipes)
            {
                Console.WriteLine($"{r}");
                Console.WriteLine($"   {r.Description}");
            }
        }
    }
}
