using System;
using HarmonyLib;
using Zyklus.Player;
using Zyklus.UI;

namespace MorePlayers.Patch
{
    public static class MenuBasePatch
    {
        [HarmonyPatch(typeof(MenuBase), nameof(MenuBase.PanelElementsChanged))]
        private static class MenuBase_PanelElementsChanged
        {
            private static bool Prefix(MenuBase __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    for (var i = 0; i < MorePlayersMod.MAX_PLAYERS; i++)
                        if (UIManager.sSingleton.IsMenuPushed((PlayerLocalNumber)i, __instance))
                        {
                            traverse.Method("GeneratePanelNavigations").GetValue();
                            break;
                        }

                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }
    }
}
