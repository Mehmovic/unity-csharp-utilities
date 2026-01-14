using System.Threading.Tasks;

static public class UnityTaskExtensions {
    static public UnityTask AsUnityTask(this Task task) {
        UnityTask unityTask = task;
        return unityTask;
    }

    static public UnityTask<T> AsUnityTask<T>(this Task<T> task) {
        UnityTask<T> unityTask = task;
        return unityTask;
    }
}
