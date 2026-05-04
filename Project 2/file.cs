int[] Numbers = { 9, 5, 8, 20, 30, 100, 73, 55, 80, 70, 50, 1000 };
//To calc Number is Normal or Outlier, I should calc IR and Upper ,Lower
Array.Sort(Numbers);
int n = Numbers.Length;
double Percentile(int[] arr, double p)
{

    double k = (p / 100.0) * n;

    if (k % 1 == 0) // k is integer
    {
        int index = (int)k;
        return (arr[index - 1] + arr[index]) / 2;
    }
    else  // k is not integer
    {
        int index = (int)Math.Round(k);
        return (arr[index - 1] + arr[index]) / 2;
    }
}
double P75 = Percentile(Numbers, 75);
double P25 = Percentile(Numbers, 25);
// IR = P75 - P25
double IR = P75 - P25;
// Upper = P75 + 1.5 * IR      Lower = P25 - 1.5 * IR
double Upper = P75 + 1.5 * IR;
double Lower = P25 - 1.5 * IR;
for (int i = 0; i < Numbers.Length; i++)
{
    if (Numbers[i] > Lower && Numbers[i] < Upper)
    {
        Console.WriteLine($"The {Numbers[i]} is Normal");
    }
    else
    {
        Console.WriteLine($"The {Numbers[i]} is Outlier");
    }
}
