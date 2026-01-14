using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;


namespace Bootstrap {
    public sealed class BootstrapSystem : MonoBehaviour {
        static private BootstrapSystem _instance;

        private int? _nextSceneIndex;
        private ServiceLocator _serviceLocator;
        private bool _lockExecution;

        static public event Action OnStart;
        static public event Action OnSuccess;
        static public event Action<Exception> OnFailure;
        static public event Action OnComplete;

        private void Awake() {
            if (_instance != null) {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private IEnumerator Start() {
            yield return null; 
            OnStart?.Invoke();

            var task = _serviceLocator.InitializeAsync().AsUnityTask();
            yield return task;

            if (task.HasError()) { OnFailure?.Invoke(task.Exception); } else {
                OnSuccess?.Invoke();
            }

            OnComplete?.Invoke();
            yield return null;
            
            yield return new WaitWhile(() => _lockExecution);

            if (!_nextSceneIndex.HasValue) yield break;
            yield return SceneManager.LoadSceneAsync(_nextSceneIndex.Value);
        }

        private BootstrapSystem SetNextScene(int buildIndex) {
            _nextSceneIndex = buildIndex;
            return this;
        }

        private BootstrapSystem SetSystemInitializer(ServiceLocator serviceLocator) {
            _serviceLocator = serviceLocator;
            return this;
        }

        private BootstrapSystem Build() {
            gameObject.SetActive(true);
            return this;
        }

        static private BootstrapSystem Create() {
            if (_instance != null) return _instance;

            var bootstrapGameObject = new GameObject("Bootstrap");
            bootstrapGameObject.SetActive(false);
            var system = bootstrapGameObject.AddComponent<ServiceLocator>();
            return bootstrapGameObject.AddComponent<BootstrapSystem>().SetSystemInitializer(system);
        }
        
        static public void SuspendSceneLoadingExecution() {
            _instance._lockExecution = true;
        }

        static public void ContinueSceneLoadingExecution() {
            _instance._lockExecution = false;
        }
        
        static public ServiceLocator GetServiceLocator() => _instance._serviceLocator;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static private void BootstrapSystems() {
            const string bootstrap = "Bootstrap";
            
            var scene = SceneManager.GetActiveScene();
            bool isBootstrapScene = IsCurrentSceneBootstrap(scene.name);

            if (!isBootstrapScene) {
                try { SceneManager.LoadScene(bootstrap); } catch { SceneManager.LoadScene($"{bootstrap}Scene"); }
            }

            int nextSceneIndex = isBootstrapScene ? 1 : scene.buildIndex;
            Create().SetNextScene(nextSceneIndex).Build();

            return;

            static bool IsCurrentSceneBootstrap(string sceneName) {
                return string.Equals(sceneName, bootstrap, StringComparison.InvariantCultureIgnoreCase) ||
                       string.Equals(sceneName, $"{bootstrap}Scene", StringComparison.InvariantCultureIgnoreCase);
            }
        }
    }
}
