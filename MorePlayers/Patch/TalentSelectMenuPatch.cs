#region

using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Talents;
using UnityEngine;
using UnityEngine.UI;
using Zyklus.Managers;
using Zyklus.Player;
using Zyklus.UI;

#endregion

namespace MorePlayers
{
    public class TalentSelectMenuPatch
    {
        public static class MorePlayersTalentManager
        {
            internal static int[] SelectedIndex { get; set; } = { -1, -1 };
            internal static List<TalentAsset>[] PlayerTalentLists { get; private set; } = new List<TalentAsset>[MorePlayersMod.MAX_PLAYERS];

            internal static void Reset()
            {
                SelectedIndex = new[] { -1, -1 };
                PlayerTalentLists = new List<TalentAsset>[MorePlayersMod.MAX_PLAYERS];
                ;
            }
        }

        [HarmonyPatch(typeof(TalentSelectMenu), nameof(TalentSelectMenu.OnEndlessRunStart))]
        private static class TalentSelectMenu_OnEndlessRunStart
        {
            private static void Postfix()
            {
                try
                {
                    MorePlayersTalentManager.Reset();
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(TalentSelectMenu), nameof(TalentSelectMenu.SelectTalent))]
        private static class TalentSelectMenu_SelectTalent
        {
            private static void Postfix(int id, int player_id, TalentSelectMenu __instance)
            {
                try
                {
                    var talentList = Traverse.Create(__instance).Field<List<TalentAsset>>(player_id == 1 ? "talent_list_" : "talent_list_2_").Value;
                    MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[player_id - 1]] = talentList;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(TalentSelectMenu), nameof(TalentSelectMenu.SetupPlayers))]
        private static class TalentSelectMenu_SetupPlayers
        {
            private static bool Prefix(TalentSelectMenu __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var mode_ = traverse.Field<TalentSelectMenu.Mode>("mode_");
                    var is_coop_ = traverse.Field<bool>("is_coop_");
                    var talent_count_1_ = traverse.Field<int>("talent_count_1_");
                    var talent_count_2_ = traverse.Field<int>("talent_count_2_");
                    var player_base_ = traverse.Field<PlayerBase>("player_base_");
                    var player_base_2_ = traverse.Field<PlayerBase>("player_base_2_");
                    var talent_list_ = traverse.Field<List<TalentAsset>>("talent_list_");
                    var talent_list_2_ = traverse.Field<List<TalentAsset>>("talent_list_2_");
                    var starting_player_ = traverse.Field<PlayerLocalNumber>("starting_player_");
                    var player_ = traverse.Field<PlayerLocalNumber>("player_");
                    var player_2_ = traverse.Field<PlayerLocalNumber>("player_2_");
                    var player_enum_ = traverse.Field<PlayerCharacterEnum>("player_enum_");
                    var player_enum_2_ = traverse.Field<PlayerCharacterEnum>("player_enum_2_");
                    var avatar_ = traverse.Field<Image>("avatar_");
                    var avatar_2_ = traverse.Field<Image>("avatar_2_");
                    var mask_1_ = traverse.Field<Image>("mask_1_");
                    var mask_2_ = traverse.Field<Image>("mask_2_");

                    var localPlayers = PlayerManager.sSingleton.GetLocalPlayers();
                    if (starting_player_.Value > PlayerLocalNumber.Local2 ||
                        (localPlayers[0].pTalentManager.pAvailableTalentCount == 0 && localPlayers[1].pTalentManager.pAvailableTalentCount == 0))
                    {
                        localPlayers = localPlayers.Skip(2).ToList();
                        MorePlayersTalentManager.SelectedIndex = new[] { 2, 3 };
                    }
                    else
                    {
                        MorePlayersTalentManager.SelectedIndex = new[] { 0, 1 };
                    }
                    is_coop_.Value = localPlayers.Count > 1;
                    talent_count_1_.Value = 0;
                    talent_count_2_.Value = 0;

                    player_base_.Value = localPlayers[0];
                    talent_count_1_.Value = player_base_.Value.pTalentManager.pAvailableTalentCount;

                    if (MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[0]] == null)
                        MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[0]] = player_base_.Value.pTalentManager.GetRandomTalents();
                    talent_list_.Value = MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[0]];

