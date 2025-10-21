using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Содержит методы сортировки
    /// </summary>
    public class Method3()
    {

        /// <summary>
        /// Сортировка по алфавиту
        /// </summary>
        /// <param name="rituals">Ритуал</param>
        /// <param name="field">Поля для сортировки</param>
        /// <returns>Лист отсортированных объектов</returns>
        public List<Rituals> SortFieldInOrder(List<Rituals> rituals, Func<Rituals, string> field)
        {
            var sortedRituals = rituals.OrderBy(field).ToList();
            return sortedRituals;
        }
        /// <summary>
        /// Сортировки в обратнм направлении от алфавита
        /// </summary>
        /// <param name="rituals">Ритуал</param>
        /// <param name="field">Поля для сортировки</param>
        /// <returns>Лист отсортированных объектов</returns>
        public List<Rituals> SortFieldInReverse(List<Rituals> rituals, Func<Rituals, string> field)
        {
            var sortedStrings = rituals.OrderByDescending(field).ToList();
            return sortedStrings;
        }
    }
}
