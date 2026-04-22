// ============================================================
//  Модель Лотки–Вольтерра (хижак–жертва)
//  Чисельне розв'язання методом Рунге–Кутти 4-го порядку
// ============================================================

using LotkaVolterra;

var parameters = new ModelParameters(
    preyGrowthRate: 0.4,       // a — коефіцієнт приросту жертв
    interactionRate: 0.05,     // b — інтенсивність взаємодії
    tMax: 125.0,               // тривалість симуляції
    dt: 0.05                   // крок інтегрування
);

var initialState = new PopulationState(
    prey: 10.0,                // y(0) — початкова кількість жертв
    predator: 10.0             // X(0) — початкова кількість хижаків
);

Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║      Lotka–Volterra model  (RK4)         ║");
Console.WriteLine("╚══════════════════════════════════════════╝\n");

parameters.Print();
initialState.Print();

var solver = new RK4Solver(parameters);
var results = solver.Solve(initialState);

var analyzer = new ResultAnalyzer(results);
analyzer.PrintSummary();

ResultPrinter.PrintTable(results, step: 10);

string csvPath = "results.csv"; //use full project path
CsvExporter.Export(results, csvPath);
Console.WriteLine($"\nResults are saved in: {csvPath}");
