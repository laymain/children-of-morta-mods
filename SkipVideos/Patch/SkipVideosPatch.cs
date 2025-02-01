using System;
using HarmonyLib;
using Zyklus.Managers;

namespace SkipVideos.Patch
{
    public static class SkipVideosPatch
    {
        [HarmonyPatch(typeof(Singularity), nameof(Singularity.Start))]
        private static class Singularity_Start
        {
            private static void Postfix(Singularity __instance)
            {
                try
                {
                    __instance.SplashFinished();
                }
                catch (Exception exception)
                {
                    SkipVideosMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }
    }
}
