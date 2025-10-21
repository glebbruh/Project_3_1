using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CSJsonParser
{
    /// <summary>
    /// Работает с json-файлами: читает и пишет их
    /// </summary>
    public static class JsonParser
    {
        /// <summary>
        /// Парсит текст 
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <returns>Возвращает лист элементов Rituals</returns>
        /// <exception cref="Exception"></exception>
        public static List<Rituals> ReadJson(string jsonContent)
        {
            
            jsonContent = jsonContent.Replace("\n", "").Replace("\r", "");
            int position = 0;

            List<Rituals> rituals = new List<Rituals>();

            SkipWhitespace(jsonContent, ref position);
            if (jsonContent[position] != '{')
            {
                throw new Exception("Ожидался объект.");
            }
            position++;

            SkipWhitespace(jsonContent, ref position);
            string key = ReadKey(jsonContent, ref position);
            if (key != "elements")
            {
                throw new Exception("Ожидался ключ 'elements'.");
            }

            SkipWhitespace(jsonContent, ref position);
            if (jsonContent[position] != ':')
            {
                throw new Exception("Ожидалось ':' после ключа.");
            }
            position++;


            SkipWhitespace(jsonContent, ref position);
            if (jsonContent[position] != '[')
            {
                throw new Exception("Ожидался массив элементов.");
            }
            position++;

            while (position < jsonContent.Length)
            {
                SkipWhitespace(jsonContent, ref position);
                if (jsonContent[position] == '{')
                {
                    var ritual = ParseElement(jsonContent, ref position);
                    rituals.Add(ritual);
                }
                else if (jsonContent[position] == ']')
                {
                    break;
                }
                else if (jsonContent[position] == ',')
                {
                    position++;
                }
                else
                {
                    throw new Exception($"Неожиданный символ: {jsonContent[position]}");
                }
            }

            return rituals;
        }
        /// <summary>
        /// Преобразует лист ритуалов в текст для json-файла
        /// </summary>
        /// <param name="rituals"></param>
        /// <param name="writer"></param>
        public static void WriteJson(List<Rituals> rituals, StreamWriter writer)
        {
            writer.WriteLine("{");
            writer.WriteLine("  \"elements\": [");

            for (int i = 0; i < rituals.Count; i++)
            {
                var ritual = rituals[i];
                writer.WriteLine("    {");
                writer.WriteLine($"      \"id\": \"{ritual.Id}\",");
                writer.WriteLine($"      \"label\": \"{ritual.Label}\",");
                writer.WriteLine($"      \"description\": \"{ritual.Description}\",");
                writer.WriteLine($"      \"unique\": {ritual.Unique.ToString().ToLower()},");

                writer.WriteLine("      \"aspects\": {");
                int aspectIndex = 0;
                foreach (var aspect in ritual.Aspects)
                {
                    writer.Write($"        \"{aspect.Key}\": {aspect.Value}");
                    if (aspectIndex < ritual.Aspects.Count - 1)
                    {
                        writer.WriteLine(",");
                    }
                    else
                    {
                        writer.WriteLine();
                    }
                    aspectIndex++;
                }
                writer.WriteLine("      },");

                writer.WriteLine("      \"slots\": [");
                for (int j = 0; j < ritual.Slots.Count; j++)
                {
                    var slot = ritual.Slots[j];
                    writer.WriteLine("        {");
                    writer.WriteLine($"          \"id\": \"{slot.Id}\",");
                    writer.WriteLine($"          \"label\": \"{slot.Label}\",");
                    writer.WriteLine($"          \"actionid\": \"{slot.ActionId}\",");
                    writer.WriteLine($"          \"description\": \"{slot.Description}\",");
                    writer.WriteLine($"          \"consumes\": {slot.Consumes.ToString().ToLower()},");

                    writer.WriteLine("          \"required\": {");
                    int requiredIndex = 0;
                    foreach (var req in slot.Required)
                    {
                        writer.Write($"            \"{req.Key}\": {req.Value}");
                        if (requiredIndex < slot.Required.Count - 1)
                        {
                            writer.WriteLine(",");
                        }
                        else
                        {
                            writer.WriteLine();
                        }
                        requiredIndex++;
                    }
                    writer.WriteLine("          }");

                    writer.Write("        }");
                    if (j < ritual.Slots.Count - 1)
                    {
                        writer.WriteLine(",");
                    }
                    else
                    {
                        writer.WriteLine();
                    }
                }
                writer.WriteLine("      ]");

                writer.Write("    }");
                if (i < rituals.Count - 1)
                {
                    writer.WriteLine(",");
                }
                else
                {
                    writer.WriteLine();
                }
            }

            writer.WriteLine("  ]");
            writer.WriteLine("}");
        }
        /// <summary>
        /// Парсит отдельный найденный элемент
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Возвращает один элемент Rituals</returns>
        /// <exception cref="Exception"></exception>
        private static Rituals ParseElement(string jsonContent, ref int position)
        {
            var fields = new Dictionary<string, string>();
            Dictionary<string, int> aspects = new Dictionary<string, int>();
            List<Slot> slots = new List<Slot>();

            position++;

            while (position < jsonContent.Length)
            {
                SkipWhitespace(jsonContent, ref position);
                if (jsonContent[position] == '}')
                {
                    position++;
                    break;
                }
                else if (jsonContent[position] == '"')
                {
                    string key = ReadKey(jsonContent, ref position);

                    SkipWhitespace(jsonContent, ref position);
                    if (jsonContent[position] != ':')
                    {
                        throw new Exception("Ожидалось ':' после ключа.");
                    }
                    position++;

                    SkipWhitespace(jsonContent, ref position);
                    if (key == "id" || key == "label" || key == "description" || key == "comments")
                    {
                        fields[key] = ReadString(jsonContent, ref position);
                    }
                    else if (key == "unique")
                    {
                        fields[key] = ReadBoolean(jsonContent, ref position).ToString();
                    }
                    else if (key == "aspects")
                    {
                        aspects = ParseDictionary(jsonContent, ref position);
                    }
                    else if (key == "slots")
                    {
                        slots = ParseSlots(jsonContent, ref position);
                    }
                    else
                    {
                        throw new Exception($"Неизвестный ключ: {key}");
                    }
                }
                else if (jsonContent[position] == ',')
                {
                    position++;
                }
                else
                {
                    throw new Exception($"Неожиданный символ: {jsonContent[position]}");
                }
            }

            return new Rituals(fields, aspects, slots);
        }

        /// <summary>
        /// Парсит Слоты внутри ритуала
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Лист слотов</returns>
        /// <exception cref="Exception"></exception>
        private static List<Slot> ParseSlots(string jsonContent, ref int position)
        {
            List<Slot> slots = new List<Slot>();

            position++;

            while (position < jsonContent.Length)
            {
                SkipWhitespace(jsonContent, ref position);
                if (jsonContent[position] == '{')
                {
                    var slot = ParseSlot(jsonContent, ref position);
                    slots.Add(slot);
                }
                else if (jsonContent[position] == ']')
                {
                    position++;
                    break;
                }
                else if (jsonContent[position] == ',')
                {

                    position++;
                }
                else
                {
                    throw new Exception($"Неожиданный символ: {jsonContent[position]}");
                }
            }

            return slots;
        }
        /// <summary>
        /// Парсит части слота
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Один Слот</returns>
        /// <exception cref="Exception"></exception>
        private static Slot ParseSlot(string jsonContent, ref int position)
        {
            Dictionary<string, string> fields = new Dictionary<string, string>();
            Dictionary<string, int> required = new Dictionary<string, int>();

            position++;

            while (position < jsonContent.Length)
            {
                SkipWhitespace(jsonContent, ref position);
                if (jsonContent[position] == '}')
                {
                    position++;
                    break;
                }
                else if (jsonContent[position] == '"')
                {
                    string key = ReadKey(jsonContent, ref position);

                    SkipWhitespace(jsonContent, ref position);
                    if (jsonContent[position] != ':')
                    {
                        throw new Exception("Ожидалось ':' после ключа.");
                    }
                    position++;

                    SkipWhitespace(jsonContent, ref position);
                    if (key == "id" || key == "label" || key == "actionid" || key == "description")
                    {
                        fields[key] = ReadString(jsonContent, ref position);
                    }
                    else if (key == "consumes")
                    {
                        fields[key] = ReadBoolean(jsonContent, ref position).ToString();
                    }
                    else if (key == "required")
                    {
                        required = ParseDictionary(jsonContent, ref position);
                    }
                    else
                    {
                        throw new Exception($"Неизвестный ключ: {key}");
                    }
                }
                else if (jsonContent[position] == ',')
                {
                    position++;
                }
                else
                {
                    throw new Exception($"Неожиданный символ: {jsonContent[position]}");
                }
            }

            return new Slot(fields, required);
        }

        /// <summary>
        /// Парсит словари
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Возвращает словарь</returns>
        /// <exception cref="Exception"></exception>
        private static Dictionary<string, int> ParseDictionary(string jsonContent, ref int position)
        {
            var dict = new Dictionary<string, int>();

            position++;

            while (position < jsonContent.Length)
            {
                SkipWhitespace(jsonContent, ref position);
                if (jsonContent[position] == '}')
                {
                    position++;
                    break;
                }
                else if (jsonContent[position] == '"')
                {
                    string key = ReadKey(jsonContent, ref position);

                    SkipWhitespace(jsonContent, ref position);
                    if (jsonContent[position] != ':')
                    {
                        throw new Exception("Ожидалось ':' после ключа.");
                    }
                    position++;

                    SkipWhitespace(jsonContent, ref position);
                    int value = ReadNumber(jsonContent, ref position);
                    dict[key] = value;

                    SkipWhitespace(jsonContent, ref position);
                    if (jsonContent[position] == ',')
                    {
                        position++;
                    }
                }
                else
                {
                    throw new Exception($"Неожиданный символ: {jsonContent[position]}");
                }
            }

            return dict;
        }

        /// <summary>
        /// Считывает ключи
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Строку</returns>
        private static string ReadKey(string jsonContent, ref int position)
        {
            position++; 
            int start = position;
            while (position < jsonContent.Length && jsonContent[position] != '"')
            {
                position++;
            }
            string key = jsonContent.Substring(start, position - start);
            position++; 
            return key;
        }
        /// <summary>
        /// Считывает строки
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Строка</returns>
        private static string ReadString(string jsonContent, ref int position)
        {
            position++; 
            int start = position;
            while (position < jsonContent.Length && jsonContent[position] != '"')
            {
                position++;
            }
            string value = jsonContent.Substring(start, position - start);
            position++; 
            return value;
        }
        /// <summary>
        /// Выявляет числовые значения
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Целое число</returns>
        private static int ReadNumber(string jsonContent, ref int position)
        {
            int start = position;
            while (position < jsonContent.Length && char.IsDigit(jsonContent[position]))
            {
                position++;
            }
            string numberStr = jsonContent.Substring(start, position - start);
            return int.Parse(numberStr);
        }

        /// <summary>
        /// Считывает булевое значение
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        /// <returns>Булевое значение</returns>
        /// <exception cref="Exception"></exception>
        private static bool ReadBoolean(string jsonContent, ref int position)
        {
            if (jsonContent.Substring(position, 4) == "true")
            {
                position += 4;
                return true;
            }
            else if (jsonContent.Substring(position, 5) == "false")
            {
                position += 5;
                return false;
            }
            else
            {
                throw new Exception("Ожидалось логическое значение (true/false).");
            }
        }
        /// <summary>
        /// Пропускает пробелы пока не найдет начало текста
        /// </summary>
        /// <param name="jsonContent"></param>
        /// <param name="position"></param>
        private static void SkipWhitespace(string jsonContent, ref int position)
        {
            while (position < jsonContent.Length && char.IsWhiteSpace(jsonContent[position]))
            {
                position++;
            }
        }
    }
}