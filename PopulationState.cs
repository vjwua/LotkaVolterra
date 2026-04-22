namespace LotkaVolterra;

/// <summary>
/// Стан популяцій у певний момент часу
/// </summary>
public readonly struct PopulationState
{
    /// <summary>Кількість жертв y</summary>
    public double Prey     { get; }

    /// <summary>Кількість хижаків X</summary>
    public double Predator { get; }

    public PopulationState(double prey, double predator)
    {
        if (prey < 0)     throw new ArgumentException("The number of preys cannot be negative.");
        if (predator < 0) throw new ArgumentException("The number of predators cannot be negative.");

        Prey     = prey;
        Predator = predator;
    }

    /// <summary>Додавання двох станів (для RK4)</summary>
    public static PopulationState operator +(PopulationState a, PopulationState b)
        => new(a.Prey + b.Prey, a.Predator + b.Predator);

    /// <summary>Множення стану на скаляр (для RK4)</summary>
    public static PopulationState operator *(double scalar, PopulationState s)
        => new(scalar * s.Prey, scalar * s.Predator);

    public void Print()
    {
        Console.WriteLine("─── Starting conditions ────────────────────────");
        Console.WriteLine($"  y(0) — preys    = {Prey}");
        Console.WriteLine($"  X(0) — predator = {Predator}");
        Console.WriteLine();
    }

    public override string ToString() => $"(prey={Prey:F4}, predator={Predator:F4})";
}

/// <summary>
/// Одна точка результату симуляції: час + стан популяцій
/// </summary>
public readonly struct SimulationPoint
{
    public double          Time  { get; }
    public PopulationState State { get; }

    public SimulationPoint(double time, PopulationState state)
    {
        Time  = time;
        State = state;
    }
}
