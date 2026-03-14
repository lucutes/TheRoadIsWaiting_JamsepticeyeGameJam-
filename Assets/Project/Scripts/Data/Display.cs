using UnityEngine;

namespace Game
{
    [System.Serializable]
    public struct Display
    {
        public FullScreenMode FullScreenMode;
        public int Width;
        public int Height;
        public int RefreshRate;

        public Display(int width, int height, int refreshRate, FullScreenMode fullScreenMode)
        {
            Width = width;
            Height = height;
            RefreshRate = refreshRate;
            FullScreenMode = fullScreenMode;
        }

        public override string ToString()
        {
            return $"{Width}x{Height}@{RefreshRate}";
        }
    }
}
