using HarmonyLib;

namespace UnlockAll;

internal static class UnlockPatches
{
    public static void Apply(Harmony h)
    {
        var aoc = AccessTools.TypeByName("AddOnContentManager");
        var mRight = aoc != null ? AccessTools.Method(aoc, "isExistsCharacterRight", new[] { typeof(int), typeof(string) }) : null;
        if (mRight != null)
        {
            h.Patch(mRight, postfix: new HarmonyMethod(typeof(UnlockPatches), nameof(ForceOwned)));
            Plugin.Logger.LogInfo("UnlockAll: isExistsCharacterRight -> true");
        }
        else Plugin.Logger.LogError("UnlockAll: AddOnContentManager.isExistsCharacterRight not found");

        var cdm = AccessTools.TypeByName("CharacterDataManager");
        var mUsable = cdm != null ? AccessTools.Method(cdm, "isUsableCharacterInternal") : null;
        if (mUsable != null)
        {
            h.Patch(mUsable, postfix: new HarmonyMethod(typeof(UnlockPatches), nameof(ForceCharacterUsable)));
            Plugin.Logger.LogInfo("UnlockAll: isUsableCharacterInternal -> true");
        }
        else Plugin.Logger.LogError("UnlockAll: CharacterDataManager.isUsableCharacterInternal not found");

        var mCharSp = cdm != null ? AccessTools.Method(cdm, "initDlcSpRights") : null;
        if (mCharSp != null)
            h.Patch(mCharSp, postfix: new HarmonyMethod(typeof(UnlockPatches), nameof(ForceCharacterSpRights)));
        else Plugin.Logger.LogError("UnlockAll: CharacterDataManager.initDlcSpRights not found");

        var mdm = AccessTools.TypeByName("MapDataManager");
        var mMapSp = mdm != null ? AccessTools.Method(mdm, "initDlcSpRights") : null;
        if (mMapSp != null)
            h.Patch(mMapSp, postfix: new HarmonyMethod(typeof(UnlockPatches), nameof(ForceMapSpRights)));
        else Plugin.Logger.LogError("UnlockAll: MapDataManager.initDlcSpRights not found");
    }

    private static void ForceOwned(ref bool __result) => __result = true;

    private static void ForceCharacterUsable(ref bool __result) => __result = true;

    private static void ForceCharacterSpRights(object __instance)
    {
        SetTrue(__instance, "_haveSpCharacterUsableRights");
        SetTrue(__instance, "_haveSpTopKnotUsableRights");
    }

    private static void ForceMapSpRights(object __instance)
    {
        SetTrue(__instance, "_haveAllStageUsableRights");
    }

    private static void SetTrue(object instance, string field)
    {
        if (instance == null) return;
        var f = AccessTools.Field(instance.GetType(), field);
        if (f != null) f.SetValue(instance, true);
        else Plugin.Logger.LogWarning($"UnlockAll: field {field} not found on {instance.GetType().Name}");
    }
}
