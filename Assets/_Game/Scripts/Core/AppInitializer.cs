using _Game.Scripts.Data.Constants;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Game.Scripts.Core
{
    public class AppInitializer : GameBehaviour
    {
        [SerializeField] private string loadingSceneName = SceneNameString.LOADING;

        protected override void Start()
        {
            base.Start();

            Initialize();
        }

        private void Initialize()
        {
            Debug.Log("App Initialize");

            SceneManager.LoadScene(loadingSceneName);
        }
    }
}