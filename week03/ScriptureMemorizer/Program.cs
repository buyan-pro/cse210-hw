/* 
===========================================================
CSE 210 W03 Project: Scripture Memorizer Program
Author: Buyannemekh Chimeddorj
===========================================================

CREATIVITY AND EXCEEDING REQUIREMENTS REPORT:
1. SMART HIDING MECHANISM (Stretch Challenge): The Scripture class evaluates which 
   words are already hidden and selectively chooses only from remaining visible words. 
2. SCRIPTURE LIBRARY: Rather than hardcoding one scripture, this program loads a 
   curated list of multiple scriptures and uses a Random generator to pick one.
3. DYNAMIC DIFFICULTY MODES: Added an interactive intro menu allowing users to select 
   Easy, Medium, or Hard difficulty. This dynamically controls how many words are 
   hidden per keystroke, tailoring the memorization pace to the user's skill level.
===========================================================
*/


using System;
using System.Collections.Generic;


class Program
{
    static void Main(string[] args)
    {
        // Set up a library of scriptures to pick from randomly
        List<Scripture> scriptureLibrary = new List<Scripture>
        {
            new Scripture(new Reference("Proverbs", 3, 5, 6), "Trust in the Lord with all thine heart and lean not unto thine own understanding In all thy ways acknowledge him and he shall direct thy paths"),
            new Scripture(new Reference("John", 3, 16), "For God so loved the world that he gave his only begotten Son that whosoever believeth in him should not perish but have everlasting life"),
            new Scripture(new Reference("Philippians", 4, 13), "I can do all things through Christ which strengtheneth me"),
            new Scripture(new Reference("Alma", 37, 35), "O remember my son and learn wisdom in thy youth yea learn in thy youth to keep the commandments of God")
        };

        // Pick one random scripture out of the library
        Random random = new Random();
        Scripture currentScripture = scriptureLibrary[random.Next(scriptureLibrary.Count)];

        // Set up difficulty selection
        int wordsToHideCount = 3; // Default fallback value
        Console.Clear();
        Console.WriteLine("=== Welcome to the Scripture Memorizer Program ===");
        Console.WriteLine("Select a difficulty level to begin:");
        Console.WriteLine("1. Easy (Hides 2 words at a time)");
        Console.WriteLine("2. Medium (Hides 4 words at a time)");
        Console.WriteLine("3. Hard (Hides 6 words at a time)");
        Console.Write("Enter choice (1-3): ");

        string choice = Console.ReadLine();
        if (choice == "1") wordsToHideCount = 2;
        else if (choice == "2") wordsToHideCount = 4;
        else if (choice == "3") wordsToHideCount = 6;

        // Main game interaction loop
        while (true)
        {
            Console.Clear();
            Console.WriteLine(currentScripture.GetDisplayText());
            Console.WriteLine();

            // End program automatically if all words are hidden
            if (currentScripture.IsCompletelyHidden())
            {
                Console.WriteLine("Great job! You have successfully hidden the entire scripture.");
                break;
            }

            Console.WriteLine("Press Enter to hide more words or type 'quit' to exit.");
            string input = Console.ReadLine();

            if (input.Trim().ToLower() == "quit")
            {
                break;
            }

            // Hide the dynamically selected number of words
            currentScripture.HideRandomWords(wordsToHideCount);
        }
    }
}
