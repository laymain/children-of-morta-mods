#region

using System;
using HarmonyLib;
using Zyklus.Managers;
using Zyklus.Player;

#endregion

namespace MorePlayers.Patch
{
    public static class ScrollHandlerComponentPatch
    {
        [HarmonyPatch(typeof(ScrollHandlerComponent), nameof(ScrollHandlerComponent.Update))]
        private static class ScrollHandlerComponent_Update
        {
            private static bool Prefix(ScrollHandlerComponent __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var is_active_ = traverse.Field<bool>("is_active_").Value;
                    if (is_active_)
                    {
                        var scroll_handler_ = traverse.Field<UIScrollHandler>("UIScrollHandler").Value;
                        for (var i = 0; i < MorePlayersMod.MAX_PLAYERS; i++)
                            scroll_handler_.MoveForAxis(LocalUserManager.sSingleton.GetCurrentUIKeymapState((PlayerLocalNumber)i).pScroll);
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
