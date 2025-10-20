using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smartwyre.DeveloperTest.Services
{
    public interface IIncentiveCalculationStrategy
    {
        IncentiveType Type { get; }
        (bool success, decimal amount) Calculate(Rebate rebate, Product product, decimal volume);
        bool CanCalculate(Product product);
    }
}
