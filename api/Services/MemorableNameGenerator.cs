namespace api.Services;

public static class MemorableNameGenerator
{
    private static readonly string[] Adjectives = new[]
    {
        "Happy", "Sunny", "Lucky", "Sweet", "Cool", "Tasty", "Fresh", "Golden",
        "Jolly", "Merry", "Bright", "Cheerful", "Delightful", "Lovely", "Pleasant",
        "Sparkling", "Fizzy", "Creamy", "Smooth", "Rich", "Divine", "Heavenly"
    };

    private static readonly string[] Nouns = new[]
    {
        "Penguin", "Dolphin", "Panda", "Koala", "Tiger", "Eagle", "Falcon", "Phoenix",
        "Dragon", "Unicorn", "Rainbow", "Sunset", "Ocean", "Mountain", "River", "Cloud",
        "Star", "Moon", "Galaxy", "Comet", "Breeze", "Thunder", "Lightning", "Aurora"
    };

    public static string Generate()
    {
        var random = new Random();
        var adjective = Adjectives[random.Next(Adjectives.Length)];
        var noun = Nouns[random.Next(Nouns.Length)];
        var number = random.Next(100, 999);
        
        return $"{adjective}{noun}{number}";
    }
}
