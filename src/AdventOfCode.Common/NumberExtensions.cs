using System.Numerics;

namespace AdventOfCode.Common;

/// <summary>Generic number helpers that work for int, long, BigInteger, double, …</summary>
public static class NumberExtensions
{
    /// <summary>Multiplies all values; 1 for an empty sequence. Watch for overflow – use long or BigInteger.</summary>
    public static T Product<T>(this IEnumerable<T> source) where T : INumber<T>
    {
        var result = T.One;
        foreach (var value in source)
            result *= value;
        return result;
    }

    /// <summary>Multiplies the selected values, e.g. <c>boxes.Product(b =&gt; (long)b.Size)</c>.</summary>
    public static TResult Product<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
        where TResult : INumber<TResult> =>
        source.Select(selector).Product();

    /// <summary>Greatest common divisor, always non-negative. <c>0.Gcd(0)</c> is 0.</summary>
    public static T Gcd<T>(this T a, T b) where T : IBinaryInteger<T>
    {
        a = T.Abs(a);
        b = T.Abs(b);
        while (b != T.Zero)
            (a, b) = (b, a % b);
        return a;
    }

    /// <summary>Least common multiple (= lowest common denominator), always non-negative. 0 if either is 0.</summary>
    public static T Lcm<T>(this T a, T b) where T : IBinaryInteger<T> =>
        a == T.Zero || b == T.Zero ? T.Zero : T.Abs(a / a.Gcd(b) * b);

    /// <summary>GCD of all values; 0 for an empty sequence.</summary>
    public static T Gcd<T>(this IEnumerable<T> source) where T : IBinaryInteger<T> =>
        source.Aggregate(T.Zero, (acc, x) => acc.Gcd(x));

    /// <summary>
    /// LCM of all values; 1 for an empty sequence. Classic use: when several cycles line up again,
    /// e.g. <c>cycleLengths.Lcm()</c>. Use long – the result grows fast.
    /// </summary>
    public static T Lcm<T>(this IEnumerable<T> source) where T : IBinaryInteger<T> =>
        source.Aggregate(T.One, (acc, x) => acc.Lcm(x));

    /// <summary>Modulo that is never negative for a positive <paramref name="m"/>: <c>(-1).Mod(100)</c> is 99.</summary>
    public static T Mod<T>(this T a, T m) where T : IBinaryInteger<T> => ((a % m) + m) % m;
}
