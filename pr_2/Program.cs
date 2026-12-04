namespace pr_2;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        List<Employee> employees = new()
        {
            new Manager("Коваленко Олена", 30000, 5),
            new Developer("Шевчук Андрій", 25000, Level.Senior),
            new Developer("Бондар Ірина", 20000, Level.Middle),
            new Developer("Мельник Петро", 18000),
            new Employee("Ткаченко Марія")
        };

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Співробітники компанії ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Додати співробітника");
            Console.WriteLine("2. Показати список співробітників");
            Console.WriteLine("3. Показати фонд заробітної плати");
            Console.WriteLine("4. Показати співробітників за зарплатою (від більшої)");
            Console.WriteLine("5. Змінити базову зарплату співробітника");
            Console.WriteLine("6. Показати середню зарплату по посаді");

            int choice = ReadInt("Ваш вибір: ", 0, 6);

            isRunning = choice switch
            {
                1 => HandleAdd(employees),
                2 => HandleShowAll(employees),
                3 => HandleShowPayroll(employees),
                4 => HandleShowSorted(employees),
                5 => HandleChangeSalary(employees),
                6 => HandleShowAverageByPosition(employees),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleAdd(List<Employee> employees)
    {
        Console.WriteLine("Посада: 1 - менеджер, 2 - розробник, 3 - інший співробітник");
        int type = ReadInt("Тип: ", 1, 3);

        string fullName = ReadNonEmpty("ПІБ: ");
        int baseSalary = ReadInt("Базова зарплата: ");

        try
        {
            Employee employee = type switch
            {
                1 => new Manager(fullName, baseSalary, ReadInt("Кількість підлеглих: ")),
                2 => new Developer(fullName, baseSalary, ReadLevel()),
                _ => new Employee(fullName, baseSalary)
            };

            employees.Add(employee);
            Console.WriteLine($"Додано: {employee.FullName} ({employee.Position}).");
        }
        catch (InvalidSalaryException ex)
        {
            Console.WriteLine($"Помилка зарплати: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка вхідних даних: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Операцію додавання завершено.");
        }

        return true;
    }

    static bool HandleShowAll(List<Employee> employees)
    {
        PrintTable(employees);
        return true;
    }

    static bool HandleShowPayroll(List<Employee> employees)
    {
        long total = 0;

        foreach (Employee employee in employees)
        {
            total += employee.CalculateSalary();
        }

        Console.WriteLine($"Співробітників: {employees.Count}");
        Console.WriteLine($"Сумарний фонд заробітної плати: {total} грн");
        return true;
    }

    static bool HandleShowSorted(List<Employee> employees)
    {
        List<Employee> sorted = new(employees);
        sorted.Sort((a, b) => b.CompareTo(a));
        PrintTable(sorted);
        return true;
    }

    static bool HandleChangeSalary(List<Employee> employees)
    {
        for (int i = 0; i < employees.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {employees[i].FullName} - {employees[i].BaseSalary} грн");
        }

        int index = ReadInt("Номер співробітника: ", 1, employees.Count) - 1;
        int newSalary = ReadInt("Нова базова зарплата: ");

        try
        {
            employees[index].BaseSalary = newSalary;
            Console.WriteLine($"Базову зарплату змінено. Нова зарплата: {employees[index].CalculateSalary()} грн");
        }
        catch (InvalidSalaryException ex)
        {
            Console.WriteLine($"Помилка зарплати: {ex.Message}");
        }

        return true;
    }

    static bool HandleShowAverageByPosition(List<Employee> employees)
    {
        Dictionary<string, long> totals = new();
        Dictionary<string, int> counts = new();

        foreach (Employee employee in employees)
        {
            totals[employee.Position] = totals.GetValueOrDefault(employee.Position) + employee.CalculateSalary();
            counts[employee.Position] = counts.GetValueOrDefault(employee.Position) + 1;
        }

        Console.WriteLine("=== Середня зарплата по посаді ===");

        foreach (string position in totals.Keys)
        {
            double average = (double)totals[position] / counts[position];
            Console.WriteLine($"{position,-14} {average,10:F2} грн (співробітників: {counts[position]})");
        }

        return true;
    }

    static void PrintTable(List<Employee> employees)
    {
        Console.WriteLine($"{"ПІБ",-25} {"Посада",-14} {"Ставка",8} {"Зарплата",10}   Деталі");
        Console.WriteLine(new string('-', 80));

        foreach (Employee employee in employees)
        {
            employee.PrintInfo();
        }
    }

    static Level ReadLevel()
    {
        Console.WriteLine("Рівень: 1 - Junior, 2 - Middle, 3 - Senior");

        return ReadInt("Рівень: ", 1, 3) switch
        {
            1 => Level.Junior,
            2 => Level.Middle,
            _ => Level.Senior
        };
    }

    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Значення не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
