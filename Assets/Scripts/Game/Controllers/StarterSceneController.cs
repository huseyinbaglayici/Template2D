using Project.Common.UI;
using Project.Common.UI.PopUps;
using Project.Core.Audio;
using Project.Core.Pooling;
using Project.Core.SceneLoading;
using Project.Core.Services;
using Project.Core.Settings;
using Project.Game.Helpers;
using UnityEngine;

namespace Project.Game.Controllers
{
    /// <summary>
    /// Composition root in the Starter scene (build index 0). Creates every service in dependency
    /// order, registers it, then opens the first content scene. The Starter scene is never unloaded,
    /// so everything here (camera, EventSystem, popup canvas, audio) lives for the whole session.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class StarterSceneController : MonoBehaviour
    {
        public const string EditorStartSceneKey = "Project.EditorStartScene";

        [Header("Scene objects")]
        [SerializeField] private AudioService _audio;
        [SerializeField] private LoadingOverlay _loadingOverlay;
        [SerializeField] private Transform _popupRoot;
        [SerializeField] private Transform _poolRoot;

        [Header("Data")]
        [SerializeField] private AudioLibrary _audioLibrary;
        [SerializeField] private int _targetFrameRate = 60;

        private void Awake()
        {
            UnityEngine.Application.targetFrameRate = _targetFrameRate;
            _audio.Initialize(_audioLibrary);

            Services.Register(_audio);
            Services.Register(new SettingsService(_audio));
            Services.Register(new PoolService(_poolRoot));
            Services.Register(new PopupService(_popupRoot));
            Services.Register(new SceneLoader());
            Services.Register(new SceneLoadingController(
                Services.Get<SceneLoader>(), _loadingOverlay, Services.Get<PopupService>(),
                Services.Get<PoolService>(), _audio));
        }

        private async void Start()
        {
            var startScene = SceneNames.Menu;
#if UNITY_EDITOR
            // Set by the "Always Start From Starter" editor tool: reopen the scene you pressed Play in.
            var requested = UnityEditor.SessionState.GetString(EditorStartSceneKey, string.Empty);
            UnityEditor.SessionState.EraseString(EditorStartSceneKey);
            if (SceneNames.IsContent(requested)) startScene = requested;
#endif
            var flow = Services.Get<SceneLoadingController>();
            if (startScene == SceneNames.Gameplay) await flow.GoToGameplayAsync();
            else await flow.GoToMenuAsync();
        }

        private void OnDestroy() => Services.Clear();
    }
}
