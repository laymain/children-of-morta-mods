using HarmonyLib;
using Zyklus.InputHandling;
using Zyklus.Player;

namespace MorePlayers.Utility
{
    public static class Cooldown
    {
        private static float UITimeGetter()
        {
            return Time.frameCount2;
        }

        public static class Action
        {
            public static string UICancel = "UI_CANCEL";
        }

        public static void StartPlayerCooldown(PlayerLocalNumber playerLocalNumber, string identifier)
        {
            CooldownUtility.StartCooldown($"{identifier}_{playerLocalNumber}", Time.frameCount2 + 2, UITimeGetter);
        }

        public static bool PlayerCoolingDown(PlayerLocalNumber playerLocalNumber, string identifier)
        {
            return CooldownUtility.CoolingDown($"{identifier}_{playerLocalNumber}");
        }
    }
}
