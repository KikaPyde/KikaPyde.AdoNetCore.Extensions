using System;
using System.Threading;
using System.Threading.Tasks;

namespace KikaPyde.AdoNetCore.Extensions
{
    public abstract class UsingObject<T>
        : IUsingObject<T>
    {
        public T Invoke()
        {
            try
            {
                return Try();
            }
            catch (Exception tryException)
            {
                if (CanCatch())
                {
                    try
                    {
                        return Catch(tryException);
                    }
                    catch (Exception catchException)
                    {
                        if (CanCreateException(tryException, catchException))
                            throw CreateException(tryException, catchException);
                        throw;
                    }
                }
                throw;
            }
            finally
            {
                Finally();
            }
        }
        protected abstract T Try();
        protected abstract bool CanCatch();
        protected abstract T Catch(
            Exception exception);
        protected virtual bool CanCreateException(
            Exception tryException,
            Exception catchException)
            => !Equals(tryException, catchException);
        protected virtual Exception CreateException(
            Exception tryException,
            Exception catchException)
            => new AggregateException(tryException, catchException);
        protected virtual void Finally() { }
    }
    public abstract class AsyncUsingObject<T>
        : IAsyncUsingObject<T>
    {
        public async ValueTask<T> InvokeAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                return await TryAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception tryException)
            {
                if (CanCatchAsync())
                {
                    try
                    {
                        return await CatchAsync(tryException, cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception catchException)
                    {
                        if (CanCreateException(tryException, catchException))
                            throw CreateException(tryException, catchException);
                        throw;
                    }
                }
                throw;
            }
            finally
            {
                await FinallyAsync().ConfigureAwait(false);
            }
        }
        protected abstract ValueTask<T> TryAsync(
            CancellationToken cancellationToken = default);
        protected abstract bool CanCatchAsync();
        protected abstract ValueTask<T> CatchAsync(
            Exception exception,
            CancellationToken cancellationToken = default);
        protected abstract bool CanCreateException(
            Exception tryException,
            Exception catchException);
        protected abstract Exception CreateException(
            Exception tryException,
            Exception catchException);
        protected virtual ValueTask FinallyAsync() => ValueTask.CompletedTask;
    }
}