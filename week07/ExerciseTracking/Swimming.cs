public class Swimming : Activity
{
    // Encapsulation: Class-specific private attribute
    private int _laps;

    public Swimming(string date, int durationInMinutes, int laps) 
        : base(date, durationInMinutes)
    {
        _laps = laps;
    }

    // Method Overriding using the assignment's specific math formulas for miles
    public override double GetDistance() => _laps * 50 / 1000.0 * 0.62;

    public override double GetSpeed() => (GetDistance() / GetDuration()) * 60;

    public override double GetPace() => GetDuration() / GetDistance();
}
