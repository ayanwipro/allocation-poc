using Allocation.Core;
using Xunit;

namespace Allocation.Tests;

public class Kan9LeftoverAllocationTests
{
    [Fact]
    public void Allocate_AssignsLeftoverToLargestFraction()
    {
        // Arrange
        // units = 7, weights sum = 10 -> exact shares:
        // STORE-101: 7 * 2/10 = 1.4  (fraction 0.4)
        // STORE-205: 7 * 5/10 = 3.5  (fraction 0.5) <- should receive leftover
        // STORE-303: 7 * 3/10 = 2.1  (fraction 0.1)
        var result = AllocationSplitter.Allocate(7, new Dictionary<string, decimal>
        {
            ["STORE-101"] = 2,
            ["STORE-205"] = 5,
            ["STORE-303"] = 3,
        });

        // Assert
        // The leftover 1 unit must go to STORE-205 because it has the largest fractional remainder (0.5).
        Assert.Equal(1, result["STORE-101"]);
        Assert.Equal(4, result["STORE-205"]);
        Assert.Equal(2, result["STORE-303"]);
        Assert.Equal(7, result.Values.Sum());
    }
}
