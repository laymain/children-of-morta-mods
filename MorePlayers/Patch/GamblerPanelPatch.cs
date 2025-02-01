using System;
using HarmonyLib;
using Zyklus.Managers;
using Zyklus.UI;

namespace MorePlayers.Patch
{
    public static class GamblerPanelPatch
    {
        [HarmonyPatch(typeof(GamblerPanel), nameof(GamblerPanel.Awake))]
        private static class GamblerPanel_Awake
        {
            private static void Postfix(GamblerPanel __instance)
            {
                try
                {
                    // TODO: should handle only two panels with different players like TalentMenu
                    Traverse.Create(__instance).Field("current_panels_").SetValue(new GamblerDetailPanel[MorePlayersMod.MAX_PLAYERS]);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(GamblerPanel), nameof(GamblerPanel.Setup))]
        private static class GamblerPanel_Setup
        {
            private static void Postfix(GamblerPanel __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var current_panels_ = traverse.Field<GamblerDetailPanel[]>("current_panels_").Value;
                    var ui_items_ = traverse.Field<GamblerDetailPanel[]>("ui_items_").Value;
                    var HideOthers = traverse.Method("HideOthers", new[] { typeof(int), typeof(int) });

                    if (PlayerManager.sSingleton.pLocalPlayerCountSelfIncluded == 1)
                    {
                        current_panels_[0] = ui_items_[0];
                        HideOthers.GetValue(1, 2);
                    }
                    else
                    {
                        current_panels_[0] = ui_items_[1];
                        for (int i = 1; i < PlayerManager.sSingleton.pLocalPlayerCountSelfIncluded; i++)
                            current_panels_[i] = ui_items_[2];
                        HideOthers.GetValue(0, 0);
                    }
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }
    }
}
