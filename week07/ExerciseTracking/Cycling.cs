public class Cycling : Activity
{
    // Encapsulation: Class-specific private attribute
    private double _speed; // tracked in mph

    public Cycling(string date, int durationInMinutes, double speed) 
        : base(date, durationInMinutes)
    {
        _speed = speed;
    }

    // Method Overriding for specific cycling calculations
    public override double GetDistance() => (_speed * GetDuration()) / 60;

    public override double GetSpeed() => _speed;

    public override double GetPace() => 60 / _speed;
}
