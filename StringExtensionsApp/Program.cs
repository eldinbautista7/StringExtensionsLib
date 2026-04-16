using StringExtensionsLib;

string[] testStrings = { "Hello", "world", "Azure", "devops", "", "Centennial" };

foreach (var s in testStrings)
{
    Console.WriteLine($"\"{s}\" starts with uppercase: {s.StartsWithUpperCase()}");
}