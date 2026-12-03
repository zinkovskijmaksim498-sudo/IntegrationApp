using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace IntegrationApp
{
    public sealed record PlotSeries(string Title, Brush Stroke, IReadOnlyList<Point> Points, bool MarkersOnly = false);

    public sealed class PlotCanvas : Canvas
    {
        private const double Pad = 45;
        private const double MarkerSize = 7;

        public static readonly DependencyProperty SeriesProperty = DependencyProperty.Register(
            nameof(Series), typeof(IReadOnlyList<PlotSeries>), typeof(PlotCanvas),
            new PropertyMetadata(null, (d, _) => ((PlotCanvas)d).Redraw()));

        public IReadOnlyList<PlotSeries>? Series
        {
            get => (IReadOnlyList<PlotSeries>?)GetValue(SeriesProperty);
            set => SetValue(SeriesProperty, value);
        }

        public PlotCanvas()
        {
            ClipToBounds = true;
            Background = Brushes.White;
            SizeChanged += (_, _) => Redraw();
        }

        private void Redraw()
        {
            Children.Clear();
            var all = Series?.SelectMany(s => s.Points).ToList();
            if (all == null || all.Count == 0 || ActualWidth <= 2 * Pad || ActualHeight <= 2 * Pad) return;

            double minX = all.Min(p => p.X), maxX = all.Max(p => p.X);
            double minY = all.Min(p => p.Y), maxY = all.Max(p => p.Y);
            double spanX = maxX > minX ? maxX - minX : 1, spanY = maxY > minY ? maxY - minY : 1;

            Point Map(Point p) => new(
                Pad + (p.X - minX) / spanX * (ActualWidth - 2 * Pad),
                ActualHeight - Pad - (p.Y - minY) / spanY * (ActualHeight - 2 * Pad));

            Children.Add(new Line { X1 = Pad, Y1 = Pad, X2 = Pad, Y2 = ActualHeight - Pad, Stroke = Brushes.Gray });
            Children.Add(new Line { X1 = Pad, Y1 = ActualHeight - Pad, X2 = ActualWidth - Pad, Y2 = ActualHeight - Pad, Stroke = Brushes.Gray });
            AddLabel($"{maxY:G4}", 2, Pad - 8);
            AddLabel($"{minY:G4}", 2, ActualHeight - Pad - 8);
            AddLabel($"{minX:G4}", Pad, ActualHeight - Pad + 4);
            AddLabel($"{maxX:G4}", ActualWidth - Pad - 20, ActualHeight - Pad + 4);

            double legendY = 4;
            foreach (var series in Series!)
            {
                if (series.MarkersOnly)
                {
                    foreach (var point in series.Points.Select(Map))
                    {
                        var dot = new Ellipse { Width = MarkerSize, Height = MarkerSize, Fill = series.Stroke };
                        SetLeft(dot, point.X - MarkerSize / 2);
                        SetTop(dot, point.Y - MarkerSize / 2);
                        Children.Add(dot);
                    }
                }
                else
                {
                    Children.Add(new Polyline
                    {
                        Stroke = series.Stroke,
                        StrokeThickness = 1.6,
                        Points = new PointCollection(series.Points.Select(Map))
                    });
                }
                AddLabel("■ " + series.Title, Math.Max(Pad, ActualWidth - 210), legendY, series.Stroke);
                legendY += 15;
            }
        }

        private void AddLabel(string text, double x, double y, Brush? brush = null)
        {
            var label = new TextBlock { Text = text, FontSize = 11, Foreground = brush ?? Brushes.Black };
            SetLeft(label, x);
            SetTop(label, y);
            Children.Add(label);
        }
    }
}
