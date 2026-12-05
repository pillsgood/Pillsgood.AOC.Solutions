namespace AOC.CSharp.Core;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public void ForEach(Action<T> action)
        {
            foreach (var item in source) action(item);
        }

        public IEnumerable<TResult> Choose<TResult>(Func<T, Option<TResult>> selector)
        {
            foreach (var item in source)
            {
                if (selector(item) is Some<TResult>(var result))
                {
                    yield return result;
                }
            }
        }

        public IEnumerable<TResult> Choose<TResult>(Func<T, int, Option<TResult>> selector)
        {
            var index = 0;
            foreach (var item in source)
            {
                if (selector(item, index++) is Some<TResult>(var result))
                {
                    yield return result;
                }
            }
        }
    }
}