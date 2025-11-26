//#define DEV

namespace Assets.Minecraft.Scripts.Data
{

    public class GameData
    {
#if UNITY_EDITOR
        public static LoadMode? LoadMode { get; set; } = Data.LoadMode.Load;
        public static string SelectedSave { get; set; } = "123";
#else
        public static LoadMode? LoadMode { get; set; } = null;
        public static string SelectedSave { get; set; } = null;
#endif
    }

    public enum LoadMode
    {
        Create, Load
    } 
}