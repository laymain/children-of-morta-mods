#region

using System;
using System.Collections.Generic;
using System.Linq;
using Altar;
using HarmonyLib;
using UnityEngine;
using Zyklus;
using Zyklus.LevelGeneration;
using Zyklus.LevelGeneration.Copenhagen;
using Zyklus.LevelGeneration.Players;
using Zyklus.Managers;
using Zyklus.Network;
using Zyklus.Player;
using Zyklus.Rune;
using Zyklus.UI;
using Zyklus.UI.CharacterSelectMenu;

#endregion

namespace MorePlayers.Patch
{
    public static class MorePlayersPatch
    {
        [HarmonyPatch(typeof(UIParliament), nameof(UIParliament.Awake))]
        private static class UIParliamentAwake
        {
            private static void Postfix(UIParliament __instance)
            {
                try
                {
                    Traverse.Create(__instance).Field("players_hud_").SetValue(new PlayerHUDComponent[MorePlayersMod.MAX_PLAYERS]);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(PlayersMatrixPassDataGenerator), nameof(PlayersMatrixPassDataGenerator.GenerateData))]
        private static class PlayersMatrixPassDataGenerator_GenerateData
        {
            private static bool Prefix(Matrix matrix, MatrixPassDataCollection data_collection, PlayersMatrixPassDataGenerator __instance,
                ref IEnumerable<MatrixPassDataBase> __result)
            {
                try
                {
                    __result = GenerateData(matrix, data_collection, __instance);
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }

            private static IEnumerable<MatrixPassDataBase> GenerateData(Matrix matrix, MatrixPassDataCollection data_collection, PlayersMatrixPassDataGenerator __instance)
            {
                _ = LobbyManager.sSingleton;

                var traverse = Traverse.Create(__instance);
                var mode_ = traverse.Field("mode_").GetValue<PlayersMatrixPassDataGenerator.Mode>();
                var player_spawning_tag_ = traverse.Field("player_spawning_tag_").GetValue<TagPointAsset>();
                var spawn_points_transform_ = traverse.Field("spawn_points_transform_").GetValue<Transform[]>();


                var players_count = PlayerManager.sSingleton.pTotalPlayerCount;
                List<Vector2> players_start_position_ = null;
                if (mode_ == PlayersMatrixPassDataGenerator.Mode.PlayerSpawningTag)
                {
                    var start_tile_container = matrix.FindRoomByTag(Castle.sSingleton.pPlayersTileContainerTagAsset);
                    if (start_tile_container == null)
                    {
                        Debug.LogError("Generating player positions failed because there is no start room in matrix " + matrix.pMatrixID);
                        yield return null;
                    }

                    var list = start_tile_container.FindTiles((TileData tile) => tile.CheckSpawningTag(player_spawning_tag_));
                    if (list == null || list.Count == 0)
                    {
                        Debug.LogError("Generating player positions failed because there were no spawning tag on " + matrix.pRooms[0].name);
                        yield return null;
                    }

                    if (list.Count < players_count)
                    {
                        Debug.Log($"Generating missing player positions ({list.Count} / {players_count}) on {matrix.pRooms[0].name}");
                        var lastPosition = list.Last();
                        while (list.Count < players_count)
                            list.Add(lastPosition);
                    }

                    players_start_position_ = new List<Vector2>();
                    for (var i = 0; i < players_count; i++) players_start_position_.Add(list[i].GetPosition());
                }
                else
                {
                    if (spawn_points_transform_.Length == 0)
                    {
                        Debug.LogWarning("Generating player positions failed because no spawn point transform");
                        yield return null;
                    }

                    if (spawn_points_transform_.Length < players_count)
                        Debug.Log($"Generating missing player spawn point transforms ({spawn_points_transform_.Length} / {players_count})");

                    players_start_position_ = new List<Vector2>();
                    for (var j = 0; j < players_count; j++)
                        players_start_position_.Add(spawn_points_transform_[Mathf.Min(j, spawn_points_transform_.Length - 1)].position);
                }

                yield return new PlayersMatrixPassData(players_start_position_);
            }
        }

        [HarmonyPatch(typeof(UIParliament), nameof(UIParliament.SetTooltipsVisible))]
        private static class UIParliament_SetTooltipsVisible
        {
            private static bool Prefix(bool visible, UIParliament __instance)
            {
                try
                {
                    for (var i = 0; i < __instance.pPlayersHUD.Length; i++)
                    {
                        __instance.pPlayersHUD[i].pHUDTooltip.SetVisible(visible);
                        if (!visible)
                            __instance.HideTooltip((PlayerLocalNumber)i);
                    }
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(PlayerHUDComponent), nameof(PlayerHUDComponent.Awake))]
        private static class PlayerHUDComponent_Awake
        {
            private static bool Prefix(PlayerHUDComponent __instance)
            {
                try
                {
                    if (__instance.name.EndsWith("(Clone)"))
                        return false;
                    if (__instance.pIndex == 1)
                        for (var index = 2; index < MorePlayersMod.MAX_PLAYERS; index++)
                            CreatePlayerHud(__instance, index);
                    FixPlayerHudElementsPosition(__instance, __instance.pIndex);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
                return true;
            }

            private static void CreatePlayerHud(PlayerHUDComponent __instance, int index)
            {
                var playerHud = GameObject.Instantiate(__instance, __instance.transform.parent);
                playerHud.name = $"P{index + 1}";
                var traverse = Traverse.Create(playerHud);
                traverse.Field<int>("index_").Value = index;
                traverse.Method("Awake").GetValue();
            }

            private static void FixPlayerHudElementsPosition(PlayerHUDComponent playerHud, int index)
            {
                FixPlayerHudElementPosition(playerHud, index, "Static Canvas/Main/Body");
                FixPlayerHudElementPosition(playerHud, index, "Dynamic Canvas/Main/Body");
            }

            private static void FixPlayerHudElementPosition(PlayerHUDComponent playerHud, int index, string childPath)
            {
                var rect = playerHud.transform.Find(childPath)?.GetComponent<RectTransform>();
                if (rect == null)
                {
                    MorePlayersMod.PublicLogger.LogError($"PlayerHud {playerHud.name} child not found: {childPath}");
                    return;
                }
                rect.localScale *= 0.75f;
                rect.anchoredPosition *= 0.75f;
                if (index > 1)
                {
                    var coef = index - 1f;
                    rect.anchoredPosition = new Vector2
                    (
                        rect.anchoredPosition.x - rect.sizeDelta.x * 2.25f * coef,
                        rect.anchoredPosition.y
                    );
                }
            }
        }

        [HarmonyPatch(typeof(ButtonUIController), nameof(ButtonUIController.Initialize))]
        private static class ButtonUIController_Initialize
        {
            private static void Postfix(ButtonUIController __instance)
            {
                try
                {
                    Traverse.Create(__instance).Field("about_to_click_").SetValue(new bool[MorePlayersMod.MAX_PLAYERS]);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(GameSettings), nameof(GameSettings.pMaxSideUsersCount), MethodType.Getter)]
        private static class GameSettingsMaxSideUsersCount
        {
            private static bool Prefix(ref int __result)
            {
                __result = MorePlayersMod.MAX_PLAYERS - 1;
                return false;
            }
        }


    }
}
