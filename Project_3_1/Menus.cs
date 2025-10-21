using CSJsonParser;
using System;

namespace Project_3_1
{
    /// <summary>
    /// Содержит Меню для выбора действий 
    /// </summary>
    internal class Menus
    {
        /// <summary>
        /// Начальное меню
        /// </summary>
        internal static void Menu()
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Ввод данных.");
            Console.WriteLine("2. Отфильтровать данные.");
            Console.WriteLine("3. Отсортировать данные.");
            Console.WriteLine("4. Найти ритуал по его id.");
            Console.WriteLine("5. Вывести данные.");
            Console.WriteLine("6. Выйти из программы.");
        }

        /// <summary>
        /// Меню ввода
        /// </summary>
        internal static void Menu1()
        {
            Console.WriteLine("Ввод данных:");
            Console.WriteLine("1. Через консоль.");
            Console.WriteLine("2. Из файла.");
        }

        /// <summary>
        /// Меню для вывода
        /// </summary>
        internal static void Menu2()
        {
            Console.WriteLine("Вывод данных:");
            Console.WriteLine("1. В файл.");
            Console.WriteLine("2. Через консоль.");
        }

        /// <summary>
        /// Меню выбора поля
        /// </summary>
        internal static void Menu3()
        {
            Console.WriteLine("Выберите поле, которое вы хотите отсортировать");
            Console.WriteLine("1. ID");
            Console.WriteLine("2. Label");
            Console.WriteLine("3. Comments");
            Console.WriteLine("4. Description");
        }

        /// <summary>
        /// Менб выюора направления
        /// </summary>
        internal static void Menu4()
        {
            Console.WriteLine("Выберите направление сортировки");
            Console.WriteLine("1. По алфавиту");
            Console.WriteLine("2. В обратном порядке");
        }

        /// <summary>
        /// Меню для фильтрации
        /// </summary>
        internal static void Menu5()
        {
            Console.WriteLine("Выберите поле, которое вы хотите отфильтровать");
            Console.WriteLine("1. ID");
            Console.WriteLine("2. Label");
            Console.WriteLine("3. Comments");
            Console.WriteLine("4. Description");
        }

        /// <summary>
        /// Осуществляет выбор направления фильтрации
        /// </summary>
        /// <param name="choice">Выбор пользователя</param>
        /// <param name="rituals">Лист ритуалов</param>
        /// <param name="field">Делегат для выбора поля</param>
        /// <returns></returns>
        internal static bool ChoiceSort(string? choice, List<Rituals> rituals, Func<Rituals, string> field)
        {
            List<Rituals> rituals_result = new List<Rituals>();
            Method3 method3 = new Method3();
            if (choice == "1")
            {
                rituals_result = method3.SortFieldInOrder(rituals, field);
                OutResult(rituals_result);
                return false;
            }
            else if (choice == "2")
            {
                rituals_result = method3.SortFieldInReverse(rituals, field);
                OutResult(rituals_result);
                return false;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Попробуйте еще раз:");
                return true;
            }
        }

        /// <summary>
        /// Осуществляет выбор для вывода в консоль
        /// </summary>
        /// <param name="rituals">Лист ритуалов, которые нужно вывести</param>
        internal static void OutResult(List<Rituals> rituals)
        {
            bool check = true;
            while (check)
            {
                Menu2();
                string? answer = Console.ReadLine();
                switch (answer)
                {
                    case "1":
                        Console.WriteLine("Введите путь к файл или где он должен лежать.");
                        string? pathFileOut = Console.ReadLine();

                        try
                        {
                            using (StreamWriter writer = new StreamWriter(pathFileOut))
                            {
                                JsonParser.WriteJson(rituals, writer);
                            }

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Данные успешно записаны в файл.");
                            Console.ResetColor();
                            check = false;
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"Ошибка при записи в файл: {ex.Message}");
                            Console.ResetColor();
                        }

                        break;
                    case "2":
                        ToConsole toConsole = new ToConsole();
                        toConsole.WriteToConsole(rituals);
                        check = false;
                        break;
                    default:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Некорректный выбор, попрбуйте снова");
                        Console.ResetColor();
                        break;
                }
            }
        }
    }
}