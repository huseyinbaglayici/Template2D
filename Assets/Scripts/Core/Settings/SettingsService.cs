using System;
using Project.Core.Audio;
using Project.Core.Save;

namespace Project.Core.Settings
{
    [Serializable]
    public sealed class SettingsModel
    {
        public bool MusicOn = true;
        public bool SfxOn = true;
    }

    /// <summary>
    /// Owns the player preferences: applies them to the systems they control and saves every change,
    /// so any settings screen (menu or in-game) only calls these setters.
    /// </summary>
    public sealed class SettingsService
    {
        private const string Key = "settings";
        private readonly AudioService _audio;
        private readonly SettingsModel _model;

        public SettingsService(AudioService audio)
        {
            _audio = audio;
            _model = JsonPrefs.Load<SettingsModel>(Key);
            _audio.SetMusicMuted(!_model.MusicOn);
            _audio.SetSfxMuted(!_model.SfxOn);
        }

        public bool MusicOn => _model.MusicOn;
        public bool SfxOn => _model.SfxOn;

        public void SetMusicOn(bool on)
        {
            _model.MusicOn = on;
            _audio.SetMusicMuted(!on);
            JsonPrefs.Save(Key, _model);
        }

        public void SetSfxOn(bool on)
        {
            _model.SfxOn = on;
            _audio.SetSfxMuted(!on);
            JsonPrefs.Save(Key, _model);
        }
    }
}
