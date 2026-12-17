using System.Runtime.CompilerServices;

namespace Genbox.FastFilter.Tests;

public class MemoryUsageTests
{
    // The constructors accept up to Array.MaxLength words (16 GiB), so the estimate must exceed the uint range without wrapping.
    [Fact]
    public void BloomFilterReportsMemoryBeyondFourGibibytes()
    {
        ulong expected = ((ulong)Array.MaxLength * sizeof(ulong)) + (ulong)Unsafe.SizeOf<BloomFilter<ulong>>();

        Assert.True(expected > uint.MaxValue);
        Assert.Equal(expected, BloomFilter<ulong>.GetMemoryUsage((uint)Array.MaxLength));
    }

    [Fact]
    public void BlockedBloomFilterReportsMemoryBeyondFourGibibytes()
    {
        ulong expected = ((ulong)Array.MaxLength * sizeof(ulong)) + (ulong)Unsafe.SizeOf<BlockedBloomFilter<ulong>>();

        Assert.True(expected > uint.MaxValue);
        Assert.Equal(expected, BlockedBloomFilter<ulong>.GetMemoryUsage((uint)Array.MaxLength));
    }
}