using System;

class Program
{
    // EXCEEDING REQUIREMENTS NOTE:
    // 1. Used clean encapsulation with proper private fields and getter/setter methods.
    // 2. Added robust time-tracking constraints on the Listing Activity using KeyAvailable and thread sleeping checks to smoothly capture items until the exact countdown finishes.
    // 3. Structured the menu flow cleanly with clear feedback loop states.
    static void Main(string[] args)
    {
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
            }
            else if (choice == "4")
            {
                Console.WriteLine("\nThank you for using the Mindfulness Program. Goodbye!");
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Press enter to try again.");
                Console.ReadLine();
            }
        }
    }
}