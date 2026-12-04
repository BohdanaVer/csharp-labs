using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace pr_4;

record LogEntry(string Server, DateTime Time, string Level, string Endpoint, int ResponseMs);

record ServerInfo(string Name, string Region, int SlaMs);

class Program
{
    static List<LogEntry> _logs = new();
    static bool _isLoaded;

    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    static readonly List<ServerInfo> _servers = new()
    {
        new("web-01", "Київ", 300),
        new("web-02", "Львів", 250),
        new("web-03", "Варшава", 400),
        new("web-04", "Франкфурт", 300),
    };

    static readonly Dictionary<string, int> _delays = new()
    {
        ["web-01"] = 2000,
        ["web-02"] = 1500,
        ["web-03"] = 1200,
        ["web-04"] = 1000,
    };

    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Моніторинг вебсерверів ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Завантажити журнали (одночасно)");
            Console.WriteLine("2. Завантажити журнали (послідовно)");
            Console.WriteLine("3. Статистика по серверах");
            Console.WriteLine("4. Порушення SLA");
            Console.WriteLine("5. Помилки за ендпоінтом");
            Console.WriteLine("6. Перевірка сервера на відповідність SLA");
            Console.WriteLine("7. Зберегти статистику у JSON-файл");
            Console.WriteLine("8. Топ-5 найповільніших запитів");

            Console.WriteLine("9. Завантажити журнали з таймаутом 1,5 с");

            int choice = ReadInt("Ваш вибір: ", 0, 9);

