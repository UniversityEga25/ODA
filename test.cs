using System;

class Program
{
    // Производные системы
    static double[] F(double t, double x, double y,
                      double z, double S0)
    {
        double S = S0 * (1 + Math.Cos(Math.PI * t / 12));

        double dx = 0.5 * (12 - x) + 0.5 * (y - x);

        double dy = 0.5 * (x - y)
                  + 0.25 * (z - y)
                  + 0.25 * (20 - y);

        double dz = 0.25 * (y - z)
                  + 0.5 * (20 - z)
                  + S;

        return new double[] { dx, dy, dz };
    }

    // Метод Рунге-Кутты 4-го порядка
    static double[] RK4(double t, double[] v,
                        double h, double S0)
    {
        double[] k1 = F(t, v[0], v[1], v[2], S0);

        double[] k2 = F(
            t + h / 2,
            v[0] + h * k1[0] / 2,
            v[1] + h * k1[1] / 2,
            v[2] + h * k1[2] / 2,
            S0);

        double[] k3 = F(
            t + h / 2,
            v[0] + h * k2[0] / 2,
            v[1] + h * k2[1] / 2,
            v[2] + h * k2[2] / 2,
            S0);

        double[] k4 = F(
            t + h,
            v[0] + h * k3[0],
            v[1] + h * k3[1],
            v[2] + h * k3[2],
            S0);

        double[] result = new double[3];

        for (int i = 0; i < 3; i++)
        {
            result[i] = v[i] + h / 6 *
                (k1[i] + 2 * k2[i] +
                 2 * k3[i] + k4[i]);
        }

        return result;
    }

    // Расчет средней температуры последнего дня
    static double AverageTemperature(double S0)
    {
        double h = 0.02;

        int stepsPerDay = (int)(24 / h);
        int days = 30;
        int totalSteps = stepsPerDay * days;

        double[] v = { 15, 19, 25 };

        double sum = 0;

        for (int i = 0; i < totalSteps; i++)
        {
            double t = i * h;
            double oldY = v[1];

            v = RK4(t, v, h, S0);

            // Учитываем только последний день
            if (i >= totalSteps - stepsPerDay)
            {
                sum += (oldY + v[1]) / 2 * h;
            }
        }

        return sum / 24;
    }

    static void Main()
    {
        double left = 0;
        double right = 100;

        double target = 21;

        // Метод половинного деления
        for (int i = 0; i < 40; i++)
        {
            double middle = (left + right) / 2;

            double average = AverageTemperature(middle);

            if (average < target)
                left = middle;
            else
                right = middle;
        }

        double S0 = (left + right) / 2;

        Console.WriteLine("=== Результат решения ===");

        Console.WriteLine(
            $"Необходимый солнечный приток S0 = {S0:F4}");

        Console.WriteLine(
            $"Средняя температура этажа = " +
            $"{AverageTemperature(S0):F4} C");

        Console.WriteLine();

        Console.WriteLine(
            $"Ответ: {Math.Round(S0)}");

        Console.ReadKey();
    }
}
