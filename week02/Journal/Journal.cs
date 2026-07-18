// Journal.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json; // Used to fulfill the exceeding requirement

public class Journal
{
    private List<Entry> _entries = new List<Entry>();
    private List<string> _prompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What is something new I learned or realized today?"
    };

    // Grabs a random prompt from the pre-defined list
    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }

    // Adds a new entry to our runtime list
    public void AddEntry(Entry newEntry)
    {
        _entries.Add(newEntry);
    }

    // Displays all saved entries in memory
    public void DisplayAll()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("The journal is currently empty.");
            return;
        }

        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
    }

    // Saves the list of entries using JSON formatting
    public void SaveToFile(string file)
    {
        try
        {
            // JsonSerializerOptions makes the saved text file human-readable (pretty print)
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_entries, options);

            using (StreamWriter writer = new StreamWriter(file))
            {
                writer.Write(jsonString);
            }
            Console.WriteLine("Journal successfully saved!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving file: {ex.Message}");
        }
    }

    // Loads the file, completely replacing current runtime entries
    public void LoadFromFile(string file)
    {
        if (!File.Exists(file))
        {
            Console.WriteLine("File not found. Please try a different filename.");
            return;
        }

        try
        {
            string jsonString = File.ReadAllText(file);
            // Deserialize back into a structural list of Entry objects
            _entries = JsonSerializer.Deserialize<List<Entry>>(jsonString);
            Console.WriteLine("Journal successfully loaded!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading file: {ex.Message}");
        }
    }
}
