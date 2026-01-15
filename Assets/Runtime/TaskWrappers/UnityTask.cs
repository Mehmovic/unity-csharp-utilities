using System;
using System.Collections;
using System.Threading.Tasks;

using UnityEngine;

public class UnityTask : IEnumerator {
    private readonly Task _task;
    private readonly IEnumerator _inner;

    protected UnityTask(Task task) {
        _task = task;
        _inner = WaitTask();
    }

    public bool IsSuccess { get; private set; }
    public bool IsFaulted { get; private set; }
    public bool IsCanceled { get; private set; }
    public bool IsCompleted { get; private set; }

    public Exception Exception { get; private set; }

    public bool HasError() => Exception != null && (IsFaulted || IsCanceled);

    private IEnumerator WaitTask() {
        yield return null;
        yield return new WaitUntil(() => _task.IsCompleted);
        IsCompleted = true;

        if (_task.IsFaulted) {
            IsFaulted = true;
            Exception = _task.Exception?.GetBaseException() ?? new Exception("Task faulted, reason unknown.");
            yield break;
        }

        if (_task.IsCanceled) {
            IsCanceled = true;
            Exception = _task.Exception?.GetBaseException() ?? new OperationCanceledException();
            yield break;
        }

        IsSuccess = true;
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
