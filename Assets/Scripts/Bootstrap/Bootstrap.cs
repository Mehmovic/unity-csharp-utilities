using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;


namespace Bootstrap {
    public class Bootstrap : MonoBehaviour {
        private string _nextScene;
        private SystemInitializer _systemInitializer;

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
            yield return _systemInitializer.Initialize();
            Debug.Log("Bootstrap Initialized");
            yield return SceneManager.LoadSceneAsync(_nextScene);
        }

        private Bootstrap SetNextScene(string sceneName) {
            _nextScene = sceneName;
            return this;
        }

        private Bootstrap SetSystemInitializer(SystemInitializer systemInitializer) {
            _systemInitializer = systemInitializer;
            return this;
        }

        private const string BootstrapScene = "BootstrapScene";
        static private Bootstrap _instance;

        static private Bootstrap Build() {
            if (_instance != null) return _instance;

            var bootstrapGameObject = new GameObject("Bootstrap");
            var system = bootstrapGameObject.AddComponent<SystemInitializer>();
            var bootstrap = bootstrapGameObject.AddComponent<Bootstrap>();
            bootstrap.SetSystemInitializer(system);
            return bootstrap;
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
