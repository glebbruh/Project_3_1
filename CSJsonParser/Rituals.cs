using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Хранит элемент файла ritual
    /// </summary>
    public struct Rituals : IJSONObject
    {
        private readonly Dictionary<string, string> _fields;
        public string Id => _fields.ContainsKey("id") ? _fields["id"] : string.Empty;
        public string Label => _fields.ContainsKey("label") ? _fields["label"] : string.Empty;
        public Dictionary<string, int> Aspects { get; private set; } = new Dictionary<string, int>();
        public List<Slot> Slots { get; private set; } = new List<Slot>();
        public string Description => _fields.ContainsKey("description") ? _fields["description"] : string.Empty;
        public bool Unique => _fields.ContainsKey("unique") && bool.Parse(_fields["unique"]);
        public string Comments => _fields.ContainsKey("comments") ? _fields["comments"] : string.Empty;

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="aspects"></param>
        /// <param name="slots"></param>
        public Rituals(Dictionary<string, string> fields, Dictionary<string, int> aspects, List<Slot> slots) 
        {
            _fields = fields;
            Aspects = aspects;
            Slots = slots;
        }
        /// <summary>
        /// Возвращает коллекцию строк, представляющую имена всех полей объекта JSON
        /// </summary>
        /// <returns>Коллекция строк</returns>
        public IEnumerable<string> GetAllFields()
        {
            return _fields.Keys;
        }
        /// <summary>
        /// Возвращает значение поля с указанным именем fieldName в формате
        ///строки.В случае отсутствия поля с заданным именем, возвращает null
        /// </summary>
        /// <param name="fieldName">Имя поля</param>
        /// <returns>Строку</returns>
        public string GetField(string fieldName)
        {
            return _fields.ContainsKey(fieldName) ? _fields[fieldName] : string.Empty;
        }
        /// <summary>
        /// Записывает новое значение
        /// </summary>
        /// <param name="fieldName">Имя поля</param>
        /// <param name="value">значение новое</param>
        /// <exception cref="KeyNotFoundException"></exception>
        public void SetField(string fieldName, string value)
        {
            if (!_fields.ContainsKey(fieldName))
            {
                throw new KeyNotFoundException($"Поле '{fieldName}' не найдено.");
            }
            _fields[fieldName] = value;
        }


    }
}
