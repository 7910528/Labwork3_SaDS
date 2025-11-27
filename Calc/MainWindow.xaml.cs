using System.Windows;
using System.Windows.Media;
using System.Numerics;

namespace Calc;

public partial class MainWindow : Window
{
    private readonly Random _random = new();
    
    public MainWindow()
    {
        InitializeComponent();
    }

    private void CheckPrimeButton_Click(object sender, RoutedEventArgs e)
    {
        if (!long.TryParse(NumberInput.Text, out long number) || number < 2)
        {
            PrimeResult.Text = "❌ Помилка: введіть ціле число більше 1";
            PrimeResult.Foreground = new SolidColorBrush(Colors.Red);
            return;
        }

        bool isPrime = FermatPrimalityTest(number);
        
        if (isPrime)
        {
            PrimeResult.Text = $"✓ Число {number} є простим (за тестом Ферма)";
            PrimeResult.Foreground = new SolidColorBrush(Colors.Green);
        }
        else
        {
            PrimeResult.Text = $"✗ Число {number} НЕ є простим";
            PrimeResult.Foreground = new SolidColorBrush(Colors.Red);
        }
    }

    private void GeneratePrimeButton_Click(object sender, RoutedEventArgs e)
    {
        if (!long.TryParse(LimitInput.Text, out long limit) || limit < 3)
        {
            GenerateResult.Text = "❌ Помилка: введіть число більше 2";
            GenerateResult.Foreground = new SolidColorBrush(Colors.Red);
            return;
        }

        long? primeNumber = GeneratePrimeNumber(limit);
        
        if (primeNumber.HasValue)
        {
            GenerateResult.Text = $"✓ Згенероване просте число: {primeNumber.Value}";
            GenerateResult.Foreground = new SolidColorBrush(Colors.Green);
        }
        else
        {
            GenerateResult.Text = $"❌ Не вдалося знайти просте число ≤ {limit}";
            GenerateResult.Foreground = new SolidColorBrush(Colors.Red);
        }
    }

    private bool FermatPrimalityTest(long p, int iterations = 10)
    {
        if (p < 2) return false;
        if (p == 2 || p == 3) return true;
        if (p % 2 == 0) return false;

        for (int i = 0; i < iterations; i++)
        {
            long a = _random.NextInt64(2, p - 1);
            
            BigInteger result = BigInteger.ModPow(a, p - 1, p);
            
            if (result != 1)
            {
                return false;
            }
        }
        
        return true;
    }

    private long? GeneratePrimeNumber(long upperLimit)
    {
        int maxAttempts = 1000;
        
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            long candidate = _random.NextInt64(3, upperLimit + 1);
            
            if (candidate % 2 == 0)
            {
                candidate--;
            }
            
            if (candidate >= 3 && FermatPrimalityTest(candidate))
            {
                return candidate;
            }
        }
        
        for (long candidate = upperLimit; candidate >= 2; candidate--)
        {
            if (FermatPrimalityTest(candidate))
            {
                return candidate;
            }
        }
        
        return null;
    }
}
