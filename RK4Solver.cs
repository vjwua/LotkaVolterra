namespace LotkaVolterra;

/// <summary>
/// Чисельний розв'язувач методом Рунге–Кутти 4-го порядку (RK4)
/// для системи диференціальних рівнянь Лотки–Вольтерра
/// </summary>
public class RK4Solver
{
    private readonly ModelParameters _params;

    public RK4Solver(ModelParameters parameters)
    {
        _params = parameters;
    }

    // ────────────────────────────────────────────────────────
    //  Праві частини системи ДР (рівняння моделі)
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// dy/dt = a·y − b·y·X
    /// Зростання жертв мінус втрати від хижацтва
    /// </summary>
    private double PreyDerivative(double prey, double predator)
        => _params.PreyGrowthRate * prey
         - _params.InteractionRate * prey * predator;

    /// <summary>
    /// dX/dt = −b·X + b·y·X
    /// Смертність хижаків плюс приріст від полювання
    /// </summary>
    private double PredatorDerivative(double prey, double predator)
        => -_params.InteractionRate * predator
         +  _params.InteractionRate * prey * predator;

    // ────────────────────────────────────────────────────────
    //  Один крок методу RK4
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// Виконує один крок інтегрування RK4 і повертає новий стан популяцій
    /// </summary>
    private PopulationState Step(PopulationState current)
    {
        double dt = _params.Dt;
        double y  = current.Prey;
        double x  = current.Predator;

        // k1 — похідна на початку кроку
        double k1y = PreyDerivative(y, x);
        double k1x = PredatorDerivative(y, x);

        // k2 — похідна в середині кроку (оцінка через k1)
        double k2y = PreyDerivative(y + dt / 2 * k1y, x + dt / 2 * k1x);
        double k2x = PredatorDerivative(y + dt / 2 * k1y, x + dt / 2 * k1x);

        // k3 — похідна в середині кроку (оцінка через k2)
        double k3y = PreyDerivative(y + dt / 2 * k2y, x + dt / 2 * k2x);
        double k3x = PredatorDerivative(y + dt / 2 * k2y, x + dt / 2 * k2x);

        // k4 — похідна в кінці кроку
        double k4y = PreyDerivative(y + dt * k3y, x + dt * k3x);
        double k4x = PredatorDerivative(y + dt * k3y, x + dt * k3x);

        // Зважена сума → новий стан
        double newY = y + dt / 6.0 * (k1y + 2 * k2y + 2 * k3y + k4y);
        double newX = x + dt / 6.0 * (k1x + 2 * k2x + 2 * k3x + k4x);

        // Захист від від'ємних значень (фізично неможливих)
        newY = Math.Max(newY, 1e-10);
        newX = Math.Max(newX, 1e-10);

        return new PopulationState(newY, newX);
    }

    // ────────────────────────────────────────────────────────
    //  Повна симуляція
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// Розв'язує систему від t=0 до tMax і повертає список точок
    /// </summary>
    public List<SimulationPoint> Solve(PopulationState initial)
    {
        int capacity = (int)(_params.TMax / _params.Dt) + 1;
        var results  = new List<SimulationPoint>(capacity);

        double t = 0.0;
        var    state = initial;

        while (t <= _params.TMax)
        {
            results.Add(new SimulationPoint(Math.Round(t, 4), state));
            state = Step(state);
            t    += _params.Dt;
        }

        return results;
    }
}