                    player_.Value = player_base_.Value.pLocalNumber;
                    player_enum_.Value = player_base_.Value.pAvatarData.pCharacter;
                    avatar_.Value.sprite = EntityStaticDataContainer.sSingleton.GetEntityAvatar(player_enum_.Value.GetEntityEnum());
                    var currentSkinIndex = SkinStaticDataContainer.sSingleton.GetCurrentSkinIndex(player_enum_.Value);
                    var characterSkinIcon = SkinStaticDataContainer.sSingleton.GetCharacterSkinIcon(player_enum_.Value, currentSkinIndex);
                    if (characterSkinIcon != null)
                    {
                        mask_1_.Value.enabled = true;
                        mask_1_.Value.sprite = characterSkinIcon;
                    }
                    else
                    {
                        mask_1_.Value.enabled = false;
                    }

                    if (is_coop_.Value)
                    {
                        player_base_2_.Value = localPlayers[1];
                        talent_count_2_.Value = player_base_2_.Value.pTalentManager.pAvailableTalentCount;
                        if (MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[1]] == null)
                            MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[1]] = player_base_2_.Value.pTalentManager.GetRandomTalents();
                        talent_list_2_.Value = MorePlayersTalentManager.PlayerTalentLists[MorePlayersTalentManager.SelectedIndex[1]];
                        player_2_.Value = player_base_2_.Value.pLocalNumber;
                        player_enum_2_.Value = player_base_2_.Value.pAvatarData.pCharacter;
                        avatar_2_.Value.sprite = EntityStaticDataContainer.sSingleton.GetEntityAvatar(player_enum_2_.Value.GetEntityEnum());
                        currentSkinIndex = SkinStaticDataContainer.sSingleton.GetCurrentSkinIndex(player_enum_2_.Value);
                        characterSkinIcon = SkinStaticDataContainer.sSingleton.GetCharacterSkinIcon(player_enum_2_.Value, currentSkinIndex);
                        if (characterSkinIcon != null)
                        {
                            mask_2_.Value.enabled = true;
                            mask_2_.Value.sprite = characterSkinIcon;
                        }
                        else
                        {
                            mask_2_.Value.enabled = false;
                        }
                    }

                    if (talent_count_1_.Value > 0 && talent_count_2_.Value > 0)
                        mode_.Value = TalentSelectMenu.Mode.Coop;
                    else if (talent_count_1_.Value > 0)
                        mode_.Value = TalentSelectMenu.Mode.P1;
                    else
                        mode_.Value = TalentSelectMenu.Mode.P2;

                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(TalentSelectMenu), nameof(TalentSelectMenu.Show))]
        private static class TalentSelectMenu_Show
        {
            private static void Postfix(PlayerLocalNumber starting_player, TalentSelectMenu __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var mode_ = traverse.Field<TalentSelectMenu.Mode>("mode_").Value;
                    traverse.Method("NavigatePlayers", new[] { typeof(TalentSelectMenu.Mode) }, new object[] { mode_ }).GetValue();
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(TalentSelectMenu), nameof(TalentSelectMenu.SetupPanels))]
        private static class TalentSelectMenu_SetupPanels
        {
            private static void Postfix(TalentSelectMenu __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var mode_ = traverse.Field<TalentSelectMenu.Mode>("mode_");
                    var is_lock_1 = traverse.Field<bool>("is_lock_1");
                    var is_lock_2 = traverse.Field<bool>("is_lock_2");
                    var is_ready_1_ = traverse.Field<bool>("is_ready_1_");
                    var is_ready_2_ = traverse.Field<bool>("is_ready_2_");
                    var starting_player_ = traverse.Field<PlayerLocalNumber>("starting_player_");
                    var player_ = traverse.Field<PlayerLocalNumber>("player_");
                    var player_2_ = traverse.Field<PlayerLocalNumber>("player_2_");
                    var join_1_ = traverse.Field<GameObject>("join_1_");
                    var join_2_ = traverse.Field<GameObject>("join_2_");
                    if (mode_.Value == TalentSelectMenu.Mode.Coop)
                    {
                        is_lock_1.Value = starting_player_.Value != player_.Value;
                        is_lock_2.Value = starting_player_.Value != player_2_.Value;
                        join_1_.Value.SetActive(is_lock_1.Value);
                        join_2_.Value.SetActive(is_lock_2.Value);
                        is_ready_1_.Value = is_lock_1.Value;
                        is_ready_2_.Value = is_lock_2.Value;
                    }
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }

            /*private static bool Prefix(TalentSelectMenu __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var mode_ = traverse.Field<TalentSelectMenu.Mode>("mode_");
                    var talent_count_1_ = traverse.Field<int>("talent_count_1_");
                    var talent_count_2_ = traverse.Field<int>("talent_count_2_");
                    var panel_1_coop_pos_ = traverse.Field<Vector2>("panel_1_coop_pos_");
                    var panel_2_coop_pos_ = traverse.Field<Vector2>("panel_2_coop_pos_");
                    var is_joystick_ = traverse.Field<bool>("is_joystick_");
                    var is_joystick_2_ = traverse.Field<bool>("is_joystick_2_");
                    var is_lock_1 = traverse.Field<bool>("is_lock_1");
                    var is_lock_2 = traverse.Field<bool>("is_lock_2");
                    var is_ready_1_ = traverse.Field<bool>("is_ready_1_");
                    var is_ready_2_ = traverse.Field<bool>("is_ready_2_");
                    var starting_player_ = traverse.Field<PlayerLocalNumber>("starting_player_");
                    var player_ = traverse.Field<PlayerLocalNumber>("player_");
                    var player_2_ = traverse.Field<PlayerLocalNumber>("player_2_");
                    var group_1_ = traverse.Field<CanvasGroup>("group_1_");
                    var group_2_ = traverse.Field<CanvasGroup>("group_2_");
                    var panel_1_rect_ = traverse.Field<RectTransform>("panel_1_rect_");
                    var panel_2_rect_ = traverse.Field<RectTransform>("panel_2_rect_");
                    var panel_1_defualt_pos_ = traverse.Field<Vector2>("panel_1_defualt_pos_");
                    var join_1_ = traverse.Field<GameObject>("join_1_");
                    var join_2_ = traverse.Field<GameObject>("join_2_");
                    var progress_1_ = traverse.Field<GameObject>("progress_1_");
                    var progress_2_ = traverse.Field<GameObject>("progress_2_");
                    var current_progress_1_ = traverse.Field<FText>("current_progress_1_");
                    var current_progress_2_ = traverse.Field<FText>("current_progress_2_");
                    var max_progress_1_ = traverse.Field<FText>("max_progress_1_");
                    var max_progress_2_ = traverse.Field<FText>("max_progress_2_");
                    var current_talent_pick_1_ = traverse.Field<int>("current_talent_pick_1_");
                    var current_talent_pick_2_ = traverse.Field<int>("current_talent_pick_2_");

                    switch (mode_.Value)
                    {
                        case TalentSelectMenu.Mode.Coop:
                            is_joystick_.Value = LocalUserManager.sSingleton.CheckIsJoystickMode(player_.Value);
                            is_joystick_2_.Value = LocalUserManager.sSingleton.CheckIsJoystickMode(player_2_.Value);
                            group_1_.Value.blocksRaycasts = is_joystick_2_.Value;
                            group_2_.Value.blocksRaycasts = is_joystick_.Value;
                            group_1_.Value.alpha = 1f;
                            group_2_.Value.alpha = 1f;
                            panel_1_rect_.Value.anchoredPosition = panel_1_coop_pos_.Value;
                            panel_2_rect_.Value.anchoredPosition = panel_2_coop_pos_.Value;
                            is_lock_1.Value = starting_player_.Value != player_.Value;
                            is_lock_2.Value = starting_player_.Value != player_2_.Value;
                            join_1_.Value.SetActive(is_lock_1.Value);
                            join_2_.Value.SetActive(is_lock_2.Value);
                            is_ready_1_.Value = is_lock_1.Value;
                            is_ready_2_.Value = is_lock_2.Value;
                            if (talent_count_1_.Value > 1)
                            {
                                progress_1_.Value.SetActive(value: true);
                                current_talent_pick_1_.Value = 1;
                                UIUtility.UpdateTextContent(current_progress_1_.Value, current_talent_pick_1_.Value.ToString(), clean_text: true);
                                UIUtility.UpdateTextContent(max_progress_1_.Value, talent_count_1_.Value.ToString(), clean_text: true);
                            }
                            else
                            {
                                progress_1_.Value.SetActive(value: false);
                            }
                            if (talent_count_2_.Value > 1)
                            {
                                progress_2_.Value.SetActive(value: true);
                                current_talent_pick_2_.Value = 1;
                                UIUtility.UpdateTextContent(current_progress_2_.Value, current_talent_pick_2_.Value.ToString(), clean_text: true);
                                UIUtility.UpdateTextContent(max_progress_2_.Value, talent_count_2_.Value.ToString(), clean_text: true);
                            }
                            else
                            {
                                progress_2_.Value.SetActive(value: false);
                            }
                            break;
                        case TalentSelectMenu.Mode.P1:
                            is_joystick_2_.Value = false;
                            is_joystick_.Value = LocalUserManager.sSingleton.CheckIsJoystickMode(player_.Value);
                            group_1_.Value.blocksRaycasts = true;
                            group_2_.Value.blocksRaycasts = false;
                            group_1_.Value.alpha = 1f;
                            group_2_.Value.alpha = 0f;
                            panel_1_rect_.Value.anchoredPosition = panel_1_defualt_pos_.Value;
                            join_1_.Value.SetActive(value: false);
                            is_ready_1_.Value = false;
                            is_ready_2_.Value = true;
                            is_lock_1.Value = false;
                            is_lock_2.Value = true;
                            if (talent_count_1_.Value > 1)
                            {
                                progress_1_.Value.SetActive(value: true);
                                current_talent_pick_1_.Value = 1;
                                UIUtility.UpdateTextContent(current_progress_1_.Value, current_talent_pick_1_.Value.ToString(), clean_text: true);
                                UIUtility.UpdateTextContent(max_progress_1_.Value, talent_count_1_.Value.ToString(), clean_text: true);
                            }
                            else
                            {
                                progress_1_.Value.SetActive(value: false);
                            }
                            break;
                        case TalentSelectMenu.Mode.P2:
                            is_joystick_.Value = false;
                            is_joystick_2_.Value = LocalUserManager.sSingleton.CheckIsJoystickMode(player_2_.Value);
                            group_1_.Value.blocksRaycasts = false;
                            group_2_.Value.blocksRaycasts = true;
                            group_1_.Value.alpha = 0f;
                            group_2_.Value.alpha = 1f;
                            panel_2_rect_.Value.anchoredPosition = panel_1_defualt_pos_.Value;
                            join_2_.Value.SetActive(value: false);
                            is_ready_1_.Value = true;
                            is_ready_2_.Value = false;
                            is_lock_1.Value = true;
                            is_lock_2.Value = false;
                            if (talent_count_2_.Value > 1)
                            {
                                progress_2_.Value.SetActive(value: true);
                                current_talent_pick_2_.Value = 1;
                                UIUtility.UpdateTextContent(current_progress_2_.Value, current_talent_pick_2_.Value.ToString(), clean_text: true);
                                UIUtility.UpdateTextContent(max_progress_2_.Value, talent_count_2_.Value.ToString(), clean_text: true);
                            }
                            else
                            {
                                progress_2_.Value.SetActive(value: false);
                            }
                            break;
                    }
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }*/
        }
    }
}
