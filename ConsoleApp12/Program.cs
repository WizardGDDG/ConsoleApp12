using ScottPlot;

class Program
{
    static void Main()
    {
        double k = 0.01;
        double L = 10;
        double v = 5;

        int n = 100;
        double h = 2 * L / n;
        double dt = 0.05;
        double s = k * dt / (h * h);

        double[] xx = new double[n + 1];
        double[] uu = new double[n + 1];
        double[] uu2 = new double[n + 1];

        for (int i = 0; i <= n; i++)
        {
            xx[i] = -L + i * h;
            uu[i] = Math.Exp(-xx[i] * xx[i] / 2);
        }

        Plot p = new Plot();
        p.Add.Scatter(xx, uu).Label = "0";

        int shag = (int)(v / dt);
        for (int j = 0; j < shag; j++)
        {
            for (int i = 1; i < n; i++)
            {
                uu2[i] = uu[i] + s * (uu[i - 1] - 2 * uu[i] + uu[i + 1]);
            }
            uu2[0] = 0;
            uu2[n] = 0;

            double[] t = uu;
            uu = uu2;
            uu2 = t;

            if (j == shag / 4) p.Add.Scatter(xx, uu).Label = "t/4";
            if (j == shag / 2) p.Add.Scatter(xx, uu).Label = "t/2";
        }

        p.Add.Scatter(xx, uu).Label = "kon";
        p.SavePng("graf.png", 800, 600);
        Console.WriteLine("ok");
    }
}
