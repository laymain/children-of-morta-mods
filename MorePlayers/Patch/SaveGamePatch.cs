#region

using System;
using System.Collections;
using HarmonyLib;
using Zyklus.Platform;
using Zyklus.Service;

#endregion

namespace MorePlayers.Patch
{
    public static class SaveGamePatch
    {
        public static IEnumerator YieldBreak()
        {
            yield break;
        }

        [HarmonyPatch(typeof(SteamService), nameof(SteamService.LoadCoroutine))]
        private static class SteamService_LoadCoroutine
        {
            private static bool Prefix(SaveDataType save_data_type, int save_slot_id, ProfileLoadDoneDelegate done_callback, ref IEnumerator __result)
            {
                try
                {
                    SteamStorage.LoadProfileBuffer(save_data_type, save_slot_id, out var status, out var data);
                    done_callback(data, status);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    done_callback(Array.Empty<byte>(), LoadDoneStatus.CorruptedFile);
                }
                __result = YieldBreak();
                return false;
            }
        }
    }
}
