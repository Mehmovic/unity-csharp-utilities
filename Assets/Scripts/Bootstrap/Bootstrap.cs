using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;


namespace Bootstrap {
    public sealed class Bootstrap : MonoBehaviour {
        private const string BootstrapScene = "BootstrapScene";
        static private Bootstrap _instance;

        private int? _nextSceneIndex;
        private ServiceLocator _serviceLocator;

        private void Awake() {
            if (_instance != null) {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private IEnumerator Start() {
            Debug.Log("[Bootstrap] Initializing...");

            var task = _serviceLocator.InitializeAsync().AsUnityTask();
            yield return task;

            Debug.Log($"[Bootstrap] Initialized successfully: {task.IsSuccess}");

            if (task.HasError()) Debug.LogException(task.Exception);

            if (!_nextSceneIndex.HasValue) yield break;
            yield return SceneManager.LoadSceneAsync(_nextSceneIndex.Value);
        }

        private Bootstrap SetNextScene(int buildIndex) {
            _nextSceneIndex = buildIndex;
            return this;
        }

        private Bootstrap SetSystemInitializer(ServiceLocator serviceLocator) {
            _serviceLocator = serviceLocator;
            return this;
        }

        private Bootstrap Build() {
            gameObject.SetActive(true);
            return this;
        }

        static private Bootstrap Create() {
            if (_instance != null) return _instance;

            var bootstrapGameObject = new GameObject("Bootstrap");
            bootstrapGameObject.SetActive(false);
            var system = bootstrapGameObject.AddComponent<ServiceLocator>();
            return bootstrapGameObject.AddComponent<Bootstrap>().SetSystemInitializer(system);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static private void BootstrapSystems() {
            var scene = SceneManager.GetActiveScene();
            bool isBootstrapScene = IsCurrentSceneBootstrap(scene.name);

            if (!isBootstrapScene) SceneManager.LoadScene(BootstrapScene);

            int nextSceneIndex = isBootstrapScene ? 1 : scene.buildIndex;
            Create().SetNextScene(nextSceneIndex).Build();

            return;

            static bool IsCurrentSceneBootstrap(string sceneName) {
                return string.Equals(sceneName, BootstrapScene, StringComparison.InvariantCultureIgnoreCase);
            }
        }
    }
}
