namespace pr_2;

public enum Level
{
    Junior,
    Middle,
    Senior
}

public class Developer : Employee
{
    private Level _level;

    public Level Level
    {
        get => _level;
        set => _level = value;
    }

    public override string Position => "Розробник";

    public Developer(string fullName, int baseSalary, Level level) : base(fullName, baseSalary)
    {
        Level = level;
    }

    public Developer(string fullName, int baseSalary) : this(fullName, baseSalary, Level.Junior)
    {
    }

    public override int CalculateSalary()
    {
        int baseSalary = base.CalculateSalary();
        int levelBonus = _level switch
        {
            Level.Junior => 0,
            Level.Middle => 2000,
            Level.Senior => 5000,
            _ => throw new ArgumentOutOfRangeException($"Невідомий рівень розробника: {_level}.")
        };
        return baseSalary + levelBonus;
    }

    protected override string GetDetails() => $"рівень: {Level}";
}
