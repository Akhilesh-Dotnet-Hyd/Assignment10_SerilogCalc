using Serilog;
using System;



Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/calculator.log",rollingInterval: RollingInterval.Hour)
    .CreateLogger();
Log.Information("Calculator started.");
try
{

    Console.Write("Enter first number: ");
    double num1 = Convert.ToDouble(Console.ReadLine());
    Log.Information("First number entered: {Num1}", num1);

    Console.Write("Enter second number: ");
    double num2 = Convert.ToDouble(Console.ReadLine());
    Log.Information("Second number entered: {Num2}", num2);

    Console.Write("Enter operator (+, -, *, /): ");
    string op = Console.ReadLine();
    Log.Information("Operator entered: {Operator}", op);

    double result = op switch
    {
        "+" => num1 + num2,
        "-" => num1 - num2,
        "*" => num1 * num2,
        "/" => num2 == 0 ? throw new DivideByZeroException() : num1 / num2,
        _ => throw new InvalidOperationException("Invalid operator")
    };

    Console.WriteLine($"Result: {result}");
    Log.Information("Calculation successful. Result: {Result}", result);
}
catch (Exception ex)
{
    Log.Error(ex, "Error occurred.");
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    Log.Information("Calculator session ended.");
    Log.CloseAndFlush();
}