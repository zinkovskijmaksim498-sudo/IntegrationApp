using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace IntegrationApp
{
    public sealed record ResultRow(string Method, string Value, string AbsoluteError, string RelativeError);

    public sealed class MainViewModel : ValidatableObject
    {
        private const int MaxIntervals = 1_000_000;
        private const double ZeroTolerance = 1e-12;
        private static readonly int[] ConvergenceSteps = { 10, 20, 40, 80, 160 };
        private static readonly Brush[] Palette = { Brushes.OrangeRed, Brushes.SeaGreen, Brushes.SteelBlue, Brushes.Purple };

        private string _a = "0", _b = "3.141592653589793", _n = "10", _status = "", _selectedResult = "";
        private IReadOnlyList<ResultRow>? _results;
        private IReadOnlyList<PlotSeries>? _errorCurves;

        public MainViewModel()
        {
            CalculateCommand = new RelayCommand(CalculateAll);
            CalculateSelectedCommand = new RelayCommand(CalculateSelected);
            SelectedFunction = Functions[0];
            SelectedIntegrator = Integrators[0];
            CalculateAll();
        }

        public IReadOnlyList<IIntegrator> Integrators { get; } =
            new IIntegrator[] { new RectangleIntegrator(), new TrapezoidIntegrator(), new SimpsonIntegrator() };

        public IReadOnlyList<TestFunction> Functions => TestFunction.All;

        public TestFunction SelectedFunction { get; set; }
        public IIntegrator SelectedIntegrator { get; set; }

        public string A { get => _a; set => Set(ref _a, value); }
        public string B { get => _b; set => Set(ref _b, value); }
        public string N { get => _n; set => Set(ref _n, value); }
        public string Status { get => _status; private set => Set(ref _status, value); }
        public string SelectedResult { get => _selectedResult; private set => Set(ref _selectedResult, value); }
        public IReadOnlyList<ResultRow>? Results { get => _results; private set => Set(ref _results, value); }
        public IReadOnlyList<PlotSeries>? ErrorCurves { get => _errorCurves; private set => Set(ref _errorCurves, value); }

        public ICommand CalculateCommand { get; }
        public ICommand CalculateSelectedCommand { get; }

        private bool TryRead(out double a, out double b, out int n)
        {
            bool okA = NumberInput.TryParse(A, out a);
            bool okB = NumberInput.TryParse(B, out b);
            bool okN = int.TryParse(N, out n) && n > 0 && n <= MaxIntervals;
            SetError(nameof(A), okA ? null : "Введіть число");
            SetError(nameof(B), okB ? null : "Введіть число");
            SetError(nameof(N), okN ? null : $"Ціле від 1 до {MaxIntervals}");

            if (HasErrors) Status = "Виправте помилки введення.";
            else if (SelectedFunction.IsDefined?.Invoke(a, b) == false) Status = "Функція не визначена на цьому відрізку.";
            else
            {
                Status = a > b ? "a > b: інтеграл береться зі зміненим знаком." : "";
                return true;
            }
            Results = null;
            ErrorCurves = null;
            SelectedResult = "";
            return false;
        }

        private double Exact(double a, double b) => SelectedFunction.Antiderivative(b) - SelectedFunction.Antiderivative(a);

        private ResultRow Row(IIntegrator integrator, double a, double b, int n)
        {
            try
            {
                double exact = Exact(a, b);
                double value = integrator.Integrate(SelectedFunction.F, a, b, n);
                double error = Math.Abs(value - exact);
                string relative = Math.Abs(exact) < ZeroTolerance ? "— (еталон 0)" : (error / Math.Abs(exact)).ToString("E3");
                return new ResultRow(integrator.Name, value.ToString("G12"), error.ToString("E3"), relative);
            }
            catch (ArgumentException ex)
            {
                return new ResultRow(integrator.Name, ex.Message, "—", "—");
            }
        }

        private void CalculateSelected()
        {
            if (!TryRead(out double a, out double b, out int n)) return;
            ResultRow row = Row(SelectedIntegrator, a, b, n);
            SelectedResult = $"{row.Method}: {row.Value} (абс. похибка {row.AbsoluteError})";
        }

        private void CalculateAll()
        {
            if (!TryRead(out double a, out double b, out int n)) return;
            double exact = Exact(a, b);
            Results = Integrators.Select(i => Row(i, a, b, n)).ToList();
            ErrorCurves = Integrators.Select((integrator, index) => new PlotSeries(
                "lg похибки: " + integrator.Name,
                Palette[index % Palette.Length],
                ConvergenceSteps.Select(steps => new Point(steps, Math.Log10(Math.Max(
                    Math.Abs(integrator.Integrate(SelectedFunction.F, a, b, steps) - exact), 1e-17)))).ToList()
            )).ToList();
            Status = $"Еталон F(b) − F(a) = {exact:G12}. {Status}";
        }
    }
}
