using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Numerics;

namespace InverseElementCalc;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CalculateButton_Click(object sender, RoutedEventArgs e)
    {
        if (!long.TryParse(ElementAInput.Text, out long a) || a <= 0)
        {
            ShowError("Введіть коректне додатне число для елемента a");
            return;
        }

        if (!long.TryParse(ModulusInput.Text, out long m) || m <= 1)
        {
            ShowError("Введіть коректне число для модуля m (m > 1)");
            return;
        }

        a = a % m;
        if (a == 0)
        {
            ShowError("Елемент a не може бути кратним модуля m");
            return;
        }

        long gcd = GCD(a, m);
        if (gcd != 1)
        {
            ShowNoInverse(a, m, gcd);
            return;
        }

        CalculateInverseElement(a, m);
    }

    private void CalculateInverseElement(long a, long m)
    {
        long phi = CalculateEulerPhi(m, out var primeFactors);

        long exponent = phi - 1;
        BigInteger inverse = BigInteger.ModPow(a, exponent, m);

        DisplayResults(a, m, (long)inverse, phi, exponent, primeFactors);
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

    private void DisplayResults(long a, long m, long inverse, long phi, long exponent, 
                                List<(long prime, int power)> primeFactors)
    {
        ResultText.Text = $"a⁻¹ = {inverse}";
        ResultText.Foreground = new SolidColorBrush(Color.FromRgb(255, 111, 0));

        GcdCheckBorder.BorderBrush = new SolidColorBrush(Colors.Green);
        GcdCheckBorder.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
        GcdCheckText.Text = $"✓ НСД({a}, {m}) = 1\n✓ Числа {a} та {m} взаємно прості\n✓ Зворотний елемент існує";
        GcdCheckText.Foreground = new SolidColorBrush(Colors.Green);

        var eulerText = new StringBuilder();
        
        if (primeFactors.Count == 1 && primeFactors[0].power == 1 && primeFactors[0].prime == m)
        {
            eulerText.AppendLine($"Оскільки m = {m} — просте число:");
            eulerText.AppendLine($"φ({m}) = {m} - 1 = {phi}");
        }
        else
        {
            eulerText.AppendLine($"Розкладання m = {m}:");
            eulerText.AppendLine($"m = {string.Join(" × ", primeFactors.Select(f => f.power > 1 ? $"{f.prime}^{f.power}" : f.prime.ToString()))}");
            eulerText.AppendLine();
            eulerText.AppendLine($"φ({m}) = {phi}");
        }
        
        EulerPhiText.Text = eulerText.ToString();

        var steps = new StringBuilder();
        steps.AppendLine($"Крок 1: Обчислюємо φ(m) = φ({m}) = {phi}");
        steps.AppendLine();
        steps.AppendLine($"Крок 2: Обчислюємо степінь: φ(m) - 1 = {phi} - 1 = {exponent}");
        steps.AppendLine();
        steps.AppendLine($"Крок 3: Обчислюємо a⁻¹:");
        steps.AppendLine($"a⁻¹ = a^(φ(m)-1) mod m");
        steps.AppendLine($"a⁻¹ = {a}^{exponent} mod {m}");
        steps.AppendLine($"a⁻¹ = {inverse}");
        
        CalculationStepsText.Text = steps.ToString();

        long verification = (a * inverse) % m;
        
        VerificationBorder.BorderBrush = new SolidColorBrush(Colors.Green);
        VerificationBorder.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
        
        var verificationText = new StringBuilder();
        verificationText.AppendLine("Перевірка: a × a⁻¹ ≡ 1 (mod m)");
        verificationText.AppendLine();
        verificationText.AppendLine($"{a} × {inverse} mod {m} = {verification}");
        verificationText.AppendLine();
        
        if (verification == 1)
        {
            verificationText.AppendLine($"✓ ПЕРЕВІРКА ПРОЙДЕНА: {a} × {inverse} ≡ 1 (mod {m})");
            VerificationText.Foreground = new SolidColorBrush(Colors.Green);
        }
        else
        {
            verificationText.AppendLine($"✗ Помилка в обчисленнях!");
            VerificationText.Foreground = new SolidColorBrush(Colors.Red);
        }
        
        VerificationText.Text = verificationText.ToString();
    }

    private void ShowNoInverse(long a, long m, long gcd)
    {
        ResultText.Text = "Зворотний елемент НЕ існує!";
        ResultText.Foreground = new SolidColorBrush(Colors.Red);

        GcdCheckBorder.BorderBrush = new SolidColorBrush(Colors.Red);
        GcdCheckBorder.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));
        GcdCheckText.Text = $"✗ НСД({a}, {m}) = {gcd} ≠ 1\n✗ Числа {a} та {m} НЕ взаємно прості\n✗ Зворотний елемент не існує в групі G({m}, *)";
        GcdCheckText.Foreground = new SolidColorBrush(Colors.Red);

        EulerPhiText.Text = $"Для існування зворотного елемента необхідно, щоб НСД(a, m) = 1.\nВиберіть інше значення a або m.";
        CalculationStepsText.Text = "Обчислення неможливе через відсутність взаємної простоти.";
        
        VerificationBorder.Visibility = Visibility.Collapsed;
    }

    private void ShowError(string message)
    {
        ResultText.Text = $"❌ Помилка: {message}";
        ResultText.Foreground = new SolidColorBrush(Colors.Red);
        
        GcdCheckText.Text = string.Empty;
        EulerPhiText.Text = string.Empty;
        CalculationStepsText.Text = string.Empty;
        VerificationText.Text = string.Empty;
        
        VerificationBorder.Visibility = Visibility.Collapsed;
    }
}
