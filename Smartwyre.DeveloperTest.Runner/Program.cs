using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Diagnostics;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection()
            .AddScoped<IRebateDataStore, RebateDataStore>()
            .AddScoped<IProductDataStore, ProductDataStore>()
            .AddScoped<IRebateService, RebateService>()
            .AddScoped<IIncentiveCalculationStrategy, FixedRateRebateStrategy>()            
            .BuildServiceProvider();

        var rebateService = services.GetRequiredService<IRebateService>();

        PromptUserForInputValue(rebateService);
    }

    public static void PromptUserForInputValue(IRebateService rebateService)
    {
        Console.WriteLine("Enter Rebate Identifier:");
        string rebateIdentifier = Console.ReadLine();
        Console.WriteLine("Enter Product Identifier:");
        string productIdentifier = Console.ReadLine();
        Console.WriteLine("Enter Volume:");
        string volumeInput = Console.ReadLine();
        decimal volume;

        while (!decimal.TryParse(volumeInput, out volume))
        {
            Console.WriteLine("Invalid input. Please enter a valid decimal number for Volume:");
            volumeInput = Console.ReadLine();
        }

        var request = new CalculateRebateRequest
        {
            RebateIdentifier = rebateIdentifier,
            ProductIdentifier = productIdentifier,
            Volume = volume
        };

        Stopwatch stopwatch = Stopwatch.StartNew();
        var result = rebateService.Calculate(request);
        stopwatch.Stop();

        if (result.Success)
        {
            Console.WriteLine("Rebate calculation successful.");
        }
        else
        {
            Console.WriteLine("Rebate calculation failed.");
        }

        Console.WriteLine($"Calculation Time: {stopwatch.ElapsedMilliseconds} ms");
    }
}
