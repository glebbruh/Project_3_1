// Полетаев Глеб
// БПИ247-2

using Project_3_1;
using System;
using CSJsonParser;
using System.Text;

/// <summary>
/// Основной код
/// </summary>
public class Program
{
    /// <summary>
    /// Запуск программы 
    /// </summary>
    public static void Main()
    {
        List<Rituals> rituals = new List<Rituals>(); // Лист для записи исходного файла
        List<Rituals> rituals_result = new List<Rituals>(); //Лист для результата
        ConsoleKeyInfo keyToExit;
        do
        {
            try
            {
                while (true)
                {
                    Console.WriteLine();
                    Menus.Menu();
                    var key = Console.ReadLine();
                    switch (key)
                    {
                        case "1":
                            bool check1 = true;
                            while (check1)
                            {
                                Menus.Menu1();
                                var key1 = Console.ReadLine();
                                switch (key1)
                                {
                                    case "1":
                                        check1 = false;
                                        StringBuilder inputData = new StringBuilder();
                                        Console.WriteLine(
                                            "Введите данные. Для завершения нажмите клавишу Escape (Esc):");
                                        while (true)
                                        {
                                            var keyInfo = Console.ReadKey(intercept: true);
                                            if (keyInfo.Key == ConsoleKey.Escape)
                                            {
                                                break;
                                            }

                                            if (keyInfo.Key == ConsoleKey.Enter)
                                            {
                                                inputData.AppendLine();
                                                Console.WriteLine();
                                            }
                                            else
                                            {
                                                inputData.Append(keyInfo.KeyChar);
                                                Console.Write(keyInfo.KeyChar);
                                            }
                                        }

                                        string jsonContent1 = inputData.ToString();
                                        rituals = JsonParser.ReadJson(jsonContent1);

                                        break;
                                    case "2":
                                        check1 = false;
                                        bool fileReadSuccessfully = false;
                                        while (!fileReadSuccessfully)
                                        {
                                            try
                                            {
                                                Console.WriteLine("Введите путь к файлу");
                                                string? pathFile = Console.ReadLine();
                                                string? jsonContent;

                                                using (StreamReader streamReader = new StreamReader(pathFile))
                                                {
                                                    jsonContent = streamReader.ReadToEnd();
                                                }

                                                rituals = JsonParser.ReadJson(jsonContent);
                                                fileReadSuccessfully = true;
                                            }
                                            catch (FileNotFoundException)
                                            {
                                                Console.ForegroundColor = ConsoleColor.Red;
                                                Console.WriteLine("Файл не найден. Попробуйте снова.");
                                                Console.ResetColor();
                                            }
                                            catch (DirectoryNotFoundException)
                                            {
                                                Console.ForegroundColor = ConsoleColor.Red;
                                                Console.WriteLine("Указанный путь не существует. Попробуйте снова.");
                                                Console.ResetColor();
                                            }
                                            catch (UnauthorizedAccessException)
                                            {
                                                Console.ForegroundColor = ConsoleColor.Red;
                                                Console.WriteLine("Нет доступа к файлу. Попробуйте снова.");
                                                Console.ResetColor();
                                            }

                                            if (!fileReadSuccessfully)
                                            {
                                                Console.WriteLine("Хотите попробовать еще раз? (Y/N)");
                                                var retryKey = Console.ReadKey();
                                                if (retryKey.Key != ConsoleKey.Y)
                                                {
                                                    break; // Выход из цикла, если пользователь не хочет повторять
                                                }
                                            }
                                        }

                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Некорректный выбор, попрбуйте снова");
                                        Console.ResetColor();
                                        break;
                                }
                            }

                            break;
                        case "2":
                            bool check2 = true;
                            while (check2)
                            {
                                Menus.Menu5();
                                string? fieldName = Console.ReadLine();
                                Console.WriteLine($"Введите значения для фильтрации по полю (через запятую):");
                                string? filterInput = Console.ReadLine();
                                List<string> filterValues = filterInput.Split(',').Select(v => v.Trim()).ToList();
                                Method2 method2 = new Method2();
                                switch (fieldName)
                                {
                                    case "1":
                                        check2 = false;
                                        rituals_result = method2.FilterField(rituals, "id", filterValues);
                                        break;
                                    case "2":
                                        check2 = false;
                                        rituals_result = method2.FilterField(rituals, "label", filterValues);
                                        break;
                                    case "3":
                                        check2 = false;
                                        rituals_result = method2.FilterField(rituals, "comments", filterValues);
                                        break;
                                    case "4":
                                        check2 = false;
                                        rituals_result = method2.FilterField(rituals, "description", filterValues);
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Некорректный выбор поля, попрбуйте еще раз");
                                        Console.ResetColor();
                                        break;
                                }
                            }

                            Menus.OutResult(rituals_result);
                            break;
                        case "3":
                            bool check3 = true;
                            while (check3)
                            {
                                Menus.Menu3();
                                string? field = Console.ReadLine();
                                bool check;

                                switch (field)
                                {
                                    case "1":
                                        do
                                        {
                                            Menus.Menu4();
                                            string? choice = Console.ReadLine();
                                            check = Menus.ChoiceSort(choice, rituals, r => r.Id);
                                        } while (check);

                                        check3 = false;
                                        break;
                                    case "2":
                                        do
                                        {
                                            Menus.Menu4();
                                            string? choice = Console.ReadLine();
                                            check = Menus.ChoiceSort(choice, rituals, r => r.Label);
                                        } while (check);

                                        check3 = false;
                                        break;
                                    case "3":
                                        do
                                        {
                                            Menus.Menu4();
                                            string? choice = Console.ReadLine();
                                            check = Menus.ChoiceSort(choice, rituals, r => r.Comments);
                                        } while (check);

                                        check3 = false;
                                        break;
                                    case "4":
                                        do
                                        {
                                            Menus.Menu4();
                                            string? choice = Console.ReadLine();
                                            check = Menus.ChoiceSort(choice, rituals, r => r.Description);
                                        } while (check);

                                        check3 = false;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Некорректный выбор, попрбуйте снова");
                                        Console.ResetColor();
                                        break;
                                }
                            }

                            break;
                        case "4":
                            FindID findId = new FindID();
                            Console.WriteLine($"Введите id ритуала, который хотите найти.");
                            string? id = Console.ReadLine();
                            rituals_result = findId.FindElement(id, rituals);
                            Menus.OutResult(rituals_result);
                            break;
                        case "5":
                            Menus.OutResult(rituals);
                            break;
                        case "6":
                            Console.WriteLine("Программа завершена.");
                            return;
                        default:
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Некорректный выбор, попрбуйте снова");
                            Console.ResetColor();
                            break;
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Данные некорректны");
                Console.WriteLine("Попробуйте снова, нажав любую клавишу");
                Console.ResetColor();
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
                Console.ResetColor();
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Возникла ошибка доступа к файлу. {ex.Message}");
                Console.ResetColor();
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Данные некорректны");
                Console.WriteLine("Попробуйте снова, нажав любую клавишу");
                Console.ResetColor();
            }
            catch (IOException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Возникла ошибка: {ex.Message}");
                Console.ResetColor();
                break;
            }

            keyToExit = Console.ReadKey();
        } while (keyToExit.Key == ConsoleKey.Escape);
    }
}