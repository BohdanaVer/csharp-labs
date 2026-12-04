using System.Globalization;
namespace UnitConverter;

class Program
{
    const double KmPerMile = 1.609344;
    const double KgPerPound = 0.45359237;
    const double AbsoluteZeroC = -273.15;
    const double AbsoluteZeroF = -459.67;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Конвертер величин ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. км → милі");
            Console.WriteLine("2. милі → км");
            Console.WriteLine("3. кг → фунти");
            Console.WriteLine("4. фунти → кг");
            Console.WriteLine("5. °C → °F");
            Console.WriteLine("6. °F → °C");

            int choice = ReadInt("Ваш вибір: ", 0, 6);

            isRunning = choice switch
            {
                1 => HandleConversion("км", "милі", KmToMiles, IsNonNegative, "Відстань не може бути від'ємною."),
                2 => HandleConversion("милі", "км", MilesToKm, IsNonNegative, "Відстань не може бути від'ємною."),
                3 => HandleConversion("кг", "фунти", KgToPounds, IsNonNegative, "Маса не може бути від'ємною."),
                4 => HandleConversion("фунти", "кг", PoundsToKg, IsNonNegative, "Маса не може бути від'ємною."),
                5 => HandleConversion("°C", "°F", CelsiusToFahrenheit, v => v >= AbsoluteZeroC,
                        $"Температура не може бути нижчою за абсолютний нуль ({AbsoluteZeroC} °C)."),
                6 => HandleConversion("°F", "°C", FahrenheitToCelsius, v => v >= AbsoluteZeroF,
                        $"Температура не може бути нижчою за абсолютний нуль ({AbsoluteZeroF} °F)."),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleConversion(string fromUnit, string toUnit, Func<double, double> convert,
                                 Func<double, bool> isValid, string errorMessage)
    {
        double value = ReadDouble($"Введіть значення ({fromUnit}): ");

        if (!isValid(value))
        {
            Console.WriteLine($"Попередження: {errorMessage} Конвертацію не виконано.");
            return true;
        }

        double result = convert(value);
        Console.WriteLine($"{value} {fromUnit} = {Math.Round(result, 2):F2} {toUnit}");
        return true;
    }

    static double KmToMiles(double km) => km / KmPerMile;

    static double MilesToKm(double miles) => miles * KmPerMile;

    static double KgToPounds(double kg) => kg / KgPerPound;

    static double PoundsToKg(double pounds) => pounds * KgPerPound;

    static double CelsiusToFahrenheit(double celsius) => celsius * 9 / 5 + 32;

    static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

    static bool IsNonNegative(double value) => value >= 0;

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            string normalized = (input ?? string.Empty).Trim().Replace(',', '.');

            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && double.IsFinite(value))
            {
                return value;
            }

            Console.WriteLine("Некоректне значення. Введіть число (наприклад, 12.5).");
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
