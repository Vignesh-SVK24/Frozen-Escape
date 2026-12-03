using System;
using System.IO;
using UnityEngine;

namespace FrozenEscape.Core
{
    [Serializable]
    public class PlayerSaveData
    {
        public int HighestUnlockedLevel = 1;
        public int TotalGiftsCollected = 0;
        public int TotalCandiesCollected = 0;
        public int TotalSweetsCollected = 0;
        public int TotalStarsCollected = 0;
        public bool CampaignCompleted = false;
        public bool UseAIPartnerForPlayer2 = true;
        public bool ForceMobileControls = false;
        public float MasterVolume = 0.85f;
        public int QualityLevel = 2; // 0 = Low (Mobile), 1 = Medium, 2 = High (PC)
    }

    /// <summary>
    /// Handles JSON persistence for campaign progress, festive rewards, and user preferences.
    /// </summary>
    public static class SaveSystem
    {
        private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "frozen_escape_save.json");

        public static PlayerSaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);
                    if (data != null)
                    {
                        data.HighestUnlockedLevel = Mathf.Clamp(data.HighestUnlockedLevel, 1, GameConstants.TotalCampaignLevels);
                        return data;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load save data: {ex.Message}");
            }

            return new PlayerSaveData();
        }

        public static void Save(PlayerSaveData data)
        {
            if (data == null) return;

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to save data: {ex.Message}");
            }
        }

        public static void ResetSave()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to delete save file: {ex.Message}");
            }
        }
    }
}
