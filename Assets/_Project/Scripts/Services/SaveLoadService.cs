using Newtonsoft.Json;
using UnityEngine;

namespace _Project.Scripts.Services
{
    public class SaveLoadService
    {
        private readonly string _key;

        public SaveLoadService(string key = "save") 
            => _key = key;

        public SaveData Load()
        {
            string json = PlayerPrefs.GetString(_key, "");
            if (string.IsNullOrEmpty(json))
                return null;
            SaveData saveData = JsonConvert.DeserializeObject<SaveData>(json);
            return saveData;
        }

        public void Save(SaveData saveData)
        {
            PlayerPrefs.SetString(_key, JsonConvert.SerializeObject(saveData, Formatting.Indented));
            PlayerPrefs.Save();
        }
    }
}