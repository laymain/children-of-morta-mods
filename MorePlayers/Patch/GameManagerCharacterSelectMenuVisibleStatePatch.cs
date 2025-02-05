using System;
using Altar.Pool;
using HarmonyLib;
using Zyklus.Managers;
using Zyklus.Player;
using Zyklus.UI;

namespace MorePlayers.Patch
{
    public static class GameManagerCharacterSelectMenuVisibleStatePatch
    {
        [HarmonyPatch(typeof(GameManagerCharacterSelectMenuVisibleState), nameof(GameManagerCharacterSelectMenuVisibleState.Enter))]
        private static class GameManagerCharacterSelectMenuVisibleState_Enter
        {
            private static void Postfix(int event_code, object sender, ListPoolInstance<object> event_parameters, GameManagerCharacterSelectMenuVisibleState __instance)
            {
                try
                {
                    if (PlayerManager.sSingleton.GetActiveCapsule().pPlayers.Count >= 2)
                    {
                        LocalUserManager.sSingleton.StartUserManagement();
                        Traverse.Create(__instance).Field<bool>("started_side_user_login_").Value = true;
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
