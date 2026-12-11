using BepInEx;
using BepInEx.Unity.IL2CPP;
using SwiftXP.SPT.Common.Loggers;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Configuration;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Data;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Patches;

namespace SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client;

[BepInPlugin("com.swiftxp.spt.showmethemoney.quicksell", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.sptushonka.custom")]
[BepInDependency("com.swiftxp.spt.showmethemoney", "3.0.0")]
[BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
[BepInProcess("EscapeFromTarkov.exe")]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        SimpleSptLogger simpleSptLogger = new(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_VERSION);
        PluginConfiguration pluginConfiguration = new(Config);

        PluginContextDataHolder.SetContextInstances(simpleSptLogger, pluginConfiguration);

        EnablePatches();
    }

    private static void EnablePatches()
    {
        new GridItemViewOnClickPatch().Enable();
        new InventoryScreenClosePatch().Enable();
        new InventoryScreenShowPatch().Enable();
    }
}