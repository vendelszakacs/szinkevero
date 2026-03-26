using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace szinkevero
{
    public partial class MainWindow : Window
    {
        private readonly Random _random = new();

        public MainWindow()
        {
            InitializeComponent();
            RedSlider.Value = 63;
            GreenSlider.Value = 235;
            BlueSlider.Value = 145;
            UpdateColorPreview();
        }

        private void ColorSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateColorPreview();
        }

        private void BrushSizeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            BrushSizeTextBlock.Text = $"Ecset vastagság: {(int)BrushSizeSlider.Value}";
        }

        private void RandomColorButton_Click(object sender, RoutedEventArgs e)
        {
            if (!LockRedCheckBox.IsChecked.GetValueOrDefault())
            {
                RedSlider.Value = _random.Next(0, 256);
            }

            if (!LockGreenCheckBox.IsChecked.GetValueOrDefault())
            {
                GreenSlider.Value = _random.Next(0, 256);
            }

            if (!LockBlueCheckBox.IsChecked.GetValueOrDefault())
            {
                BlueSlider.Value = _random.Next(0, 256);
            }

            UpdateColorPreview();
        }

        private void ResetColorButton_Click(object sender, RoutedEventArgs e)
        {
            if (!LockRedCheckBox.IsChecked.GetValueOrDefault())
            {
                RedSlider.Value = 0;
            }

            if (!LockGreenCheckBox.IsChecked.GetValueOrDefault())
            {
                GreenSlider.Value = 0;
            }

            if (!LockBlueCheckBox.IsChecked.GetValueOrDefault())
            {
                BlueSlider.Value = 0;
            }

            UpdateColorPreview();
        }

        private void ClearCanvasButton_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
        }

        private void DrawingCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point position = e.GetPosition(DrawingCanvas);
            double size = BrushSizeSlider.Value;
            Shape shape = CreateShape(size);
            Color selectedColor = GetSelectedColor();

            shape.Fill = new SolidColorBrush(selectedColor);
            shape.Stroke = Brushes.Transparent;

            Canvas.SetLeft(shape, position.X - (size / 2));
            Canvas.SetTop(shape, position.Y - (size / 2));
            DrawingCanvas.Children.Add(shape);
        }

        private Shape CreateShape(double size)
        {
            if (SquareRadioButton.IsChecked.GetValueOrDefault())
            {
                return new Rectangle
                {
                    Width = size,
                    Height = size
                };
            }

            return new Ellipse
            {
                Width = size,
                Height = size
            };
        }

        private void UpdateColorPreview()
        {
            Color currentColor = GetSelectedColor();
            PreviewRectangle.Fill = new SolidColorBrush(currentColor);
            RgbTextBlock.Text = $"RGB: ({currentColor.R}, {currentColor.G}, {currentColor.B})";
            HexTextBlock.Text = $"HEX: #{currentColor.R:X2}{currentColor.G:X2}{currentColor.B:X2}";
        }

        private Color GetSelectedColor()
        {
            return Color.FromRgb((byte)RedSlider.Value, (byte)GreenSlider.Value, (byte)BlueSlider.Value);
        }
    }
}