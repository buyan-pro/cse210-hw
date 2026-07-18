/* 
   ===========================================================
   CSE 210 W02 Project Assignment: Journal Program
   Author: Buyannemekh Chimeddorj
   ===========================================================
   
   CREATIVITY / EXCEEDING REQUIREMENTS REPORT:
   Instead of saving the file using a vulnerable delimiter like a pipe (|) or comma, 
   this application utilizes the native standard `System.Text.Json` library to 
   serialize and deserialize the journal list. This prevents system crashes if 
   the user accidentally uses quotes or separators in their journal reflections.
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Journal theJournal = new Journal();
        string choice = "";

        Console.WriteLine("Welcome to the Journal Program!");

        while (choice != "5")
        {
            Console.WriteLine("\nPlease select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                // Write a new entry
                string prompt = theJournal.GetRandomPrompt();
                Console.WriteLine($"\nPrompt: {prompt}");
                Console.Write("> ");
                string response = Console.ReadLine();

                string dateStr = DateTime.Now.ToShortDateString();
                Entry newEntry = new Entry(dateStr, prompt, response);

                theJournal.AddEntry(newEntry);
            }
            else if (choice == "2")
            {
                // Display the journal
                Console.WriteLine("\n--- Journal Entries ---");
                theJournal.DisplayAll();
            }
            else if (choice == "3")
            {
                // Load from file
                Console.Write("What is the filename? ");
                string filename = Console.ReadLine();
                theJournal.LoadFromFile(filename);
            }
            else if (choice == "4")
            {
                // Save to file
                Console.Write("What is the filename? ");
                string filename = Console.ReadLine();
                theJournal.SaveToFile(filename);
            }
            else if (choice == "5")
            {
                Console.WriteLine("Goodbye.");
            }
            else
            {
                Console.WriteLine("Invalid option. Please choose a number from 1 to 5.");
            }
        }
    }
}
