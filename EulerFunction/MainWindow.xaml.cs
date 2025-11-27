using System.Text;
using System.Windows;
using System.Windows.Media;

namespace EulerFunction;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CalculateButton_Click(object sender, RoutedEventArgs e)
    {
        if (!long.TryParse(NumberInput.Text, out long n) || n <= 0)
        {
            ShowError("Введіть коректне додатне число");
            return;
        }

        long phi = CalculateEulerPhi(n, out var primeFactors);

        DisplayResults(n, phi, primeFactors);
    }

    private long CalculateEulerPhi(long n, out List<(long prime, int power)> primeFactors)
    {
        primeFactors = GetPrimeFactorization(n);
        
        long phi = n;

        foreach (var (prime, _) in primeFactors)
        {
            phi = phi / prime * (prime - 1);
        }

        return phi;
    }

    private List<(long prime, int power)> GetPrimeFactorization(long n)
    {
        var factors = new List<(long, int)>();
        long temp = n;

        if (temp % 2 == 0)
        {
            int count = 0;
            while (temp % 2 == 0)
            {
                count++;
                temp /= 2;
            }
            factors.Add((2, count));
        }

        for (long i = 3; i * i <= temp; i += 2)
        {
            if (temp % i == 0)
            {
                int count = 0;
                while (temp % i == 0)
                {
                    count++;
                    temp /= i;
                }
                factors.Add((i, count));
            }
        }

        if (temp > 2)
        {
            factors.Add((temp, 1));
        }

        return factors;
    }

    private long GCD(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    private List<long> GetCoprimeNumbers(long n, long phi)
    {
        var coprimes = new List<long>();

        if (n <= 100)
        {
            for (long i = 1; i < n; i++)
            {
                if (GCD(i, n) == 1)
                {
                    coprimes.Add(i);
                }
            }
        }

        return coprimes;
    }

    private void DisplayResults(long n, long phi, List<(long prime, int power)> primeFactors)
    {
        ResultText.Text = $"φ({n}) = {phi}";
        ResultText.Foreground = new SolidColorBrush(Color.FromRgb(103, 58, 183));

        var factorization = new StringBuilder();
        if (primeFactors.Count == 0 || (primeFactors.Count == 1 && primeFactors[0].power == 1 && primeFactors[0].prime == n))
        {
            factorization.Append($"{n} — просте число");
        }
        else
        {
            factorization.Append($"{n} = ");
            factorization.Append(string.Join(" × ", primeFactors.Select(f =>
                f.power > 1 ? $"{f.prime}^{f.power}" : f.prime.ToString())));
        }
        FactorizationText.Text = factorization.ToString();

        var calculation = new StringBuilder();
        calculation.AppendLine($"φ({n}) = n × ∏(1 - 1/p)");
        calculation.AppendLine();

        if (primeFactors.Count == 0 || (primeFactors.Count == 1 && primeFactors[0].prime == n))
        {
            calculation.AppendLine($"Оскільки {n} — просте число:");
            calculation.AppendLine($"φ({n}) = {n} - 1 = {phi}");
        }
        else
        {
            calculation.Append($"φ({n}) = {n}");
            foreach (var (prime, _) in primeFactors)
            {
                calculation.Append($" × (1 - 1/{prime})");
            }
            calculation.AppendLine();
            
            calculation.Append($"φ({n}) = {n}");
            foreach (var (prime, _) in primeFactors)
            {
                calculation.Append($" × {prime - 1}/{prime}");
            }
            calculation.AppendLine();
            
            calculation.AppendLine($"φ({n}) = {phi}");
        }

        CalculationText.Text = calculation.ToString();

        var coprimes = GetCoprimeNumbers(n, phi);
        
        if (coprimes.Count > 0)
        {
            CoprimeListHeader.Text = $"Числа, взаємно прості з {n} (всього {phi}):";
            CoprimeListText.Text = string.Join(", ", coprimes);
        }
        else
        {
            CoprimeListHeader.Text = $"Кількість чисел, взаємно простих з {n}:";
            CoprimeListText.Text = $"{phi} чисел (занадто багато для відображення)";
        }
    }

    private void ShowError(string message)
    {
        ResultText.Text = $"❌ Помилка: {message}";
        ResultText.Foreground = new SolidColorBrush(Colors.Red);
        FactorizationText.Text = string.Empty;
        CalculationText.Text = string.Empty;
        CoprimeListHeader.Text = string.Empty;
        CoprimeListText.Text = string.Empty;
    }
}
