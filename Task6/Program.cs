

class Fruits
{
    static void Main()
    {
        // List of fruits
        List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };

        // Add a new fruit
        fruits.Add("Orange");
        Console.WriteLine("My friend's favorite fruits after adding a new one:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine("- " + fruit);
        }

        // Remove a fruit
        fruits.Remove("Banana");
        Console.WriteLine("\nAfter removing one fruit:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine("- " + fruit);
        }

        // Dictionary of fruits with IDs
        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Mango" },
            { 3, "Orange" }
        };

        // Add a new entry
        fruitDict.Add(4, "Grapes");

        Console.WriteLine("\nFriend's Fruit Dictionary (ID -> Fruit):");
        foreach (KeyValuePair<int, string> entry in fruitDict)
        {
            Console.WriteLine($"ID {entry.Key}: {entry.Value}");
        }

        Console.WriteLine("\nThese are some of my friend's all-time favorite fruits! 🍎🍊🍇");
    }
}
