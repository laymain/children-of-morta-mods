using Altar.Localization;
using HarmonyLib;

namespace MorePlayers.Patch
{
    public static class LocalizedTextUtilityPatch
    {
        [HarmonyPatch(typeof(LocalizedText), nameof(LocalizedText.GetText))]
        private static class LocalizedText_GetText
        {
            private static void Postfix(Locales local, LocalizedTextUtility.ProcessFlag process_flags, LocalizedText __instance, ref string __result)
            {
                if (string.IsNullOrEmpty(__result))
                    __result = __instance.ForceGetKey();
            }
        }
    }
}
