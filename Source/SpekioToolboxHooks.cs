namespace Celeste.Mod.SpekioToolbox;

internal class SpekioToolboxHooks
{
    private const string LogId = $"{nameof(SpekioToolbox)}/{nameof(SpekioToolboxHooks)}";

    internal static void Load()
    {
        //Logger.Debug(LogId, "Load() Start");
        On.Celeste.DashBlock.Break_Vector2_Vector2_bool_bool += LinkedDashBlock.Break;
        //Logger.Debug(LogId, "Load() Finish");
    }

    internal static void Unload()
    {
        //Logger.Debug(LogId, "Unload() Start");
        On.Celeste.DashBlock.Break_Vector2_Vector2_bool_bool -= LinkedDashBlock.Break;
        //Logger.Debug(LogId, "Unload() Finish");
    }
}
