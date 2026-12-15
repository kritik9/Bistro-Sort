using System;
using System.Collections.Generic;
using UnityEngine;

namespace BistroSort.Core
{
    [Serializable]
    public class BistroSaveData
    {
        public int CurrentLevel = 1;
        public int MaxUnlocked = BistroCatalog.TotalLevels;
        public List<int> CompletedLevels = new List<int>();
    }

    public static class BistroSaveSystem
    {
        private const string StorageKey = "bistro_sort_portrait_v3";

        public static BistroSaveData Load()
        {
            var data = new BistroSaveData();
            try
            {
                if (PlayerPrefs.HasKey(StorageKey))
                {
                    string raw = PlayerPrefs.GetString(StorageKey, string.Empty);
                    if (!string.IsNullOrEmpty(raw))
                    {
                        var parsed = JsonUtility.FromJson<BistroSaveData>(raw);
                        if (parsed != null)
                        {
                            data.CurrentLevel = Mathf.Clamp(parsed.CurrentLevel, 1, BistroCatalog.TotalLevels);
                            data.MaxUnlocked = BistroCatalog.TotalLevels;
                            if (parsed.CompletedLevels != null)
                            {
                                data.CompletedLevels = parsed.CompletedLevels;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"BistroSaveSystem load warning: {e.Message}");
            }
            return data;
        }

        public static void Save(BistroSaveData data)
        {
            try
            {
                data.MaxUnlocked = BistroCatalog.TotalLevels;
                string json = JsonUtility.ToJson(data);
                PlayerPrefs.SetString(StorageKey, json);
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"BistroSaveSystem save warning: {e.Message}");
            }
        }
    }
}
