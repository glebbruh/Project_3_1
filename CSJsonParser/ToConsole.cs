using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Содержит метод для записи в консоль
    /// </summary>
    public class ToConsole
    {
        /// <summary>
        /// Записывает данные листа в консоль
        /// </summary>
        /// <param name="rituals">Лист ритуалов</param>
        public void WriteToConsole(List<Rituals> rituals)
        {
            foreach (Rituals ritual in rituals) 
            {
                Console.WriteLine($"Ритуал: {ritual.Label} ({ritual.Id})");
                Console.WriteLine($"Описание: {ritual.Description}");
                Console.WriteLine($"Слоты:");
                foreach (var slot in ritual.Slots)
                {
                    Console.WriteLine($"    id: {slot.Id}, label: {slot.Label}, description: {slot.Description}");
                }
            }
        }
    }
}
