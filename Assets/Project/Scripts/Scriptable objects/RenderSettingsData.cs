using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "RenderSettings", menuName = "RenderSettings", order = 1)]
    public class RenderSettingsData : ScriptableObject
    {
        public Display Display;
        public Color FogColor = Color.black;
        public float FogDistance = 10f;
    }
}
