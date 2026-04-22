namespace LotkaVolterra;

// ════════════════════════════════════════════════════════════
//  Аналіз результатів
// ════════════════════════════════════════════════════════════

/// <summary>
/// Обчислює статистику по результатах симуляції
/// </summary>
public class ResultAnalyzer
{
    private readonly List<SimulationPoint> _data;

    public ResultAnalyzer(List<SimulationPoint> data)
    {
        _data = data;
    }

    /// <summary>Максимальна кількість жертв за весь час</summary>
    public double MaxPrey      => _data.Max(p => p.State.Prey);

    /// <summary>Мінімальна кількість жертв за весь час</summary>
    public double MinPrey      => _data.Min(p => p.State.Prey);

    /// <summary>Максимальна кількість хижаків за весь час</summary>
    public double MaxPredator  => _data.Max(p => p.State.Predator);

    /// <summary>Мінімальна кількість хижаків за весь час</summary>
    public double MinPredator  => _data.Min(p => p.State.Predator);

    /// <summary>Середня кількість жертв</summary>
    public double AvgPrey      => _data.Average(p => p.State.Prey);

    /// <summary>Середня кількість хижаків</summary>
    public double AvgPredator  => _data.Average(p => p.State.Predator);

    /// <summary>Час, коли жертви досягли максимуму</summary>
    public double TimeAtMaxPrey
    {
        get
        {
            var pt = _data.OrderByDescending(p => p.State.Prey).First();
            return pt.Time;
        }
    }

    /// <summary>Оцінка часу між першим і другим піком жертв (приблизний період)</summary>
    public double EstimatePeriod()
    {
        double maxVal   = MaxPrey;
        double threshold = maxVal * 0.95;

        var peaks = new List<double>();
        for (int i = 1; i < _data.Count - 1; i++)
        {
            double prev = _data[i - 1].State.Prey;
            double curr = _data[i].State.Prey;
            double next = _data[i + 1].State.Prey;

            if (curr > prev && curr > next && curr >= threshold)
                peaks.Add(_data[i].Time);
        }

        if (peaks.Count >= 2)
            return peaks[1] - peaks[0];

        return double.NaN;
    }

    public void PrintSummary()
    {
        double period = EstimatePeriod();
        Console.WriteLine("─── Analysis ─────────────────────");
        Console.WriteLine($"  Preys:   max={MaxPrey,8:F2}  min={MinPrey,8:F2}  avg={AvgPrey,8:F2}");
        Console.WriteLine($"  Predator:   max={MaxPredator,8:F2}  min={MinPredator,8:F2}  avg={AvgPredator,8:F2}");
        Console.WriteLine($"  The first surge in casualties under t = {TimeAtMaxPrey:F2}");
        Console.WriteLine(double.IsNaN(period)
            ? "  Period of oscillation: could not be determined"
            : $"  Approximate period of oscillation ≈ {period:F2}");
        Console.WriteLine();
    }
}


// ════════════════════════════════════════════════════════════
//  Вивід таблиці в консоль
// ════════════════════════════════════════════════════════════

/// <summary>
/// Форматований вивід результатів у консоль
/// </summary>
public static class ResultPrinter
{
    /// <summary>
    /// Виводить таблицю результатів, беручи кожен <paramref name="step"/>-й запис
    /// </summary>
    public static void PrintTable(List<SimulationPoint> data, int step = 1)
    {
        Console.WriteLine("─── Result table (every 10th step) ──");
        Console.WriteLine($"{"Time (t)",10} │ {"Prey y(t)",14} │ {"Predator X(t)",14}");
        Console.WriteLine(new string('─', 46));

        for (int i = 0; i < data.Count; i += step)
        {
            var pt = data[i];
            Console.WriteLine($"{pt.Time,10:F2} │ {pt.State.Prey,14:F4} │ {pt.State.Predator,14:F4}");
        }
    }
}


// ════════════════════════════════════════════════════════════
//  Експорт у CSV
// ════════════════════════════════════════════════════════════

/// <summary>
/// Зберігає результати симуляції у CSV-файл
/// </summary>
public static class CsvExporter
{
    /// <summary>
    /// Записує список точок у файл <paramref name="filePath"/>
    /// </summary>
    public static void Export(List<SimulationPoint> data, string filePath)
    {
        using var writer = new StreamWriter(filePath);

        // Заголовок
        writer.WriteLine("time,prey,predator");

        // Дані
        foreach (var pt in data)
        {
            writer.WriteLine(
                $"{pt.Time.ToString(System.Globalization.CultureInfo.InvariantCulture)};" +
                $"{pt.State.Prey.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)};" +
                $"{pt.State.Predator.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)}");
        }
    }
}
