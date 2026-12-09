using Allocation.Core;
using Xunit;

namespace Allocation.Tests;

public class Kan9RemainderAllocationTests
{
    [Fact]
    public void Allocate_AssignsRemainderToLargestFraction()
    {
        // A has weight 3, B has weight 1. With 5 units total:
        // A exact share = 5 * 3 / 4 = 3.75 -> floor 3, remainder 0.75
        // B exact share = 5 * 1 / 4 = 1.25 -> floor 1, remainder 0.25
        // Remaining units = 1 and should be assigned to A (largest fractional remainder)
        var result = AllocationSplitter.Allocate(5, new Dictionary<string, decimal>
        {
            ["A"] = 3,
            ["B"] = 1,
        });

        Assert.Equal(4, result["A"]); // expected to receive the leftover unit
        Assert.Equal(1, result["B"]);
        Assert.Equal(5, result.Values.Sum());
    }
}
