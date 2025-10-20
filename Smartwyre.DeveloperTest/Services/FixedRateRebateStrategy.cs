using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services
{
    public class FixedRateRebateStrategy : IIncentiveCalculationStrategy
    {
        public IncentiveType Type => IncentiveType.FixedRateRebate;

        public bool CanCalculate(Product product) => product?.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate) ?? false;

        public (bool success, decimal amount) Calculate(Rebate rebate, Product product, decimal volume)
        {
            if (rebate?.Percentage == null || product?.Price == null || volume <= 0)
                return (false, 0);

            return (true, product.Price * rebate.Percentage * volume);
        }
    }
}
