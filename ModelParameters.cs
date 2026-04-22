namespace LotkaVolterra;

/// <summary>
/// Параметри моделі Лотки–Вольтерра
/// </summary>
public class ModelParameters
{
    /// <summary>a — коефіцієнт природного приросту жертв</summary>
    public double PreyGrowthRate { get; }

    /// <summary>b — коефіцієнт взаємодії (хижацтво / смертність хижаків)</summary>
    public double InteractionRate { get; }

    /// <summary>Максимальний час симуляції</summary>
    public double TMax { get; }

    /// <summary>Крок інтегрування</summary>
    public double Dt { get; }

    public ModelParameters(double preyGrowthRate, double interactionRate,
                           double tMax, double dt)
    {
        if (preyGrowthRate <= 0) throw new ArgumentException("a should be > 0", nameof(preyGrowthRate));
        if (interactionRate <= 0) throw new ArgumentException("b should be > 0", nameof(interactionRate));
        if (tMax <= 0)            throw new ArgumentException("tMax should be > 0", nameof(tMax));
        if (dt <= 0 || dt > tMax) throw new ArgumentException("dt should be (0, tMax)", nameof(dt));

        PreyGrowthRate   = preyGrowthRate;
        InteractionRate  = interactionRate;
        TMax             = tMax;
        Dt               = dt;
    }

    /// <summary>Рівноважна кількість жертв y* = b/b = 1 (спрощено b/b)</summary>
    public double EquilibriumPrey      => InteractionRate / InteractionRate; // = 1 у базовій моделі

    /// <summary>Рівноважна кількість хижаків X* = a/b</summary>
    public double EquilibriumPredator  => PreyGrowthRate / InteractionRate;

    public void Print()
    {
        Console.WriteLine("─── Parameters ───────────────────────");
        Console.WriteLine($"  a (prey growth )     = {PreyGrowthRate}");
        Console.WriteLine($"  b (interaction)      = {InteractionRate}");
        Console.WriteLine($"  Simulation time tMax = {TMax}");
        Console.WriteLine($"  Step dt              = {Dt}");
        Console.WriteLine($"  Equilibrium y*       ≈ {EquilibriumPrey:F2}");
        Console.WriteLine($"  Equilibrium X*       ≈ {EquilibriumPredator:F2}");
        Console.WriteLine();
    }
}
