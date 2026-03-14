using UnityEngine;

namespace Game
{
    public class RenderSettingsHandler : MonoBehaviour
    {
        [SerializeField] private RenderSettingsData _data;

        private void Awake()
        {
            RenderSettings.fogColor = _data.FogColor;
            Screen.SetResolution(_data.Display.Width, _data.Display.Height, _data.Display.FullScreenMode, _data.Display.RefreshRate);

            if (_data.FogDistance > 0)
            {
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogStartDistance = 0;
                RenderSettings.fogEndDistance = _data.FogDistance;
            }
            else
            {
                RenderSettings.fog = false;
            }
        }
    }
}
