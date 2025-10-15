using System;
using System.Collections.Generic;

public class GreyWolfOptimizerExtended
{
    // Member variables
    private int populationSize; // Population size
    private int maxIterations; // Maximum number of iterations
    private double lowerBound; // Lower bound of variables
    private double upperBound; // Upper bound of variables
    private double a; // Convergence factor
    private List<Wolf> wolves; // Population of grey wolves
    private Wolf alpha; // Alpha wolf
    private Wolf beta; // Beta wolf
    private Wolf delta; // Delta wolf

    // Wolf class
    private class Wolf
    {
        public double[] Position; // Position
        public double Fitness; // Fitness value

        public Wolf(int dimension, double lowerBound, double upperBound)
        {
            Position = new double[dimension];
            for (int i = 0; i < dimension; i++)
            {
                Position[i] = RandomHelper.NextDouble(lowerBound, upperBound);
            }
            Fitness = double.MaxValue; // Initialized to the maximum value, indicating that the fitness has not been calculated
        }

        // Calculate fitness (defined according to the specific problem)
        public void CalculateFitness(Func<double[], double> fitnessFunction)
        {
            Fitness = fitnessFunction(Position);
        }
    }


      // Constructor
    public GreyWolfOptimizer(int populationSize, int maxIterations, int dimension, double lowerBound, double upperBound)
    {
        this.populationSize = populationSize;
        this.maxIterations = maxIterations;
        this.lowerBound = lowerBound;
        this.upperBound = upperBound;
        wolves = new List<Wolf>();

        // Initialize the population of grey wolves
        for (int i = 0; i < populationSize; i++)
        {
            wolves.Add(new Wolf(dimension, lowerBound, upperBound));
        }

        // Initialize the convergence factor
        a = 2.0;
    }

    // Initialization of population positions (already implemented in the Wolf constructor)

    // Calculate fitness
    private void CalculateFitness()
    {
        // Assume we have a target function as the fitness function
        Func<double[], double> fitnessFunction = x => -(x[0] - 10) * (x[0] - 10) + x[0] * Math.Sin(x[0]) * Math.Cos(2 * x[0]) - 5 * x[0] * Math.Sin(3 * x[0]);

        foreach (var wolf in wolves)
        {
            wolf.CalculateFitness(fitnessFunction);
        }

        // Select alpha, beta, and delta wolves
        alpha = wolves[0];
        beta = wolves[1];
        delta = wolves[2];

        for (int i = 1; i < wolves.Count; i++)
        {
            if (wolves[i].Fitness < alpha.Fitness)
            {
                alpha = wolves[i];
            }
            else if (wolves[i].Fitness < beta.Fitness && wolves[i].Fitness != alpha.Fitness)
            {
                beta = wolves[i];
            }
            else if (wolves[i].Fitness < delta.Fitness && wolves[i].Fitness != alpha.Fitness && wolves[i].Fitness != beta.Fitness)
            {
                delta = wolves[i];
            }
        }
    }


   // Update wolf positions
private void UpdateWolfPositions()
{
    for (int i = 0; i < wolves.Count; i++)
    {
        var wolf = wolves[i];

        double[] A1 = GenerateCoefficientVector(a);
        double[] C1 = GenerateCoefficientVector(2.0);
        double[] D_alpha = Array.ConvertAll(wolf.Position, x => Math.Abs(C1[Array.IndexOf(wolf.Position, x)] * alpha.Position[Array.IndexOf(wolf.Position, x)] - x));
        double[] X1 = Array.ConvertAll(alpha.Position, x => x - A1[Array.IndexOf(alpha.Position, x)] * D_alpha[Array.IndexOf(D_alpha, Math.Abs(x - wolf.Position[Array.IndexOf(wolf.Position, x)]))]);

        double[] A2 = GenerateCoefficientVector(a);
        double[] C2 = GenerateCoefficientVector(2.0);
        double[] D_beta = Array.ConvertAll(wolf.Position, x => Math.Abs(C2[Array.IndexOf(wolf.Position, x)] * beta.Position[Array.IndexOf(wolf.Position, x)] - x));
        double[] X2 = Array.ConvertAll(beta.Position, x => x - A2[Array.IndexOf(beta.Position, x)] * D_beta[Array.IndexOf(D_beta, Math.Abs(x - wolf.Position[Array.IndexOf(wolf.Position, x)]))]);

        double[] A3 = GenerateCoefficientVector(a);
        double[] C3 = GenerateCoefficientVector(2.0);
        double[] D_delta = Array.ConvertAll(wolf.Position, x => Math.Abs(C3[Array.IndexOf(wolf.Position, x)] * delta.Position[Array.IndexOf(wolf.Position, x)] - x));
        double[] X3 = Array.ConvertAll(delta.Position, x => x - A3[Array.IndexOf(delta.Position, x)] * D_delta[Array.IndexOf(D_delta, Math.Abs(x - wolf.Position[Array.IndexOf(wolf.Position, x)]))]);

        wolf.Position = Array.ConvertAll(X1, x => x + Array.ConvertAll(X2, xi => xi + Array.ConvertAll(X3, xii => xii) / 3.0)[Array.IndexOf(X2, xi)] / 3.0);

        // Ensure positions are within boundaries
        for (int j = 0; j < wolf.Position.Length; j++)
        {
            if (wolf.Position[j] < lowerBound) wolf.Position[j] = lowerBound;
            if (wolf.Position[j] > upperBound) wolf.Position[j] = upperBound;
        }
    }
}

// Generate coefficient vectors A and C
private double[] GenerateCoefficientVector(double scale)
{
    int length = alpha.Position.Length;
    double[] vector = new double[length];
    for (int i = 0; i < length; i++)
    {
        vector[i] = scale * RandomHelper.NextDouble(0, 1) * 2 - scale; // For vector A
        // vector[i] = RandomHelper.NextDouble(0, 2); // For vector C (if needed to generate C vector, use this line)
    }
    return vector;
}

// Run the algorithm
public Wolf Run()
{
    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        CalculateFitness();
        UpdateWolfPositions();
        a = a - 2.0 / maxIterations; // Update convergence factor
    }
    return alpha; // Return the best solution
}

  // Random number helper class
private static class RandomHelper
{
    private static readonly Random random = new Random();

    public static double NextDouble(double minValue, double maxValue)
    {
        return minValue + (maxValue - minValue) * random.NextDouble();
    }
}
}

// Usage example
public class Program
{
    public static void Main()
    {
        int populationSize = 30;
        int maxIterations = 100;
        int dimension = 1;
        double lowerBound = 0;
        double upperBound = 20;

        GreyWolfOptimizer gwo = new GreyWolfOptimizer(populationSize, maxIterations, dimension, lowerBound, upperBound);
        Wolf bestWolf = gwo.Run();

        Console.WriteLine("Best solution position: " + string.Join(", ", bestWolf.Position));
        Console.WriteLine("Best solution fitness: " + bestWolf.Fitness);
    }
}



































