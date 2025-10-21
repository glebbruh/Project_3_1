namespace CSJsonParser
{
    /// <summary>
    /// Интерфейс для объекта json
    /// </summary>
    public interface IJSONObject
    {
        IEnumerable<string> GetAllFields();
        string GetField(string fieldName);
        void SetField(string fieldName, string value);
    }

}
