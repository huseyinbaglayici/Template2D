using Project.Core.Services;
using Project.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.Controllers
{
    /// <summary>Menu screen: Play, and the persisted music/sound toggles.</summary>
    public sealed class MenuSceneController : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private Toggle _sfxToggle;

        private void Start()
        {
            var settings = Services.Get<SettingsService>();
            _musicToggle.SetIsOnWithoutNotify(settings.MusicOn);
            _sfxToggle.SetIsOnWithoutNotify(settings.SfxOn);
            _musicToggle.onValueChanged.AddListener(settings.SetMusicOn);
            _sfxToggle.onValueChanged.AddListener(settings.SetSfxOn);
            _playButton.onClick.AddListener(() => _ = Services.Get<SceneLoadingController>().GoToGameplayAsync());
        }
    }
}
