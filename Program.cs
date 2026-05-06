using System;

namespace Program1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

            int n = data.Length;

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (data[i] > data[j])
                    {
                        int temp = data[i];
                        data[i] = data[j];
                        data[j] = temp;
                    }
                }
            }

            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += data[i];
            }
            double mean = sum / n;

            double median;
            if (n % 2 == 0)
                median = (data[n / 2 - 1] + data[n / 2]) / 2.0;
            else
                median = data[n / 2];

            int mode = data[0];
            int maxCount = 1;

            for (int i = 0; i < n; i++)
            {
                int count = 1;
                for (int j = i + 1; j < n; j++)
                {
                    if (data[i] == data[j])
                        count++;
                }

                if (count > maxCount)
                {
                    maxCount = count;
                    mode = data[i];
                }
            }

            double variance = 0;
            for (int i = 0; i < n; i++)
            {
                variance += (data[i] - mean) * (data[i] - mean);
            }
            variance = variance / n;

            double std = Math.Sqrt(variance);

            double q1 = data[n / 4];
            double q2 = median;
            double q3 = data[(3 * n) / 4];

            double p20 = data[(20 * n) / 100];
            double p50 = q2;

            double iqr = q3 - q1;

            int range = data[n - 1] - data[0];

            double sumDev = 0;
            for (int i = 0; i < n; i++)
            {
                sumDev += (data[i] - mean);
            }

            Console.WriteLine("Mean = " + mean);
            Console.WriteLine("Mode = " + mode);
            Console.WriteLine("Median = " + median);
            Console.WriteLine("Variance = " + variance);
            Console.WriteLine("Standard Deviation = " + std);

            Console.WriteLine("P20 = " + p20);
            Console.WriteLine("P50 = " + p50);
            Console.WriteLine("Q1 = " + q1);
            Console.WriteLine("Q2 = " + q2);
            Console.WriteLine("Q3 = " + q3);
            Console.WriteLine("Range = " + range);
            Console.WriteLine("IQR = " + iqr);
            Console.WriteLine("Sum of Deviations = " + sumDev);
        }
    }
}
