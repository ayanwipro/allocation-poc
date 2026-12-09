using Allocation.Core;
using Xunit;

namespace Allocation.Tests;

public class Kan9LeftoverAllocationTests
{
    [Fact]
    public void Allocate_AssignsLeftoverToLargestFraction()
    {
        // Arrange
        // High weight should get the leftover unit because its fractional remainder (0.625)
        // is larger than the lower weight store's fractional remainder (0.375).
        var weights = new Dictionary<string, decimal>
        {
            ["High"] = 5,
            ["Low"] = 3,
        };

        // Act
        var result = AllocationSplitter.Allocate(9, weights);

        // Assert
        // Expected: High gets 6, Low gets 3. Current implementation incorrectly
        // awards the leftover to the smaller fractional remainder, causing High to be under-allocated.
        Assert.Equal(6, result["High"]);
        Assert.Equal(3, result["Low"]);
        Assert.Equal(9, result.Values.Sum());
    }
}
