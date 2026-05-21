using System;

namespace _Game.Scripts.Data
{
    [Serializable]
    public class SaveData
    {
        public int currentLevel;
        public int gold;

        public bool musicEnabled = true;
        public bool sfxEnabled = true;
    }
}