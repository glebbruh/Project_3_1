using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Хранит метод для фильтрации
    /// </summary>
    public class Method2
    {
        /// <summary>
        /// Отбирает ритуалы, в которых есть слова из списка
        /// </summary>
        /// <param name="rituals">РРитуалы</param>
        /// <param name="field">Поля для фильтрации</param>
        /// <param name="filterValues">Объкты по которым происходит фильтрация</param>
        /// <returns>Лист отфильтрованных объектов</returns>
        public List<Rituals> FilterField(List<Rituals> rituals, string field, List<string> filterValues)
        {
            var filteredRituals = rituals
        .Where(r => filterValues.Any(filterValue => r.GetField(field).Contains(filterValue)))
        .ToList();

            return filteredRituals;
        }
    }
}
