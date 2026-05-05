using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        double[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        Array.Sort(numbers);
        int n = numbers.Length;

        //mean
        double mean = 0;
        for (int i = 0; i < n; i++)
            mean += numbers[i];
        mean = mean / n;
        Console.WriteLine(" Mean = " + Math.Round(mean, 4));

        //mode                                    
        double mode = numbers[0];
        int MaxCount = 0;
        for (int i = 0; i < n; i++)
        {
            int count = 0;
            for (int j = 0; j < n; j++)
                if (numbers[j] == numbers[i])
                    count++;
            if (count > MaxCount)
            {
                MaxCount = count;
                mode = numbers[i];
            }
        }
        Console.WriteLine(" Mode = " + mode);

        //median                                        
        double median;
        if (n % 2 == 0)
            median = (numbers[n / 2 - 1] + numbers[n / 2]) / 2.0;
        else
            median = numbers[n / 2];
        Console.WriteLine("Median = " + median);

        //variance
        double variance = 0;
        for (int i = 0; i < n; i++)
            variance += (numbers[i] - mean) * (numbers[i] - mean);
        variance = variance / n;
        Console.WriteLine("Variance = " + Math.Round(variance, 4));

        // P20
        double P20 = Project(numbers, 20);
        Console.WriteLine("P20 = " + P20);

        //P50
        double P50 = Project(numbers, 50);
        Console.WriteLine("P50 = " + P50);

        // first quartile 
        double Q1 = Project(numbers, 25);
        Console.WriteLine(" First Quartile  = " + Q1);

        // second quartile 
        double Q2 = Project(numbers, 50);
        Console.WriteLine(" Second Quartile  = " + Q2);

        // third quartile
        double Q3 = Project(numbers, 75);
        Console.WriteLine("Third Quartile = " + Q3);

        // range
        double range = numbers[n - 1] - numbers[0];
        Console.WriteLine("Range = " + range);

        // interquartile range
        double IQR = Q3 - Q1;
        Console.WriteLine(" Interquartile Range  = " + IQR);

        //  standard deviation
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine("Standard Deviation = " + Math.Round(stdDev, 4));

        //summation of deviations
        double sumDeviations = 0;
        for (int i = 0; i < n; i++)
            sumDeviations += (numbers[i] - mean);
        Console.WriteLine("Summation of Deviations = " + Math.Round(sumDeviations, 4));
    }

    static double Project(double[] data, double p)
    {
        double pos = (p / 100.0) * (data.Length + 1);

        if (pos <= 1) return data[0];
        if (pos >= data.Length) return data[data.Length - 1];

        int index = (int)pos;
        double fraction = pos - index;

        return data[index - 1] + fraction * (data[index] - data[index - 1]);
    }
}
