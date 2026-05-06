using System;

namespace Program2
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



            double median;
            if (n % 2 == 0)
                median = (data[n / 2 - 1] + data[n / 2]) / 2.0;
            else
                median = data[n / 2];

            double q1 = data[n / 4];
            double q3 = data[(3 * n) / 4];

            double iqr = q3 - q1;

            double lower = q1 - 1.5 * iqr;
            double upper = q3 + 1.5 * iqr;

            Console.WriteLine("Outliers:");




            for (int i = 0; i < n; i++)
            {
                if (data[i] < lower || data[i] > upper)
                {
                    Console.WriteLine(data[i]);
                }
            }
        }
    }
}
