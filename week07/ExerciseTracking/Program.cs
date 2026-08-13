using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Polymorphism: A single list holding different derived activity types
        List<Activity> activities = new List<Activity>();

        // Creating at least one activity of each type (No user interaction required)
        Running runningWorkout = new Running("03 Nov 2022", 30, 3.0);
        Cycling cyclingWorkout = new Cycling("04 Nov 2022", 45, 15.0);
        Swimming swimmingWorkout = new Swimming("05 Nov 2022", 40, 20);

        activities.Add(runningWorkout);
        activities.Add(cyclingWorkout);
        activities.Add(swimmingWorkout);

        // Iterating through the list and printing summaries polymorphically
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
