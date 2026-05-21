using _Game.Scripts.Data;
using _Game.Scripts.Data.Constants;
using UnityEngine;

namespace _Game.Scripts.Systems
{
    public static class SaveSystem
    {
        private const string SAVE_KEY = SaveKeyString.GAME_SAVE;

        public static void Save(SaveData data)
        {
            string json = JsonUtility.ToJson(data);

            PlayerPrefs.SetString(SAVE_KEY, json);

            PlayerPrefs.Save();
        }

        public static SaveData Load()
        {
            if (!PlayerPrefs.HasKey(SAVE_KEY))
            {
                return CreateDefaultSave();
            }

            string json = PlayerPrefs.GetString(SAVE_KEY);

            return JsonUtility.FromJson<SaveData>(json);
        }

        public static void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
        }

        private static SaveData CreateDefaultSave()
        {
            return new SaveData()
            {
                currentLevel = 1,
                gold = 0
            };
        }
    }
}