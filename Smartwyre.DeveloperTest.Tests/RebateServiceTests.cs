using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests
{
    public class RebateServiceTests
    {
        [Fact]
        public void Calculate_WithValidFixedRateRebate_ReturnsSuccess()
        {
            // Arrange
            var rebateDataStore = new Mock<IRebateDataStore>();
            var productDataStore = new Mock<IProductDataStore>();

            var rebate = new Rebate
            {
                Identifier = "REB001",
                Incentive = IncentiveType.FixedRateRebate,
                Percentage = 0.1m
            };

            var product = new Product
            {
                Identifier = "PROD001",
                Price = 100m,
                SupportedIncentives = SupportedIncentiveType.FixedRateRebate
            };

            rebateDataStore.Setup(x => x.GetRebate("REB001")).Returns(rebate);
            productDataStore.Setup(x => x.GetProduct("PROD001")).Returns(product);

            var strategies = new[] { new FixedRateRebateStrategy() };
            var service = new RebateService(rebateDataStore.Object, productDataStore.Object, strategies);

            // Act
            var result = service.Calculate(new CalculateRebateRequest
            {
                RebateIdentifier = "REB001",
                ProductIdentifier = "PROD001",
                Volume = 1
            });

            // Assert
            Assert.True(result.Success);
            rebateDataStore.Verify(x => x.StoreCalculationResult(It.IsAny<RebateCalculation>()), Times.Once);
        }
    }
}