            isRunning = choice switch
            {
                1 => await HandleLoadAsync(parallel: true),
                2 => await HandleLoadAsync(parallel: false),
                3 => HandleServerStats(),
                4 => HandleSlaViolations(),
                5 => HandleErrorsByEndpoint(),
                6 => HandleCheckServer(),
                7 => await HandleSaveReportAsync(),
                8 => HandleTopSlowest(),
                9 => await HandleLoadWithTimeoutAsync(),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static async Task<List<LogEntry>> LoadLogsAsync(string server, int delayMs, CancellationToken ct = default)
    {
        await Task.Delay(delayMs, ct);

        DateTime now = DateTime.Now;

        return server switch
        {
            "web-01" => new List<LogEntry>
            {
                new(server, now.AddMinutes(-58), "INFO", "/api/products", 120),
                new(server, now.AddMinutes(-51), "INFO", "/api/orders", 210),
                new(server, now.AddMinutes(-44), "WARN", "/api/orders", 340),
                new(server, now.AddMinutes(-37), "ERROR", "/api/login", 520),
                new(server, now.AddMinutes(-30), "INFO", "/api/login", 95),
                new(server, now.AddMinutes(-22), "INFO", "/api/products", 180),
                new(server, now.AddMinutes(-15), "ERROR", "/api/orders", 610),
                new(server, now.AddMinutes(-8), "INFO", "/api/products", 140),
            },
            "web-02" => new List<LogEntry>
            {
                new(server, now.AddMinutes(-57), "INFO", "/api/login", 80),
                new(server, now.AddMinutes(-49), "INFO", "/api/products", 150),
                new(server, now.AddMinutes(-41), "WARN", "/api/products", 270),
                new(server, now.AddMinutes(-33), "INFO", "/api/orders", 200),
                new(server, now.AddMinutes(-26), "ERROR", "/api/orders", 450),
                new(server, now.AddMinutes(-19), "INFO", "/api/login", 110),
                new(server, now.AddMinutes(-12), "WARN", "/api/login", 260),
                new(server, now.AddMinutes(-6), "INFO", "/api/products", 130),
                new(server, now.AddMinutes(-2), "ERROR", "/api/login", 700),
            },
            "web-03" => new List<LogEntry>
            {
                new(server, now.AddMinutes(-55), "INFO", "/api/orders", 220),
                new(server, now.AddMinutes(-47), "INFO", "/api/products", 190),
                new(server, now.AddMinutes(-39), "INFO", "/api/login", 150),
                new(server, now.AddMinutes(-31), "INFO", "/api/orders", 310),
                new(server, now.AddMinutes(-24), "WARN", "/api/products", 380),
                new(server, now.AddMinutes(-17), "INFO", "/api/login", 170),
                new(server, now.AddMinutes(-9), "INFO", "/api/orders", 260),
            },
            _ => new List<LogEntry>()
        };
    }

    static async Task<bool> HandleLoadAsync(bool parallel)
    {
        Console.WriteLine(parallel ? "Одночасне завантаження..." : "Послідовне завантаження...");
        var sw = Stopwatch.StartNew();
        List<LogEntry>[] parts;

        if (parallel)
        {
            var tasks = new List<Task<List<LogEntry>>>();

            foreach (ServerInfo server in _servers)
            {
                tasks.Add(LoadLogsAsync(server.Name, _delays[server.Name]));
            }

            parts = await Task.WhenAll(tasks);
        }
        else
        {
            var list = new List<List<LogEntry>>();

            foreach (ServerInfo server in _servers)
            {
                list.Add(await LoadLogsAsync(server.Name, _delays[server.Name]));
            }

            parts = list.ToArray();
        }

        sw.Stop();

        _logs = parts.SelectMany(p => p).ToList();
        _isLoaded = true;

        Console.WriteLine($"Усього записів: {_logs.Count}, час: {sw.ElapsedMilliseconds} мс.");
        return true;
    }

    static async Task<bool> HandleLoadWithTimeoutAsync()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1.5));
        var tasks = _servers.Select(s => LoadLogsAsync(s.Name, _delays[s.Name], cts.Token)).ToList();

        try
        {
            List<LogEntry>[] parts = await Task.WhenAll(tasks);
            _logs = parts.SelectMany(p => p).ToList();
            _isLoaded = true;
            Console.WriteLine($"Усього записів: {_logs.Count}.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Таймаут: не всі сервери відповіли за 1,5 с. Дані не оновлено.");
        }

        return true;
    }

    static List<ServerStats> BuildServerStats() =>
        _servers
            .GroupJoin(
                _logs,
                s => s.Name,
                l => l.Server,
                (s, entries) => new { Server = s, Entries = entries.ToList() })
            .Select(x => new ServerStats(
                x.Server.Name,
                x.Server.Region,
                x.Entries.Count,
                x.Entries.Count(e => e.Level == "INFO"),
                x.Entries.Count(e => e.Level == "WARN"),
                x.Entries.Count(e => e.Level == "ERROR"),
                x.Entries.Any() ? Math.Round(x.Entries.Average(e => e.ResponseMs), 1) : null,
                x.Entries.Any() ? x.Entries.Max(e => e.ResponseMs) : null))
            .OrderBy(s => s.Server)
            .ToList();

    static bool HandleServerStats()
    {
        if (!HasData())
        {
            return true;
        }

        Console.WriteLine($"{"Сервер",-8} {"Регіон",-10} {"Усього",6} {"INFO",5} {"WARN",5} {"ERROR",6} {"Сер., мс",9} {"Макс., мс",10}");
        Console.WriteLine(new string('-', 66));

        foreach (ServerStats s in BuildServerStats())
        {
            if (s.Total == 0)
            {
                Console.WriteLine($"{s.Server,-8} {s.Region,-10} немає запитів");
                continue;
            }

            Console.WriteLine($"{s.Server,-8} {s.Region,-10} {s.Total,6} {s.Info,5} {s.Warn,5} {s.Error,6} {s.AvgResponseMs,9:F1} {s.MaxResponseMs,10}");
        }

        return true;
    }

    static bool HandleSlaViolations()
    {
        if (!HasData())
        {
            return true;
        }

        var violations =
            (from l in _logs
             join s in _servers on l.Server equals s.Name
             where l.ResponseMs > s.SlaMs
             orderby l.Server, l.ResponseMs descending
             select new { l.Server, l.Time, l.Endpoint, l.ResponseMs, s.SlaMs, Excess = l.ResponseMs - s.SlaMs })
            .ToList();

        if (violations.Count == 0)
        {
            Console.WriteLine("Порушень SLA не виявлено.");
            return true;
        }

        Console.WriteLine($"Порушень SLA: {violations.Count}");

        foreach (var v in violations)
        {
            Console.WriteLine($"{v.Server} {v.Time:HH:mm} {v.Endpoint,-14} {v.ResponseMs} мс (SLA {v.SlaMs} мс, +{v.Excess} мс)");
        }

        return true;
    }

    static bool HandleErrorsByEndpoint()
    {
        if (!HasData())
        {
            return true;
        }

        string endpoint = ReadNonEmpty("Ендпоінт (наприклад, /api/orders): ");

        var errors = _logs
            .Where(l => l.Level == "ERROR" && string.Equals(l.Endpoint, endpoint, StringComparison.OrdinalIgnoreCase))
            .OrderBy(l => l.Time)
            .ThenBy(l => l.Server)
            .Select(l => new { l.Time, l.Server, l.ResponseMs })
            .ToList();

        if (errors.Count == 0)
        {
            Console.WriteLine($"Помилок для {endpoint} не знайдено.");
            return true;
        }

        foreach (var e in errors)
        {
            Console.WriteLine($"{e.Time:HH:mm:ss} {e.Server} — {e.ResponseMs} мс");
        }

        return true;
    }

    static bool HandleCheckServer()
    {
        if (!HasData())
        {
            return true;
        }

        string name = ReadNonEmpty("Назва сервера (web-01 … web-04): ");
        ServerInfo? server = _servers.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));

        if (server is null)
        {
            Console.WriteLine("Сервер не знайдено в довіднику.");
            return true;
        }

        var entries = _logs.Where(l => l.Server == server.Name).ToList();

        if (!entries.Any())
        {
            Console.WriteLine($"{server.Name}: немає даних для перевірки.");
            return true;
        }

        bool allWithinSla = entries.All(l => l.ResponseMs <= server.SlaMs);

        if (allWithinSla)
        {
            Console.WriteLine($"{server.Name}: усі {entries.Count} запитів вклалися в SLA ({server.SlaMs} мс).");
        }
        else
        {
            int violations = entries.Count(l => l.ResponseMs > server.SlaMs);
            Console.WriteLine($"{server.Name}: є порушення SLA — {violations} з {entries.Count} запитів довші за {server.SlaMs} мс.");
        }

        return true;
    }

    static async Task<bool> HandleSaveReportAsync()
    {
        if (!HasData())
        {
            return true;
        }

        var report = new
        {
            GeneratedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            TotalEntries = _logs.Count,
            Servers = BuildServerStats()
        };

        string json = JsonSerializer.Serialize(report, _jsonOptions);
        const string fileName = "server-stats.json";

        try
        {
            await File.WriteAllTextAsync(fileName, json);
            Console.WriteLine($"Звіт збережено у файл {fileName}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
        }

        return true;
    }

    static bool HandleTopSlowest()
    {
        if (!HasData())
        {
            return true;
        }

        var top = _logs
            .OrderByDescending(l => l.ResponseMs)
            .Take(5)
            .Select(l => new { l.Server, l.Endpoint, l.ResponseMs, l.Level });

        foreach (var t in top)
        {
            Console.WriteLine($"{t.ResponseMs,5} мс  {t.Server}  {t.Endpoint,-14} [{t.Level}]");
        }

        return true;
    }

    static bool HasData()
    {
        if (_isLoaded)
        {
            return true;
        }

        Console.WriteLine("Немає даних. Спочатку завантажте журнали (пункт 1 або 2).");
        return false;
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

record ServerStats(string Server, string Region, int Total, int Info, int Warn, int Error,
                   double? AvgResponseMs, int? MaxResponseMs);
