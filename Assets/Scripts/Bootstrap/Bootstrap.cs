using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;


namespace Bootstrap {
    public class Bootstrap : MonoBehaviour {
        private string _nextScene;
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
            yield return null;
            Debug.Log("Bootstrap Initializing...");
            var task = _serviceLocator.Initialize();
            while (!task.IsCompleted) yield return null;
            if (task.IsFaulted || task.IsCanceled) {
                if (task.Exception != null) Debug.LogException(task.Exception);
                else Debug.LogException(new OperationCanceledException("The bootstrap service locator was canceled."));
            }
            Debug.Log("Bootstrap Initialized");
            yield return SceneManager.LoadSceneAsync(_nextScene);
        }

        private Bootstrap SetNextScene(string sceneName) {
            _nextScene = sceneName;
            return this;
        }

        private Bootstrap SetSystemInitializer(ServiceLocator serviceLocator) {
            _serviceLocator = serviceLocator;
            return this;
        }

        private const string BootstrapScene = "BootstrapScene";
        static private Bootstrap _instance;

        static private Bootstrap Build() {
            if (_instance != null) return _instance;

            var bootstrapGameObject = new GameObject("Bootstrap");
            var system = bootstrapGameObject.AddComponent<ServiceLocator>();
            return bootstrapGameObject.AddComponent<Bootstrap>().SetSystemInitializer(system);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static private void BootstrapSystems() {
            var scene = SceneManager.GetActiveScene();
            bool isBootstrapScene = IsCurrentSceneBootstrap(scene.name);

            if (!isBootstrapScene) SceneManager.LoadScene(BootstrapScene);

            var bootstrap = Build();
            if (!isBootstrapScene) bootstrap.SetNextScene(scene.name);

            return;

            static bool IsCurrentSceneBootstrap(string sceneName) {
                return string.Equals(sceneName, BootstrapScene, StringComparison.InvariantCultureIgnoreCase);
            }
        }
    }
}
