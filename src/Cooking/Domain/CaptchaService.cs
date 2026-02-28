using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Cooking.Services
{
    public class CaptchaService
    {
        private readonly Random _random = new Random();
        private string _captchaText;

        public string CurrentCaptcha => _captchaText;

        public void Generate(Canvas canvas)
        {
            canvas.Children.Clear();
            _captchaText = GenerateText(4);

            DrawNoise(canvas);
            DrawSymbols(canvas);
            DrawDots(canvas);
        }

        public bool Validate(string input)
        {
            return string.Equals(input, _captchaText, StringComparison.OrdinalIgnoreCase);
        }

        private string GenerateText(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(
                Enumerable.Range(0, length)
                .Select(_ => chars[_random.Next(chars.Length)])
                .ToArray());
        }

        private void DrawSymbols(Canvas canvas)
        {
            for (int i = 0; i < _captchaText.Length; i++)
            {
                TextBlock tb = new TextBlock
                {
                    Text = _captchaText[i].ToString(),
                    FontSize = 30,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black,
                    RenderTransform = new RotateTransform(_random.Next(-25, 25))
                };

                Canvas.SetLeft(tb, 25 + i * 55 + _random.Next(-5, 5));
                Canvas.SetTop(tb, _random.Next(10, 35));

                canvas.Children.Add(tb);
            }
        }

        private void DrawNoise(Canvas canvas)
        {
            for (int i = 0; i < 8; i++)
            {
                Line line = new Line
                {
                    X1 = _random.Next(0, 260),
                    Y1 = _random.Next(0, 80),
                    X2 = _random.Next(0, 260),
                    Y2 = _random.Next(0, 80),
                    Stroke = Brushes.Gray,
                    StrokeThickness = 1
                };

                canvas.Children.Add(line);
            }
        }

        private void DrawDots(Canvas canvas)
        {
            for (int i = 0; i < 25; i++)
            {
                Ellipse dot = new Ellipse
                {
                    Width = 3,
                    Height = 3,
                    Fill = Brushes.DarkGray
                };

                Canvas.SetLeft(dot, _random.Next(0, 260));
                Canvas.SetTop(dot, _random.Next(0, 80));

                canvas.Children.Add(dot);
            }
        }
    }
}
