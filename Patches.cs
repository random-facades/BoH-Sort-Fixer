using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SecretHistories.Enums;
using SecretHistories.Spheres;
using SecretHistories.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SortFixer;

public class Patches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Sphere), nameof(Sphere.RemoveToken))]
    static void RemoveToken_Postfix(Token token, Context context, Sphere __instance)
    {
        UIHandSphere uiSphere = __instance as UIHandSphere;
        if (uiSphere != null)
        {
            Plugin.logger.LogInfo("RemoveToken_Postfix - " + __instance.Id + " - " + context.actionSource);
            Plugin.TriggerSort(uiSphere);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(UIHandSphere), nameof(UIHandSphere.AcceptToken))]
    static void AcceptToken_Postfix(Token token, Context context, UIHandSphere __instance)
    {
        if (context.actionSource != Context.ActionSource.CalvedStack)
        {
            Plugin.logger.LogInfo("AcceptToken_Postfix - " + __instance.Id + " - " + context.actionSource);
            Plugin.TriggerSort(__instance);
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(UIHandSphere), nameof(UIHandSphere.RequestSortTokens))]
    static bool RequestSortTokens_Prefix(
        UIHandSphere __instance,
        Button ___levelSortButton,
        Button ___defaultSortButton
    )
    {
        if (Plugin.cfg.IsAutoSortActive(__instance.Id))
        {
            Plugin.logger.LogInfo("RequestSortTokens_Prefix - " + __instance.Id);
            Plugin.cfg.ToggleSortType(__instance.Id);
            RefreshSort(__instance, ___levelSortButton, ___defaultSortButton);
            return false;
        }
        return true;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(UIHandSphere), "ShowByDefaultSortButton")]
    [HarmonyPatch(typeof(UIHandSphere), "ShowByLevelSortButton")]
    static bool ShowBy_Prefix(UIHandSphere __instance)
    {
        return !Plugin.cfg.IsAutoSortActive(__instance.Id);
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(UIHandSphere), nameof(UIHandSphere.TryRevertTokenPositions))]
    static bool TryRevertTokenPositions_Prefix(
        UIHandSphere __instance,
        CanvasGroupFader ___undoButtonFader,
        Button ___levelSortButton,
        Button ___defaultSortButton
    )
    {
        if (Plugin.cfg.ToggleAutoSort(__instance.Id))
        {
            Plugin.logger.LogInfo("TryRevertTokenPositions_Prefix - " + __instance.Id);
            RefreshSort(__instance, ___levelSortButton, ___defaultSortButton);
        }
        SetUndoable_Prefix(false, __instance, ___undoButtonFader);
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(UIHandSphere), "SetUndoable")]
    static bool SetUndoable_Prefix(
        bool undoable,
        UIHandSphere __instance,
        CanvasGroupFader ___undoButtonFader
    )
    {
        Image img;
        FieldInfo field = typeof(CanvasGroupFader).GetField(
            "_image",
            BindingFlags.NonPublic | BindingFlags.Instance
        );
        if (field != null)
        {
            img = field.GetValue(___undoButtonFader) as Image;
            if (Plugin.cfg.IsAutoSortActive(__instance.Id))
            {
                img.color = new Color(1.0f, 1.0f, 1.0f);
            }
            else
            {
                img.color = new Color(0.70588235f, 0.70588235f, 0.70588235f);
            }
        }
        ___undoButtonFader.Show();
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Meniscate), nameof(Meniscate.GetEarlierCardsOnTop))]
    static bool GetEarlierCardsOnTop_Prefix(Meniscate __instance, ref bool __result)
    {
        if (Plugin.ActiveSort)
        {
            __result = Plugin.cfg.GetEarlierCardsOnTop(Plugin.ActiveSphere);
            return false;
        }
        return true;
    }

    private static void RefreshSort(UIHandSphere instance, Button levelBtn, Button defaultBtn)
    {
        Plugin.logger.LogInfo("RefreshSort - " + instance.Id);
        bool byLevel = Plugin.cfg.GetSortType(instance.Id);
        levelBtn.gameObject.SetActive(!byLevel);
        defaultBtn.gameObject.SetActive(byLevel);
        Plugin.TriggerSort(instance);
    }
}
