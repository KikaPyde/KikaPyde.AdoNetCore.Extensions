using System;
using System.Threading;
using System.Threading.Tasks;

namespace KikaPyde.AdoNetCore.Extensions
{
    public interface IUsingObject<T>
    {
        T Invoke();
    }
    public interface IAsyncUsingObject<T>
    {
        ValueTask<T> InvokeAsync(
            CancellationToken cancellationToken = default);
    }
}