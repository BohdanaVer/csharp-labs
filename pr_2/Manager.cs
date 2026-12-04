namespace pr_2;

public class Manager : Employee
{
    public const int BonusPerSubordinate = 1000;
    private int _subordinatesCount;

    public int SubordinatesCount
    {
        get => _subordinatesCount;
        set => _subordinatesCount = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Кількість підлеглих не може бути від'ємною.");
    }

    public override string Position => "Менеджер";

    public Manager(string fullName, int baseSalary, int subordinatesCount) : base(fullName, baseSalary)
    {
        SubordinatesCount = subordinatesCount;
    }

    public override int CalculateSalary()
    {
        return base.CalculateSalary() + _subordinatesCount * BonusPerSubordinate;
    }

    protected override string GetDetails() => $"підлеглих: {SubordinatesCount}";
}
