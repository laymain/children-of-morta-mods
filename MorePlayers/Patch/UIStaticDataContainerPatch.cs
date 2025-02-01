#region

using System;
using HarmonyLib;
using UnityEngine;
using Zyklus.Player;
using Zyklus.UI;

#endregion

namespace MorePlayers.Patch
{
    public static class UIStaticDataContainerPatch
    {
        [HarmonyPatch(typeof(UIStaticDataContainer), nameof(UIStaticDataContainer.Awake))]
        private static class UIStaticDataContainer_Awake
        {
            private static void Postfix(UIStaticDataContainer __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var player_accent_colors_ = traverse.Field<Color[]>("player_accent_colors_");
                    if (player_accent_colors_.Value.Length < MorePlayersMod.MAX_PLAYERS)
                    {
                        var colors = new Color[MorePlayersMod.MAX_PLAYERS];
                        player_accent_colors_.Value.CopyTo(colors, 0);
                        for (var i = player_accent_colors_.Value.Length; i < colors.Length; i++)
                            colors[i] = Color.clear;
                        colors[2] = new Color(0.275f, 0.859f, 0.549f);
                        colors[3] = new Color(0.678f, 0.275f, 0.859f);
                        player_accent_colors_.Value = colors;
                    }
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(UIStaticDataContainer), nameof(UIStaticDataContainer.GetPlayerAccentColor))]
        private static class UIStaticDataContainer_GetPlayerAccentColor
        {
            private static bool Prefix(PlayerNumber player, UIStaticDataContainer __instance, ref Color __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var player_accent_colors_ = traverse.Field<Color[]>("player_accent_colors_").Value;
                    var num = Mathf.Clamp(player.ToPlayerIndex(), 0, player_accent_colors_.Length - 1);
                    __result = player_accent_colors_[num];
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
