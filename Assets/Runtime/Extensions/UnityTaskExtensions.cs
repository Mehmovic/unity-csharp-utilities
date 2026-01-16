using System.Threading.Tasks;

static public class UnityTaskExtensions {
    static public UnityTask AsUnityTask(this Task task) {
        UnityTask unityTask = task;
        return unityTask;
    }
    
    static public UnityTask AsUnityTask(this Task task, float timeout) {
        UnityTask unityTask = task;
        unityTask.SetTimeout(timeout);
        return unityTask;
    }

    static public UnityTask<T> AsUnityTask<T>(this Task<T> task) {
        UnityTask<T> unityTask = task;
        return unityTask;
    }
    
    static public UnityTask<T> AsUnityTask<T>(this Task<T> task, float timeout) {
        UnityTask<T> unityTask = task;
        unityTask.SetTimeout(timeout);
        return unityTask;
    }
}
