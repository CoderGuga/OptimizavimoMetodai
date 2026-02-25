class Program
{
    static void Main()
    {
        //RunDalijimasPusiau();
        //RunAuksinisPjuvis();
        RunNiutonoMetodas();
    }

    static double Function(double x)
    {
        int a = 5, b = 9;

        return Math.Pow(Math.Pow(x, 2) - a, 2) / b - 1;
    }

    static void RunDalijimasPusiau()
    {
        DalijimasPusiau algo = new();

        algo.Operacija(0, 10, Function);

        Console.WriteLine("Dalijimas pusiau: ");
        Console.WriteLine($"Minimum: {algo.min}");
        Console.WriteLine($"Iterations: {algo.iterCount}");
        Console.WriteLine($"Function Calls: {algo.funcCallCount}");
        foreach (float x in algo.mins)
            Console.WriteLine($"Minimum: {x}");
    }

    static void RunAuksinisPjuvis()
    {
        AuksinisPjuvis algo = new();

        algo.Operacija(0, 10, Function);

        Console.WriteLine("Auksinis pjuvis: ");
        Console.WriteLine($"Minimum: {algo.min}");
        Console.WriteLine($"Iterations: {algo.iterCount}");
        Console.WriteLine($"Function Calls: {algo.funcCallCount}");
        foreach (float x in algo.mins)
            Console.WriteLine($"Minimum: {x}");
    }

    static void RunNiutonoMetodas()
    {
        var newton = new NiutonoMetodas();

        double f(double x) => Function(x);

        double df(double x) => Derivative(f, x);
        double ddf(double x) => SecondDerivative(f, x);

        newton.Operacija(
            x0: 5f,          // starting point
            df: df,
            ddf: ddf,
            eps: 1e-6f
        );

        Console.WriteLine("Niutono metodas: ");
        Console.WriteLine($"Minimum at x = {newton.min}");
        Console.WriteLine($"Iterations = {newton.iterCount}");
        Console.WriteLine($"Function calls = {newton.funcCallCount}");

        foreach (float x in newton.mins)
            Console.WriteLine($"Minimum: {x}");
    }

    static double Derivative(Func<double, double> f, double x, double h = 1e-6)
    {
        return (f(x + h) - f(x - h)) / (2 * h);
    }

    static double SecondDerivative(Func<double, double> f, double x, double h = 1e-4)
    {
        return (f(x + h) - 2 * f(x) + f(x - h)) / (h * h);
    }
}