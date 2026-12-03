namespace IntegrationApp
{
    public interface IIntegrator
    {
        string Name { get; }
        double Integrate(Func<double, double> f, double a, double b, int intervals);
    }

    internal static class Step
    {
        public static double Of(double a, double b, int intervals)
        {
            if (intervals <= 0) throw new ArgumentOutOfRangeException(nameof(intervals), "n має бути додатним.");
            return (b - a) / intervals;
        }
    }

    public sealed class RectangleIntegrator : IIntegrator
    {
        public string Name => "Середні прямокутники";

        public double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            double h = Step.Of(a, b, intervals), sum = 0;
            for (int i = 0; i < intervals; i++) sum += f(a + (i + 0.5) * h);
            return h * sum;
        }
    }

    public sealed class TrapezoidIntegrator : IIntegrator
    {
        public string Name => "Трапеції";

        public double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            double h = Step.Of(a, b, intervals), sum = (f(a) + f(b)) / 2;
            for (int i = 1; i < intervals; i++) sum += f(a + i * h);
            return h * sum;
        }
    }

    public sealed class SimpsonIntegrator : IIntegrator
    {
        public string Name => "Сімпсон";

        public double Integrate(Func<double, double> f, double a, double b, int intervals)
        {
            double h = Step.Of(a, b, intervals);
            if (intervals % 2 != 0) throw new ArgumentException("Для методу Сімпсона n має бути парним.");
            double sum = f(a) + f(b);
            for (int i = 1; i < intervals; i++) sum += (i % 2 == 1 ? 4 : 2) * f(a + i * h);
            return h / 3 * sum;
        }
    }

    public sealed record TestFunction(string Name, Func<double, double> F, Func<double, double> Antiderivative,
        Func<double, double, bool>? IsDefined = null)
    {
        public static IReadOnlyList<TestFunction> All { get; } = new[]
        {
            new TestFunction("sin(x)", Math.Sin, x => -Math.Cos(x)),
            new TestFunction("x", x => x, x => x * x / 2),
            new TestFunction("x³", x => x * x * x, x => x * x * x * x / 4),
            new TestFunction("eˣ", Math.Exp, Math.Exp),
            new TestFunction("1/(1+x²)", x => 1 / (1 + x * x), Math.Atan),
            new TestFunction("1/x", x => 1 / x, x => Math.Log(Math.Abs(x)), (a, b) => a * b > 0),
        };
    }
}
