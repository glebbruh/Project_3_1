using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSJsonParser
{
    /// <summary>
    /// Хранит значения Слотов
    /// </summary>
    public struct Slot : IJSONObject
    {
        private readonly Dictionary<string, string> _fields;
        public string Id =>_fields.ContainsKey("id") ? _fields["id"] : string.Empty;
        public string Label => _fields.ContainsKey("label") ? _fields["label"] : string.Empty;
        public string ActionId => _fields.ContainsKey("actionid") ? _fields["actionid"] : string.Empty;
        public Dictionary<string, int> Required { get; set; } = new Dictionary<string, int>();
        public string Description => _fields.ContainsKey("description") ? _fields["description"] : string.Empty;
        public bool Consumes => _fields.ContainsKey("consumes") && bool.Parse(_fields["consumes"]);

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="required"></param>
        public Slot(Dictionary<string, string> fields, Dictionary<string, int> required)
        {
            _fields = fields;
            Required = required;
        }
        /// <summary>
        /// Возвращает коллекцию строк, представляющую имена всех полей слота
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
        /// <param name="value">Значение новое</param>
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
