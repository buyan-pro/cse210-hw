using System;

public abstract class Activity
{
    // Encapsulation: Private member variables
    private string _date;
    private int _durationInMinutes;

    public Activity(string date, int durationInMinutes)
    {
        _date = date;
        _durationInMinutes = durationInMinutes;
    }

    // Getters to expose encapsulation data safely
    public string GetDate() => _date;
    public int GetDuration() => _durationInMinutes;

    // Polymorphism: Abstract methods overridden by child classes
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    // Standardized summary matching your VS Code console formatting exactly
    public virtual string GetSummary()
    {
        return $"{GetDate()} {GetType().Name} ({GetDuration()} min): " +
               $"Distance {GetDistance():F1} miles, " +
               $"Speed {GetSpeed():F1} mph, " +
               $"Pace: {GetPace():F1} min per mile";
    }
}
