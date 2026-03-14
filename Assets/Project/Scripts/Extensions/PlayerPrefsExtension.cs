using UnityEngine;

namespace  Game
{
    public static class PlayerPrefsExtension
    {
        public static void SaveGameData(this PlayerPrefs playerPrefs)
        {
            PlayerPrefs.SetInt(nameof(GameData.DistanceHighscore), GameData.DistanceHighscore);
        }
    }
}
