// ReSharper disable ClassNeverInstantiated.Local
// ReSharper disable MemberCanBePrivate.Local
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Local
// ReSharper disable UnusedType.Local
// ReSharper disable UnusedVariable
// ReSharper disable UnusedParameter.Local
// ReSharper disable UnusedMember.Global
#pragma warning disable IDE0051

using System.Runtime.ExceptionServices;

namespace LeetCode.Templates;

public static class DynamicProgrammingTemplate
{
    private static int Sample()
    {
        var dp = new DynamicProgramming<(int a, int b), int>((key, getOrCalculate) =>
        {
            var (a, b) = key;
            return 0;
        });

        return dp.GetOrCalculate((0, 0));
    }

    private static int IterativeSample()
    {
        var dp = new IterativeDynamicProgramming<(int a, int b), int>(Calculate);
        return dp.GetOrCalculate((0, 0));

        // An iterator cannot be a lambda, so the calculation is a local function.
        IEnumerable<(int a, int b)> Calculate((int a, int b) key, Func<(int a, int b), int> get, Action<int> result)
        {
            var (a, b) = key;
            // yield return (a - 1, b); // each state read below is yielded first
            result(0);
            yield break;
        }
    }

    private static int LargeStackSample() => RunWithLargeStack(Sample);

    // Top-down: GetOrCalculate recurses, so a chain of more than ~10^4 dependent states can overflow the stack.
    // Use IterativeDynamicProgramming, or wrap the call in RunWithLargeStack.
    public sealed class DynamicProgramming<TKey, TValue> where TKey : notnull
    {
        private readonly Func<TKey, Func<TKey, TValue>, TValue> _func;
        private readonly Dictionary<TKey, TValue> _cache = new();

        public DynamicProgramming(Func<TKey, Func<TKey, TValue>, TValue> func) => _func = func;

        public TValue GetOrCalculate(TKey key) => !_cache.TryGetValue(key, out var value)
            ? _cache[key] = _func(key, GetOrCalculate)
            : value;
    }

    // Top-down on an explicit stack, so no depth limit. The calculation is an iterator:
    // it yields every state it reads before reading it with get, then passes its value to result.
    public sealed class IterativeDynamicProgramming<TKey, TValue> where TKey : notnull
    {
        private readonly Func<TKey, Func<TKey, TValue>, Action<TValue>, IEnumerable<TKey>> _func;
        private readonly Dictionary<TKey, TValue> _cache = new();

        public IterativeDynamicProgramming(Func<TKey, Func<TKey, TValue>, Action<TValue>, IEnumerable<TKey>> func) =>
            _func = func;

        public TValue GetOrCalculate(TKey key)
        {
            if (_cache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var stack = new Stack<(TKey key, IEnumerator<TKey> dependencies)>();
            var inProgress = new HashSet<TKey>();
            Push(key);

            while (stack.Count > 0)
            {
                var (top, dependencies) = stack.Peek();

                if (dependencies.MoveNext())
                {
                    var dependency = dependencies.Current;

                    if (_cache.ContainsKey(dependency))
                    {
                        continue;
                    }

                    if (inProgress.Contains(dependency))
                    {
                        throw new InvalidOperationException($"State {dependency} depends on itself");
                    }

                    Push(dependency);
                    continue;
                }

                dependencies.Dispose();
                stack.Pop();
                inProgress.Remove(top);

                if (!_cache.ContainsKey(top))
                {
                    throw new InvalidOperationException($"State {top} finished without calling result");
                }
            }

            return _cache[key];

            void Push(TKey state)
            {
                inProgress.Add(state);
                stack.Push((state, _func(state, Get, value => _cache[state] = value).GetEnumerator()));
            }
        }

        private TValue Get(TKey key) => _cache.TryGetValue(key, out var value)
            ? value
            : throw new InvalidOperationException($"State {key} is read before it is yielded");
    }

    // Zero-change cure for the recursive version: run it on a thread with a large stack.
    public static T RunWithLargeStack<T>(Func<T> func, int stackSizeInBytes = 1 << 30)
    {
        T result = default!;
        ExceptionDispatchInfo? error = null;

        var thread = new Thread(() =>
        {
            try
            {
                result = func();
            }
            // Any exception is captured here and rethrown on the calling thread.
#pragma warning disable CA1031
            catch (Exception exception)
            {
                error = ExceptionDispatchInfo.Capture(exception);
            }
#pragma warning restore CA1031
        }, stackSizeInBytes);

        thread.Start();
        thread.Join();
        error?.Throw();
        return result;
    }
}
