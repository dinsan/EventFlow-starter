namespace Utils;

public class HelpersJson
{
    public int finAgeByName(string name)
    {
        return name switch
        {
            "Alice" => 30,
            "Bob" => 25,
            "Charlie" => 35,
            _ => throw new ArgumentException($"Unknown name: {name}")
        };
    }
}