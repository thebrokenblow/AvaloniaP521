namespace Model;

public class Translater
{
    private readonly Dictionary<string, List<string>> _englishWordsByRussianWord = [];
    public List<string> WordsInRussian => _englishWordsByRussianWord.Keys.ToList();
    
    public Translater()
    {
        _englishWordsByRussianWord.Add("Привет".ToLower(), ["Hi", "Hello"]);
        _englishWordsByRussianWord.Add("Пока".ToLower(), ["Bye", "Goodbye"]);
        _englishWordsByRussianWord.Add("Страны".ToLower(), ["Country"]);
    }

    public List<string> Translate(string searchInRussian)
    {
        if (!_englishWordsByRussianWord.ContainsKey(searchInRussian.ToLower()))
        {
            throw new ArgumentException($"Incorrect word {searchInRussian}");
        }
        
        return _englishWordsByRussianWord[searchInRussian.ToLower()];
    }
}