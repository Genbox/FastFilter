namespace Genbox.FastFilter.Tests;

public class BitsPerKeyTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void BloomFiltersRejectNonPositiveBitsPerKey(int bitsPerKey)
    {
        Assert.Throws<ArgumentOutOfRangeException>(nameof(bitsPerKey), () => new BloomFilter<ulong>(16, Hash, bitsPerKey));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(bitsPerKey), () => new BlockedBloomFilter<ulong>(16, Hash, bitsPerKey));
    }

    [Fact]
    public void BloomFilterRejectsBitsPerKeyAboveMaxProbeCount()
    {
        // round(369 * ln 2) = 256 probes, which does not fit the byte probe count
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BloomFilter<ulong>(16, Hash, 369));
        Assert.Equal("bitsPerKey", ex.ParamName);
    }

    private static ulong Hash(ulong key) => key;
}