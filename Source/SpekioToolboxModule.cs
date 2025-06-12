using Monocle;

namespace Celeste.Mod.SpekioToolbox;

public class SpekioToolboxModule : EverestModule
{
    private const string LogId = $"{nameof(SpekioToolbox)}/{nameof(SpekioToolboxModule)}";

    public static SpekioToolboxModule Instance { get; private set; }
    public static SpriteBank SpriteBank { get; private set; }

    public SpekioToolboxModule()
    {
        Instance = this;
    #if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel(nameof(SpekioToolbox), LogLevel.Verbose);
    #else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel(nameof(SpekioToolbox), LogLevel.Info);
    #endif
    }

    public override void Load()
    {
        //Logger.Debug(LogId, "Module Load()");
        SpekioToolboxHooks.Load();
    }

    public override void Unload()
    {
        //Logger.Debug(LogId, "Module Unload()");
        SpekioToolboxHooks.Unload();
    }

    public override void LoadContent(bool firstLoad)
    {
        base.LoadContent(firstLoad);
        SpriteBank = new SpriteBank(GFX.Game, "Graphics/SpekioToolbox/SpekioToolboxSprites.xml");
    }
}
