#region

using System;
using HarmonyLib;
using Zyklus.InputHandling;

#endregion

namespace MorePlayers.Patch
{
    public static class StaticPatch
    {
        public static void Apply()
        {
            try
            {
                var cooldownUtility = Traverse.Create(typeof(CooldownUtility));
                cooldownUtility.Field("kUINavIds").SetValue(new[] { "P1UINavigation", "P2UINavigation", "P3UINavigation", "P4UINavigation" });
                cooldownUtility.Field("kUIAcceptIDs").SetValue(new[] { "P1UIAccept", "P2UIAccept", "P3UIAccept", "P4UIAccept" });
            }
            catch (Exception exception)
            {
                MorePlayersMod.PublicLogger.LogError(exception.ToString());
            }
        }
    }
}
