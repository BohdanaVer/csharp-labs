namespace pr_2;

public class Employee : IComparable<Employee>
{
    private string _fullName = string.Empty;
    private int _baseSalary;

    public string FullName
    {
        get => _fullName;
        set => _fullName = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("ПІБ співробітника не може бути порожнім.")
            : value.Trim();
    }

    public int BaseSalary
    {
        get => _baseSalary;
        set => _baseSalary = value > 0
            ? value
            : throw new InvalidSalaryException($"Базова зарплата має бути додатною (отримано: {value}).");
    }

    public virtual string Position => "Співробітник";

    public Employee(string fullName, int baseSalary)
    {
        FullName = fullName;
        BaseSalary = baseSalary;
    }

    public Employee(string fullName) : this(fullName, 15000)
    {
    }

    public virtual int CalculateSalary()
    {
        return _baseSalary;
    }

    protected virtual string GetDetails() => "-";

    public void PrintInfo()
    {
        Console.WriteLine($"{FullName,-25} {Position,-14} {BaseSalary,8} {CalculateSalary(),10}   {GetDetails()}");
    }

    public int CompareTo(Employee? other)
    {
        if (other is null)
        {
            return 1;
        }

        return CalculateSalary().CompareTo(other.CalculateSalary());
    }
}
