using System;
using UnityEngine;

namespace Project.Core.Save
{
    /// <summary>Stores small [Serializable] models as JSON in PlayerPrefs. A missing or corrupt entry loads as a new model.</summary>
    public static class JsonPrefs
    {
        public static T Load<T>(string key) where T : new()
        {
            var json = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(json)) return new T();
            try
            {
                return JsonUtility.FromJson<T>(json) ?? new T();
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning($"[Save] Corrupt '{key}', using defaults: {e.Message}");
                return new T();
            }
        }

        public static void Save<T>(string key, T model)
        {
            PlayerPrefs.SetString(key, JsonUtility.ToJson(model));
            PlayerPrefs.Save();
        }
    }
}
