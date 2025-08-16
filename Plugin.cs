using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SecretHistories.Enums;
using SecretHistories.Spheres;
using SecretHistories.UI;

namespace SortFixer;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    public static ManualLogSource logger;
    public static bool ActiveSort = false;
    private static bool NeedAnotherSort = false;
    public static string ActiveSphere;

    public static SortConfig cfg;

    private void Awake()
    {
        Harmony.CreateAndPatchAll(typeof(Patches));

        cfg = new SortConfig(Config);

        logger = base.Logger;
        logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    public static void TriggerSort(Sphere sphere)
    {
        if (ActiveSort)
        {
            NeedAnotherSort = true;
            return;
        }
        if (!cfg.IsAutoSortActive(sphere.Id))
            return;

        NeedAnotherSort = false;
        ActiveSort = true;
        ActiveSphere = sphere.Id;

        // Try to sort 3 times
        if (!AttemptSort(sphere))
            if (!AttemptSort(sphere))
                AttemptSort(sphere);

        ActiveSort = false;
        ActiveSphere = null;

        if (NeedAnotherSort)
            TriggerSort(sphere);
    }

    private static bool AttemptSort(Sphere sphere)
    {
        TokenSortStrategy sortStrat = TokenSortStrategy.ByLabelFirst;
        if(cfg.GetSortType(sphere.Id))
            sortStrat = TokenSortStrategy.ByLevelFirst;
        return sphere.Choreographer.SortTokens(sortStrat);
    }

    public static bool IsHandSphere(string id)
    {
        return (id == "hand.memories") || (id == "hand.abilities") || (id == "hand.skills") || (id == "hand.misc");
    }
}
