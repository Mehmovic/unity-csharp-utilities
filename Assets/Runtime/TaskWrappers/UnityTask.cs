using System;
using System.Collections;
using System.Threading.Tasks;

using UnityEngine;

public class UnityTask : IEnumerator {
    private readonly Task _task;
    private readonly IEnumerator _inner;

    private float? _timeOut;
    private bool _isThrowable;

    protected UnityTask(Task task) {
        _task = task;
        _inner = WaitTask();
    }

    public bool IsSuccess { get; private set; }
    public bool IsFaulted { get; private set; }
    public bool IsCanceled { get; private set; }
    public bool IsTimedOut { get; private set; }
    public bool IsCompleted { get; private set; }
    public bool IsCanceledOrTimedOut => IsCanceled || IsTimedOut;
    public bool HasError => IsFaulted || IsCanceled || IsTimedOut;

    public Exception Exception { get; private set; }

    public UnityTask Throwable() {
        _isThrowable = true;
        return this;
    }
    
    public UnityTask SetTimeout(float timeout) {
        _timeOut = timeout > 0f ? timeout : null;
        return this;
    }

    private IEnumerator WaitTask() {
        yield return _timeOut.HasValue ? WaitWithTimeout() : WaitWithoutTimeout();

        IsCompleted = true;

        if (!_task.IsCompleted) {
            IsTimedOut = true;
            Exception = new TimeoutException("Timed out, note the task continues its execution");
            Throw();
            yield break;
        }

        if (_task.IsFaulted) {
            IsFaulted = true;
            Exception = _task.Exception?.GetBaseException() ?? new Exception("Task faulted, reason: unknown.");
            Throw();
            yield break;
        }

        if (_task.IsCanceled) {
            IsCanceled = true;
            Exception = _task.Exception?.GetBaseException() ?? new OperationCanceledException();
            Throw();
            yield break;
        }

        IsSuccess = true;
    }
    
    private WaitUntil WaitWithoutTimeout() => new WaitUntil(() => _task.IsCompleted);
    private WaitUntil WaitWithTimeout() {
        float timer = 0f;
        return new WaitUntil(() => {
            timer += Time.deltaTime;
            return timer >= _timeOut!.Value || _task.IsCompleted;
        });
    }

    private void Throw() {
        if (_isThrowable && Exception != null) throw Exception;
    }

    static public implicit operator UnityTask(Task task) {
        return new UnityTask(task);
    }

    bool IEnumerator.MoveNext() => _inner.MoveNext();
    void IEnumerator.Reset() => throw new NotSupportedException();
    object IEnumerator.Current => _inner.Current;
}

public sealed class UnityTask<T> : UnityTask {
    private readonly Task<T> _task;

    private UnityTask(Task<T> task) : base(task) {
        _task = task;
    }

    public T GetResult() {
        if (IsSuccess) return _task.Result;
        throw new Exception($"Task did not complete successfully.");
    }

    static public implicit operator UnityTask<T>(Task<T> task) {
        return new UnityTask<T>(task);
    }
}
