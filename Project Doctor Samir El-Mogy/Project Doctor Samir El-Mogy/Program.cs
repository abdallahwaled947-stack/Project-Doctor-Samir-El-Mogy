using System.Collections.Immutable; 
int[] Numbers = {115,182,191,31,196,1099,5,172,10,179,83,21,20,21,186,177,195,193,188,199,62,109,105,183,110 };
Array.Sort(Numbers);
double SumNumbers = 0;
double Sum = 0;    
for (int i=0; i<Numbers.Length; i++)
{
    SumNumbers += Numbers[i];
}
double Mean = SumNumbers / Numbers.Length;
Console.WriteLine($"The Mean is {Mean}");
int n = Numbers.Length;
if (n % 2==0) // n is even 
{
    Console.WriteLine("The Median is " + (((Numbers[(n / 2)-1] + Numbers[(n/2)])/2)));
}
else //n is odd
{
    Console.WriteLine("The Median is " + Numbers[((n + 1)/2)-1]);
}
for (int x=0;x<Numbers.Length;x++ )
{
    Sum += Math.Pow((Numbers[x] - Mean), 2);
}
Console.WriteLine("The variance is " + Sum / (Numbers.Length-1));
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
Console.WriteLine("P20 = " + Percentile(Numbers, 20));
Console.WriteLine("P50 = " + Percentile(Numbers, 50));
// Third Quartile = P75
Console.WriteLine("Third Quartile = " + Percentile(Numbers, 75));
// Second Quartile = P50
Console.WriteLine("Second Quartile = " + Percentile(Numbers, 50));
// Interquartile Range = P75 - P25
Console.WriteLine("Interquartile Range = " + (Percentile(Numbers, 75)- Percentile(Numbers, 25)));
Console.WriteLine("The Range is " + (Numbers[Numbers.Length - 1] - Numbers[0]));
Console.WriteLine("The Standard Deviation is " + Math.Sqrt(Sum / (Numbers.Length-1))); //Standard Deviation = Math.Sqrt(variance)
decimal Sumdivision = 0;
for (int i = 0; i < Numbers.Length; i++)
{
     Sumdivision += (decimal)(Numbers[i]-Mean);
}
Console.WriteLine("The Summation of division is " + Sumdivision);
int mode = Numbers[0];
int maxCount = 0;

for (int i = 0; i < Numbers.Length; i++)
{
    int count = 0;

    for (int j = 0; j < Numbers.Length; j++)
    {
        if (Numbers[i] == Numbers[j])
        {
            count++;
        }
    }

    if (count > maxCount)
    {
        maxCount = count;
        mode = Numbers[i];
    }
}
Console.WriteLine("Mode is " + mode);