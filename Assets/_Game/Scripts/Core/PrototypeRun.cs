using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    public sealed class PrototypeRun : MonoBehaviour
    {
        public RunState State { get; } = new();
        public RunProgress Progress { get; } = new();

        public bool TryRestart()
        {
            if (!State.BeginRestart())
                return false;
            SceneManager.LoadSceneAsync(gameObject.scene.path);
            return true;
        }
    }
}
