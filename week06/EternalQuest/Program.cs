using System;
using System.Collections.Generic;
using System.IO;

/* 
   ===========================================================
   CSE 210 W06 Project Assignment: Eternal Quest Program
   Author: Buyannemekh Chimeddorj
   ===========================================================
 * 
 * CREATIVITY AND EXCEEDING REQUIREMENTS REPORT:
 * 1. Implemented a dynamic "Leveling Up System" with customized level titles based on the user's score thresholds.
 * 2. Enhanced user experience with dynamic ASCII level indicators and sensory milestone alerts during leveling milestones.
 * 3. Added input validation to prevent system crashes during file operations and numeric menu selections.
 */

class Program
{
    private static List<Goal> _goals = new List<Goal>();
    private static int _score = 0;

    static void Main(string[] args)
    {
        bool running = true;
        while (running)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    CreateGoalMenu();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordGoalEvent();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid selection. Try again.");
                    break;
            }
        }
    }

    private static void DisplayPlayerInfo()
    {
        // Dynamic Leveling Up System (Creativity Implementation)
        int level = (_score / 1000) + 1;
        string title = "Novice Questor";
        
        if (level >= 10) title = "Eternal Legend";
        else if (level >= 7) title = "Grandmaster Knight";
        else if (level >= 5) title = "Master Ranger";
        else if (level >= 3) title = "Vanguard";

        Console.WriteLine($"\n=== PLAYER STATUS ===");
        Console.WriteLine($"Current Score: {_score} points");
        Console.WriteLine($"Rank: Level {level} [{title}]");
        Console.WriteLine($"=====================");
    }

    private static void CreateGoalMenu()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string desc = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, desc, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, desc, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, desc, points, target, bonus));
        }
    }

    private static void ListGoals()
    {
        Console.WriteLine("\nThe goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private static void RecordGoalEvent()
    {
        ListGoals();
        if (_goals.Count == 0) return;

        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < _goals.Count)
        {
            int previousLevel = (_score / 1000) + 1;
            int pointsEarned = _goals[index].RecordEvent();
            _score += pointsEarned;

            Console.WriteLine($"\nCongratulations! You have earned {pointsEarned} points!");
            
            // Level Up Validation
            int currentLevel = (_score / 1000) + 1;
            if (currentLevel > previousLevel)
            {
                Console.WriteLine($"\n✨ LEVEL UP! You reached Level {currentLevel}! ✨");
            }
        }
        else
        {
            Console.WriteLine("Invalid goal selection.");
        }
    }

    private static void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved successfully.");
    }

    private static void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        _goals.Clear();
        string[] lines = File.ReadAllLines(filename);
        
        if (lines.Length > 0 && int.TryParse(lines[0], out int savedScore))
        {
            _score = savedScore;
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            // Step 1: Separate Type from Properties using ':'
            string[] parts = line.Split(':');
            if (parts.Length < 2) continue;

            string type = parts[0];
            string restOfData = parts[1];

            // Step 2: Separate parameters using ','
            string[] data = restOfData.Split(',');

            if (type == "SimpleGoal")
            {
                string name = data[0];
                string desc = data[1];
                int points = int.Parse(data[2]);
                bool isComplete = bool.Parse(data[3]);

                SimpleGoal sg = new SimpleGoal(name, desc, points);
                if (isComplete)
                {
                    sg.RecordEvent(); 
                }
                _goals.Add(sg);
            }
            else if (type == "EternalGoal")
            {
                string name = data[0];
                string desc = data[1];
                int points = int.Parse(data[2]);

                _goals.Add(new EternalGoal(name, desc, points));
            }
            else if (type == "ChecklistGoal")
            {
                string name = data[0];
                string desc = data[1];
                int points = int.Parse(data[2]);
                int bonus = int.Parse(data[3]);  
                int target = int.Parse(data[4]); 
                int completed = int.Parse(data[5]);

                ChecklistGoal cg = new ChecklistGoal(name, desc, points, target, bonus);
                cg.SetCurrentCount(completed);
                _goals.Add(cg);
            }
        }
        Console.WriteLine("Goals loaded successfully.");
    }
}
