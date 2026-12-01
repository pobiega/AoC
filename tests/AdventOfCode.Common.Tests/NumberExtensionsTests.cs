using System.Numerics;

namespace AdventOfCode.Common.Tests;

public class NumberExtensionsTests
{
    [Fact]
    public void Product_multiplies_like_Sum_adds()
    {
        Assert.Equal(24, new[] { 1, 2, 3, 4 }.Product());
        Assert.Equal(7.5, new[] { 2.5, 3.0 }.Product());
    }

    [Fact]
    public void Product_of_nothing_is_one()
    {
        Assert.Equal(1, Array.Empty<int>().Product());
    }

    [Fact]
    public void Product_with_a_selector_can_widen_to_avoid_overflow()
    {
        int[] sizes = [100_000, 100_000, 100_000];

        Assert.Equal(1_000_000_000_000_000L, sizes.Product(s => (long)s));
    }

    [Fact]
    public void Product_of_the_three_largest()
    {
        int[] circuits = [5, 4, 2, 2, 1, 10];

        Assert.Equal(200, circuits.OrderDescending().Take(3).Product());
    }

    [Fact]
    public void Gcd_of_two_numbers()
    {
        Assert.Equal(6, 12.Gcd(18));
        Assert.Equal(6, (-12).Gcd(18));
        Assert.Equal(5, 0.Gcd(5));
    }

    [Fact]
    public void Lcm_of_two_numbers()
    {
        Assert.Equal(36, 12.Lcm(18));
        Assert.Equal(0, 0.Lcm(5));
    }

    [Fact]
    public void Gcd_and_Lcm_of_a_sequence()
    {
        long[] values = [12, 18, 30];

        Assert.Equal(6L, values.Gcd());
        Assert.Equal(180L, values.Lcm());
    }

    [Fact]
    public void Lcm_finds_when_cycles_line_up_again()
    {
        // Ghosts looping every N steps all finish together after LCM(N...) steps.
        long[] cycleLengths = [20093, 12169, 22357, 14999, 13301, 17263];

        Assert.Equal(10_371_555_451_871L, cycleLengths.Lcm());
    }

    [Fact]
    public void Works_with_BigInteger()
    {
        BigInteger big = BigInteger.Pow(2, 100);

        Assert.Equal(big, big.Lcm(BigInteger.Pow(2, 50)));
    }

    [Fact]
    public void Mod_is_never_negative()
    {
        // A dial 0..99 turned left past zero.
        Assert.Equal(99, (-1).Mod(100));
        Assert.Equal(32, (-68).Mod(100));
        Assert.Equal(5, 105.Mod(100));
    }
}
