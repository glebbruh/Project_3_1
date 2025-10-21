using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Содержит метод для поиска элемента по ID
    /// </summary>
    public class FindID
    {
        /// <summary>
        /// Ищет элемент по ID
        /// </summary>
        /// <param name="id"> ID которое нужно найти</param>
        /// <param name="rituals">Список ритуалов</param>
        /// <returns>Лист ритуалов, в котором содержатся найденные элементы, с корректным ID</returns>
        public List<Rituals> FindElement(string? id, List<Rituals> rituals)
        {
            List<Rituals> rituals_result = new List<Rituals>();
            foreach (Rituals ritual in rituals)
            {
                if (ritual.Id == id)
                {
                    rituals_result.Add(ritual);
                    
                }
            }
            return rituals_result;
        }
    }
}
