using System.Globalization;

namespace pr_3;

class Program
{
    static string _tariffName = "стандартний";

    static readonly List<string> _history = new();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var tracker = new Tracker<Parcel>();
        tracker.Add(new Parcel("UA-1001", "Олена", 2m));
        tracker.Add(new Parcel("UA-1002", "Андрій", 5.5m));
        tracker.Add(new Parcel("UA-1003", "Ірина", 0.8m));

        tracker.StatusChanged += SendSms;
        tracker.StatusChanged += (sender, e) => _history.Add(
            $"{DateTime.Now:HH:mm:ss} {e.Item.TrackingNumber}: {e.OldStatus} → {e.NewStatus}");

        var letters = new Tracker<Letter>();
        letters.Add(new Letter("L-2001", 0.05m));
        letters.Add(new Letter("L-2002", 0.1m));
        letters.StatusChanged += (sender, e) =>
        {
            Console.WriteLine($"Лист {e.Item.TrackingNumber}: {e.OldStatus} → {e.NewStatus}");
            _history.Add($"{DateTime.Now:HH:mm:ss} {e.Item.TrackingNumber}: {e.OldStatus} → {e.NewStatus}");
        };

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Відстеження посилок ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Додати посилку");
            Console.WriteLine("2. Показати посилки");
            Console.WriteLine("3. Оновити статус посилки");
            Console.WriteLine("4. Обрати тариф");
            Console.WriteLine("5. Показати історію статусів");

            Console.WriteLine("6. Показати листи");
            Console.WriteLine("7. Оновити статус листа");

            int choice = ReadInt("Ваш вибір: ", 0, 7);

            isRunning = choice switch
            {
                1 => HandleAdd(tracker),
                2 => HandleShowAll(tracker),
                3 => HandleAdvance(tracker),
                4 => HandleChooseTariff(tracker),
                5 => HandleShowHistory(),
                6 => HandleShowLetters(letters),
                7 => HandleAdvanceLetter(letters),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void SendSms(object? sender, StatusChangedEventArgs<Parcel> e)
    {
        string text = e.NewStatus switch
        {
            ShipmentStatus.InTransit => "у дорозі",
            ShipmentStatus.Arrived => "прибула у відділення",
            ShipmentStatus.Received => "отримана",
            _ => "створена"
        };

        string message = $"SMS одержувачу {e.Item.Recipient}: посилка {e.Item.TrackingNumber} {text}";

        if (e.NewStatus == ShipmentStatus.Arrived && sender is Tracker<Parcel> tracker)
        {
            message += $". До сплати: {tracker.GetCost(e.Item):F2} грн, код отримання: {Random.Shared.Next(1000, 10000)}";
        }

        Console.WriteLine(message);
    }

    static bool HandleAdd(Tracker<Parcel> tracker)
    {
        string number = ReadNonEmpty("Номер посилки: ");
        string recipient = ReadNonEmpty("Одержувач: ");
        decimal weight = ReadDecimal("Вага, кг: ", min: 0.01m);

        try
        {
            tracker.Add(new Parcel(number, recipient, weight));
            Console.WriteLine("Посилку додано.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        return true;
    }

    static bool HandleShowAll(Tracker<Parcel> tracker)
    {
        if (tracker.Count == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        Console.WriteLine($"Посилки (тариф: {_tariffName})");

        tracker.ForEach(p => Console.WriteLine(
            $"{p.TrackingNumber}: {p.Status}, {p.WeightKg} кг, {tracker.GetCost(p):F2} грн, одержувач: {p.Recipient}"));

        return true;
    }

    static bool HandleAdvance(Tracker<Parcel> tracker)
    {
        string number = ReadNonEmpty("Номер посилки: ");
        Parcel? parcel = tracker.Find(number);

        if (parcel is null)
        {
            Console.WriteLine("Посилку не знайдено.");
        }
        else if (!tracker.AdvanceStatus(number))
        {
            Console.WriteLine($"Посилка {parcel.TrackingNumber} вже отримана, статус не змінюється.");
        }

        return true;
    }

    static bool HandleChooseTariff(Tracker<Parcel> tracker)
    {
        Console.WriteLine("0 - стандартний (вага × 40), 1 - фіксований (70 грн), 2 - експрес (100 + вага × 60), 3 - акційний (−20%)");
        int option = ReadInt("Тариф: ", 0, 3);

        Func<Parcel, decimal>? tariff = option switch
        {
            1 => p => 70m,
            2 => p => 100 + p.WeightKg * 60,
            3 => p => p.WeightKg * 40 * 0.8m,
            _ => null
        };

        _tariffName = option switch
        {
            1 => "фіксований",
            2 => "експрес",
            3 => "акційний",
            _ => "стандартний"
        };

        tracker.SetTariff(tariff);
        Console.WriteLine($"Обрано тариф: {_tariffName}.");
        return true;
    }

    static bool HandleShowHistory()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("Історія порожня.");
            return true;
        }

        _history.ForEach(line => Console.WriteLine(line));
        return true;
    }

    static bool HandleShowLetters(Tracker<Letter> letters)
    {
        Console.WriteLine("Листи");
        letters.ForEach(l => Console.WriteLine(
            $"{l.TrackingNumber}: {l.Status}, {l.WeightKg} кг, {letters.GetCost(l):F2} грн"));
        return true;
    }

    static bool HandleAdvanceLetter(Tracker<Letter> letters)
    {
        string number = ReadNonEmpty("Номер листа: ");

        if (!letters.AdvanceStatus(number))
        {
            Console.WriteLine("Лист не знайдено або вже отримано.");
        }

        return true;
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

    static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string normalized = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть число не менше {min}.");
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
