public class Running : Activity
{
    // Encapsulation: Class-specific private attribute
    private double _distance; // tracked in miles

    public Running(string date, int durationInMinutes, double distance) 
        : base(date, durationInMinutes)
    {
        _distance = distance;
    }

    // Method Overriding for specific running calculations
    public override double GetDistance() => _distance;

    public override double GetSpeed() => (_distance / GetDuration()) * 60;

    public override double GetPace() => GetDuration() / _distance;
}
