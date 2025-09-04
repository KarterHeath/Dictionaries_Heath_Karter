using System;
using System.Collections;
using System.Collections.Generic;

namespace Dictionaries_Heath_Karter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a dictionary that uses int as the key and string as the value
            // The key represents placement ranking, and the value is the game title
            Dictionary<int, string> topGames = new Dictionary<int, string>();

            // Add top ten favorite games to the dictionary
            topGames.Add(1, "The Legend of Zelda: Breath of the Wild");
            topGames.Add(2, "Minecraft");
            topGames.Add(3, "Portal 2");
            topGames.Add(4, "Dark Souls");
            topGames.Add(5, "The Witcher 3");
            topGames.Add(6, "Super Mario Odyssey");
            topGames.Add(7, "Celeste");
            topGames.Add(8, "Hollow Knight");
            topGames.Add(9, "Red Dead Redemption 2");
            topGames.Add(10, "God of War");

            // Loop through the dictionary and print out each key/value pair
            foreach (KeyValuePair<int, string> game in topGames)
            {
                Console.WriteLine($"Key: {game.Key}, Value: {game.Value}");
            }

            // Check if key 1 exists in dictionary
            if (topGames.ContainsKey(1))
            {
                Console.WriteLine($"My favorite game is: {topGames[1]}");
            }

            // Create an empty string called result
            string result;

            // TryGetValue will attempt to get the value at key 11
            // If it succeeds, it assigns the value to 'result'
            if (topGames.TryGetValue(11, out result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("There is no game in the eleventh position.");
            }

            // Switch the dictionary entry at key 5 with a new game
            if (topGames.ContainsKey(5))
            {
                topGames[5] = "Stardew Valley";
                Console.WriteLine($"New game at key 5: {topGames[5]}");
            }

            // Create a Hashtable and set it equal to the dictionary
            Hashtable gameTable = new Hashtable(topGames);

            // Create a string to hold favorite game from Hashtable
            string favGame = (string)gameTable[1];
            Console.WriteLine($"Favorite game from Hashtable: {favGame}");

            // Create another Hashtable with collection initializer syntax
            Hashtable capitals = new Hashtable()
            {
                { "Oklahoma", "Oklahoma City" },
                { "Texas", "Austin" },
                { "California", "Sacramento" },
                { "New York", "Albany" },
                { "Florida", "Tallahassee" }
            };

            // Loop through capitals and print out each key/value pair
            foreach (DictionaryEntry entry in capitals)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }

            // Clear all elements in the capitals hashtable
            capitals.Clear();
        }
    }
}
