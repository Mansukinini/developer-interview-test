using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;
using System.Collections.Generic;
using System.Linq;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IEnumerable<IIncentiveCalculationStrategy> _calculationStrategies;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IIncentiveCalculationStrategy> calculationStrategies)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _calculationStrategies = calculationStrategies;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        if (rebate == null || product == null)
            return new CalculateRebateResult { Success = false };

        var strategy = _calculationStrategies.FirstOrDefault(s => s.Type == rebate.Incentive);
        if (strategy == null || !strategy.CanCalculate(product))
            return new CalculateRebateResult { Success = false };

        var (success, amount) = strategy.Calculate(rebate, product, request.Volume);
        if (!success)
            return new CalculateRebateResult { Success = false };

        var calculation = new RebateCalculation
        {
            RebateIdentifier = rebate.Identifier,
            Amount = amount,
            Identifier = product.Identifier
        };

        _rebateDataStore.StoreCalculationResult(calculation);

        return new CalculateRebateResult { Success = true };
    }
}
