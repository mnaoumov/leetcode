using LeetCode.Templates;

namespace LeetCode.Framework.Tests.Templates;

public class DynamicProgrammingTests
{
    [Test]
    public void GetOrCalculate_ComputesAndCachesResult()
    {
        var callCount = 0;
        var dp = new DynamicProgrammingTemplate.DynamicProgramming<int, int>((key, _) =>
        {
            callCount++;
            return key * 2;
        });

        Assert.That(dp.GetOrCalculate(5), Is.EqualTo(10));
        Assert.That(dp.GetOrCalculate(5), Is.EqualTo(10));
        Assert.That(callCount, Is.EqualTo(1));
    }

    [Test]
    public void GetOrCalculate_RecursiveComputation()
    {
        // Fibonacci
        var dp = new DynamicProgrammingTemplate.DynamicProgramming<int, long>((key, getOrCalculate) =>
            key <= 1 ? key : getOrCalculate(key - 1) + getOrCalculate(key - 2));

        Assert.That(dp.GetOrCalculate(0), Is.EqualTo(0));
        Assert.That(dp.GetOrCalculate(1), Is.EqualTo(1));
        Assert.That(dp.GetOrCalculate(10), Is.EqualTo(55));
        Assert.That(dp.GetOrCalculate(20), Is.EqualTo(6765));
    }

    [Test]
    public void GetOrCalculate_TupleKeys()
    {
        var dp = new DynamicProgrammingTemplate.DynamicProgramming<(int, int), int>(
            (key, _) => key.Item1 + key.Item2);

        Assert.That(dp.GetOrCalculate((3, 4)), Is.EqualTo(7));
        Assert.That(dp.GetOrCalculate((1, 2)), Is.EqualTo(3));
    }

    [Test]
    public void RecursiveLongChain_RunWithLargeStack_DoesNotOverflowStack()
    {
        const int n = 1_000_000;
        var dp = new DynamicProgrammingTemplate.DynamicProgramming<int, long>((key, getOrCalculate) =>
            key == 0 ? 0 : getOrCalculate(key - 1) + 1);

        Assert.That(DynamicProgrammingTemplate.RunWithLargeStack(() => dp.GetOrCalculate(n - 1)), Is.EqualTo(n - 1));
    }

    [Test]
    public void RunWithLargeStack_RethrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            DynamicProgrammingTemplate.RunWithLargeStack<int>(() => throw new ArgumentException("boom")));
    }

    [Test]
    public void Iterative_LongChain_DoesNotOverflowStack()
    {
        const int n = 1_000_000;
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, long>(Chain);

        Assert.That(dp.GetOrCalculate(n - 1), Is.EqualTo(n - 1));
        return;

        static IEnumerable<int> Chain(int key, Func<int, long> get, Action<long> result)
        {
            if (key > 0)
            {
                yield return key - 1;
            }

            result(key == 0 ? 0 : get(key - 1) + 1);
        }
    }

    [Test]
    public void Iterative_Fibonacci()
    {
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, long>(Fibonacci);

        Assert.That(dp.GetOrCalculate(0), Is.EqualTo(0));
        Assert.That(dp.GetOrCalculate(1), Is.EqualTo(1));
        Assert.That(dp.GetOrCalculate(20), Is.EqualTo(6765));
        Assert.That(dp.GetOrCalculate(90), Is.EqualTo(2880067194370816120L));
        return;

        static IEnumerable<int> Fibonacci(int key, Func<int, long> get, Action<long> result)
        {
            if (key <= 1)
            {
                result(key);
                yield break;
            }

            yield return key - 1;
            yield return key - 2;
            result(get(key - 1) + get(key - 2));
        }
    }

    [Test]
    public void Iterative_BranchingOnComputedValue_MatchesRecursive()
    {
        // Collatz-like: the next state depends on the value just computed, and states are shared between branches.
        const int n = 300;

        var recursive = new DynamicProgrammingTemplate.DynamicProgramming<(int i, int j), long>((key, getOrCalculate) =>
        {
            var (i, j) = key;

            if (i == 0 || j == 0)
            {
                return i + j + 1;
            }

            var up = getOrCalculate((i - 1, j));
            return up % 2 == 0
                ? up / 2 + getOrCalculate((i, j - 1))
                : (up * 3 + getOrCalculate((i - 1, j - 1))) % 1_000_007;
        });

        var iterative = new DynamicProgrammingTemplate.IterativeDynamicProgramming<(int i, int j), long>(Branching);

        for (var i = 0; i < n; i += 37)
        {
            for (var j = 0; j < n; j += 41)
            {
                Assert.That(iterative.GetOrCalculate((i, j)), Is.EqualTo(recursive.GetOrCalculate((i, j))), $"({i}, {j})");
            }
        }

        return;

        static IEnumerable<(int i, int j)> Branching((int i, int j) key, Func<(int i, int j), long> get, Action<long> result)
        {
            var (i, j) = key;

            if (i == 0 || j == 0)
            {
                result(i + j + 1);
                yield break;
            }

            yield return (i - 1, j);
            var up = get((i - 1, j));

            if (up % 2 == 0)
            {
                yield return (i, j - 1);
                result(up / 2 + get((i, j - 1)));
            }
            else
            {
                yield return (i - 1, j - 1);
                result((up * 3 + get((i - 1, j - 1))) % 1_000_007);
            }
        }
    }

    [Test]
    public void Iterative_CalculatesEachStateOnce()
    {
        var callCount = 0;
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, long>(Counted);

        Assert.That(dp.GetOrCalculate(30), Is.EqualTo(832040));
        Assert.That(dp.GetOrCalculate(30), Is.EqualTo(832040));
        Assert.That(callCount, Is.EqualTo(31));
        return;

        IEnumerable<int> Counted(int key, Func<int, long> get, Action<long> result)
        {
            callCount++;

            if (key <= 1)
            {
                result(key);
                yield break;
            }

            yield return key - 1;
            yield return key - 2;
            result(get(key - 1) + get(key - 2));
        }
    }

    [Test]
    public void Iterative_ReadBeforeYield_Throws()
    {
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, int>(NoYield);

        Assert.Throws<InvalidOperationException>(() => dp.GetOrCalculate(3));
        return;

        static IEnumerable<int> NoYield(int key, Func<int, int> get, Action<int> result)
        {
            result(key == 0 ? 0 : get(key - 1) + 1);
            yield break;
        }
    }

    [Test]
    public void Iterative_MissingResult_Throws()
    {
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, int>(NoResult);

        Assert.Throws<InvalidOperationException>(() => dp.GetOrCalculate(3));
        return;

        static IEnumerable<int> NoResult(int key, Func<int, int> get, Action<int> result)
        {
            yield break;
        }
    }

    [Test]
    public void Iterative_Cycle_Throws()
    {
        var dp = new DynamicProgrammingTemplate.IterativeDynamicProgramming<int, int>(Cycle);

        Assert.Throws<InvalidOperationException>(() => dp.GetOrCalculate(0));
        return;

        static IEnumerable<int> Cycle(int key, Func<int, int> get, Action<int> result)
        {
            yield return (key + 1) % 3;
            result(get((key + 1) % 3));
        }
    }
}
