using System.Text;
using System.Windows;
using System.Windows.Media;

namespace EuclideanAlgorithm;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CalculateButton_Click(object sender, RoutedEventArgs e)
    {
        if (!long.TryParse(NumberAInput.Text, out long a) || a <= 0)
        {
            ShowError("Введіть коректне додатне число для a");
            return;
        }

        if (!long.TryParse(NumberBInput.Text, out long b) || b <= 0)
        {
            ShowError("Введіть коректне додатне число для b");
            return;
        }

        var steps = new StringBuilder();
        long gcd = EuclideanGCD(a, b, steps);

        DisplayResult(a, b, gcd, steps.ToString());
    }

    private long EuclideanGCD(long a, long b, StringBuilder steps)
    {
        long originalA = a;
        long originalB = b;
        int stepNumber = 1;

        steps.AppendLine($"Початкові значення: a = {a}, b = {b}");
        steps.AppendLine(new string('─', 50));

        while (b != 0)
        {
            long remainder = a % b;
            long quotient = a / b;

            steps.AppendLine($"Крок {stepNumber}:");
            steps.AppendLine($"  {a} = {b} × {quotient} + {remainder}");
            steps.AppendLine($"  НСД({a}, {b}) = НСД({b}, {remainder})");
            steps.AppendLine();

            a = b;
            b = remainder;
            stepNumber++;
        }

        steps.AppendLine(new string('─', 50));
        steps.AppendLine($"Результат: НСД({originalA}, {originalB}) = {a}");

        return a;
    }

    private void DisplayResult(long a, long b, long gcd, string steps)
    {
        bool areCoprime = gcd == 1;

        if (areCoprime)
        {
            ResultText.Text = $"НСД({a}, {b}) = {gcd}\n✓ Числа {a} та {b} є ВЗАЄМНО ПРОСТИМИ";
            ResultText.Foreground = new SolidColorBrush(Colors.Green);
        }
        else
        {
            ResultText.Text = $"НСД({a}, {b}) = {gcd}\n✗ Числа {a} та {b} НЕ є взаємно простими";
            ResultText.Foreground = new SolidColorBrush(Colors.OrangeRed);
        }

        StepsText.Text = steps;
    }

    private void ShowError(string message)
    {
        ResultText.Text = $"❌ Помилка: {message}";
        ResultText.Foreground = new SolidColorBrush(Colors.Red);
        StepsText.Text = string.Empty;
    }
}
