using System;
using System.Linq;
using Altar.Localization;
using Altar.Utilities;
using HarmonyLib;
using MorePlayers.Utility;
using UnityEngine;
using UnityEngine.UI;
using Zyklus.InputHandling;
using Zyklus.Managers;
using Zyklus.Network;
using Zyklus.Player;
using Zyklus.UI;
using Zyklus.UI.CharacterSelectMenu;

namespace MorePlayers.Patch
{
    public static class CharacterSelectPatch
    {
        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.UpdateChracterPanels))]
        private static class CharacterSelect_UpdateChracterPanels
        {
            private static bool Prefix(CharacterSelect __instance)
            {
                try
                {
                    UpdateChracterPanels(__instance);
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }

            private static void UpdateChracterPanels(CharacterSelect __instance)
            {
                var traverse = Traverse.Create(__instance);
                var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_").Value;
                if (active_capsule_ != null)
                {
                    foreach (var player in active_capsule_.pPlayers)
                    {
                        var playerNumber = ((int)player.pLocalNumberOnOwner).ToPlayerNumber();
                        if (!__instance.HasPlayerSelected(playerNumber))
                            __instance.GetCharacterPanel(playerNumber).UpdateData(playerNumber, (PlayerCharacterEnum)player.pLocalNumberOnOwner);
                        else
                            __instance.GetCharacterPanel(playerNumber).UpdateData(playerNumber, __instance.GetPlayerSelection(playerNumber));
                    }
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.SetupEggReset))]
        private static class CharacterSelect_SetupEggReset
        {
            private static bool Prefix(bool is_large, CharacterSelect __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var cure_fatigue_parent_go_ = traverse.Field<GameObject>("cure_fatigue_parent_go_").Value;
                    var cure_fatigue_go_ = Resize(traverse.Field<GameObject[]>("cure_fatigue_go_"));
                    var large_cure_fatigue_go_ = Resize(traverse.Field<GameObject[]>("large_cure_fatigue_go_"));
                    var current_egg_count_ = Resize(traverse.Field<FText[]>("current_egg_count_"));
                    var egg_count_ = Resize(traverse.Field<FText[]>("egg_count_"));
                    var large_egg_count_ = Resize(traverse.Field<FText[]>("large_egg_count_"));
                    var current_egg_active_image_ = Resize(traverse.Field<Image[]>("current_egg_active_image_"));
                    var egg_active_image_ = Resize(traverse.Field<Image[]>("egg_active_image_"));
                    var large_egg_active_image_ = Resize(traverse.Field<Image[]>("large_egg_active_image_"));
                    var current_egg_deactive_image_ = Resize(traverse.Field<Image[]>("current_egg_deactive_image_"));
                    var egg_deactive_image_ = Resize(traverse.Field<Image[]>("egg_deactive_image_"));
                    var large_egg_deactive_image_ = Resize(traverse.Field<Image[]>("large_egg_deactive_image_"));
                    var current_fatigue_cg_ = Resize(traverse.Field<CanvasGroup[]>("current_fatigue_cg_"));
                    var cure_fatigue_cg_ = Resize(traverse.Field<CanvasGroup[]>("cure_fatigue_cg_"));
                    var large_cure_fatigue_cg_ = Resize(traverse.Field<CanvasGroup[]>("large_cure_fatigue_cg_"));
                    var current_cure_fatigue_go_ = Resize(traverse.Field<GameObject[]>("current_cure_fatigue_go_"));

                    if (cure_fatigue_parent_go_.transform.childCount < MorePlayersMod.MAX_PLAYERS)
                    {
                        for (var i = cure_fatigue_parent_go_.transform.childCount; i < MorePlayersMod.MAX_PLAYERS; i++)
                        {
                            var source = cure_fatigue_parent_go_.transform.Find($"p{i - 1}");
                            var item = GameObject.Instantiate(source, source.parent);
                            item.name = $"p{i + 1}";
                            item.GetComponent<RectTransform>().anchoredPosition -= new Vector2(0, 50);
                            SetPlayerText(item.Find("normal/parent/number"), item.name.ToUpper(), i);
                            SetPlayerText(item.Find("large/parent/number"), item.name.ToUpper(), i);
                            cure_fatigue_go_[i] = item.Find("normal").gameObject;
                            large_cure_fatigue_go_[i] = item.Find("large").gameObject;
                            egg_count_[i] = item.Find("normal/parent/egg count").GetComponent<FText>();
                            large_egg_count_[i] = item.Find("large/parent/egg count").GetComponent<FText>();
                            egg_active_image_[i] = item.Find("normal/parent/egg_active").GetComponent<Image>();
                            large_egg_active_image_[i] = item.Find("large/parent/egg_active").GetComponent<Image>();
                            egg_deactive_image_[i] = item.Find("normal/parent/egg_deactive").GetComponent<Image>();
                            large_egg_deactive_image_[i] = item.Find("large/parent/egg_deactive").GetComponent<Image>();
                            cure_fatigue_cg_[i] = cure_fatigue_go_[i].GetComponent<CanvasGroup>();
                            large_cure_fatigue_cg_[i] = large_cure_fatigue_go_[i].GetComponent<CanvasGroup>();
                        }
                    }

                    for (int i = 0; i < cure_fatigue_go_.Length; i++)
                    {
                        cure_fatigue_go_[i].SetActive(value: false);
                        large_cure_fatigue_go_[i].SetActive(value: false);
                        current_egg_count_[i] = (is_large ? large_egg_count_[i] : egg_count_[i]);
                        current_egg_active_image_[i] = (is_large ? large_egg_active_image_[i] : egg_active_image_[i]);
                        current_egg_deactive_image_[i] = (is_large ? large_egg_deactive_image_[i] : egg_deactive_image_[i]);
                        current_fatigue_cg_[i] = (is_large ? large_cure_fatigue_cg_[i] : cure_fatigue_cg_[i]);
                        current_cure_fatigue_go_[i] = (is_large ? large_cure_fatigue_go_[i] : cure_fatigue_go_[i]);
                        current_cure_fatigue_go_[i].SetActive(value: true);
                    }
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }

            private static T[] Resize<T>(Traverse<T[]> array)
            {
                if (array.Value.Length == MorePlayersMod.MAX_PLAYERS)
                    return array.Value;
                var extended = new T[MorePlayersMod.MAX_PLAYERS];
                array.Value.CopyTo(extended, 0);
                array.Value = extended;
                return extended;
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.GetPlayerNumber))]
        private static class CharacterSelect_GetPlayerNumber
        {
            private static bool Prefix(PlayerLocalNumber player_local_number, CharacterSelect __instance, ref PlayerNumber __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var current_mode_ = traverse.Field<CharacterSelect.Mode>("current_mode_").Value;
                    switch (current_mode_)
                    {
                        case CharacterSelect.Mode.MasterSolo:
                        case CharacterSelect.Mode.MasterOnlineCoop:
                            __result = PlayerNumber.P1;
                            break;
                        case CharacterSelect.Mode.MasterLocalCoop:
                            __result = ((int)player_local_number).ToPlayerNumber();
                            break;
                        case CharacterSelect.Mode.Slave:
                            __result = PlayerNumber.P2; // issue here with network players
                            break;
                        default:
                            __result = PlayerNumber.None;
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

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.GetPlayerLocalNumber))]
        private static class CharacterSelect_GetPlayerLocalNumber
        {
            private static bool Prefix(PlayerNumber player_number, ref PlayerLocalNumber __result)
            {
                try
                {
                    __result = (PlayerLocalNumber)(player_number.ToPlayerIndex() + 1);
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.CheckAllPlayersReady))]
        private static class CharacterSelect_CheckAllPlayersReady
        {
            private static bool Prefix(CharacterSelect __instance, ref bool __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var current_mode_ = traverse.Field<CharacterSelect.Mode>("current_mode_").Value;
                    var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_").Value;
                    if (current_mode_ == CharacterSelect.Mode.Slave || current_mode_ == CharacterSelect.Mode.Invalid)
                    {
                        __result = false;
                        return false;
                    }
                    if (!__instance.IsCoop())
                    {
                        __result = __instance.HasPlayerSelected(PlayerNumber.P1);
                        return false;
                    }
                    __result = active_capsule_.pPlayers.All(player => __instance.HasPlayerSelected(((int)player.pLocalNumberOnOwner).ToPlayerNumber()));
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.InitVariables))]
        private static class CharacterSelect_InitVariables
        {
            private static void Postfix(CharacterSelect __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    traverse.Field("cure_fatigue_target_").SetValue(new CharacterButton[MorePlayersMod.MAX_PLAYERS]);
                    CreatePanels(traverse);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }

            private static void CreatePanels(Traverse traverse)
            {
                var character_panels_ = traverse.Field<CharacterPanel[]>("character_panels_");
                var extended_character_panels = new CharacterPanel[MorePlayersMod.MAX_PLAYERS];
                character_panels_.Value.CopyTo(extended_character_panels, 0);
                for (var i = character_panels_.Value.Length; i < extended_character_panels.Length; i++)
                {
                    var playerId = $"{i + 1}";
                    var panel = character_panels_.Value[i % 2];
                    var newPanel = GameObject.Instantiate(panel, panel.transform.position, panel.transform.rotation, panel.transform.parent);
                    newPanel.name = panel.name.Replace($"{i % 2 + 1}", playerId);
                    var number = newPanel.transform.Find("number");
                    if (number != null)
                    {
                        var fText = number.GetComponent<FText>();
                        if (fText != null)
                        {
                            var initial_string_ = Traverse.Create(fText).Field<string>("initial_string_");
                            var text = initial_string_.Value.Replace($"{i % 2 + 1}", playerId);
                            fText.pIgnoreReadyToBake = true;
                            fText.SetPlayer((PlayerLocalNumber)i);
                            initial_string_.Value = text;
                            fText.legend_text = text;
                            fText.SetText(text);
                            fText.color = UIStaticDataContainer.sSingleton.GetPlayerAccentColor(i.ToPlayerNumber());
                            number.GetComponent<ConstantLocalizedFTextComponent>().SetKey(text);
                        }
                    }
                    var rect = (RectTransform)newPanel.transform;
                    rect.anchoredPosition = ((RectTransform)panel.transform).anchoredPosition + new Vector2(rect.sizeDelta.x * (i % 2 == 0 ? -1 : 1) * i / 2, 0);
                    extended_character_panels[i] = newPanel;
                }
                character_panels_.Value = extended_character_panels;
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.OnActivePlayerCapsuleChanged))]
        private static class CharacterSelect_OnActivePlayerCapsuleChanged
        {
            private static bool Prefix(PlayerManager player_manager, PlayersCapsule active_capsule, CharacterSelect __instance)
            {
                try
                {
                    if (CharacterSelect.sActiveMenu != __instance)
                        return false;

                    var traverse = Traverse.Create(__instance);
                    var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_");
                    var buttons_ = traverse.Field<CharacterButton[]>("buttons_").Value;
                    var character_panels_ = traverse.Field<CharacterPanel[]>("character_panels_").Value;
                    var current_mode_ = traverse.Field<CharacterSelect.Mode>("current_mode_");
                    var force_quit_ = traverse.Field<bool>("force_quit_");
                    var cure_fatigue_parent_go_ = traverse.Field<GameObject>("cure_fatigue_parent_go_").Value;
                    var setPlayerFocus = traverse.Method("SetPlayerFocus", new[] { typeof(PlayerNumber), typeof(UIElement) });

                    active_capsule_.Value = active_capsule;
                    var mode = __instance.GetMode(active_capsule);
                    if (__instance.pIsShowing && mode == CharacterSelect.Mode.Slave && active_capsule.pPlayers.Count < 2)
                    {
                        force_quit_.Value = true;
                        __instance.ExitButtonPressed();
                        return false;
                    }
                    if (CharacterSelect.Mode.Invalid == mode)
                    {
                        current_mode_.Value = mode;
                        return false;
                    }
                    if (current_mode_.Value == mode)
                    {
                        for (var i = 0; i < active_capsule.pPlayers.Count; i++)
                        {
                            var pCharacter = active_capsule.pPlayers[i].pCharacter;
                            var player_number = i.ToPlayerNumber();
                            var hasSelectedCharacter = pCharacter != PlayerCharacterEnum.NO_ONE;
                            foreach (var characterButton in buttons_)
                                if (characterButton.IsSelectedBy(player_number) && pCharacter != characterButton.pCharacter)
                                    characterButton.ForceSelect(player_number, select: false, animate: true, force: true);
                                else if (!characterButton.IsSelectedBy(PlayerNumber.P1) && !__instance.IsCoop())
                                    characterButton.Clear();
                            if (hasSelectedCharacter)
                            {
                                var characterButton = __instance.GetCharacterButton(pCharacter);
                                if (!characterButton.IsSelectedBy(player_number))
                                    characterButton.ForceSelect(player_number, select: true);
                            }
                        }
                    }
                    else
                    {
                        var previous_mode = current_mode_.Value;
                        current_mode_.Value = mode;
                        for (var i = 0; i < character_panels_.Length; i++)
                        {
                            var characterPanel = character_panels_[i];
                            characterPanel.Reset();
                        }
                        if (__instance.pIsShowing && CharacterSelect.Mode.Slave == previous_mode)
                        {
                            traverse.Method("ClearAllSelections").GetValue();
                            __instance.ExitButtonPressed();
                            return false;
                        }
                    }
                    if (__instance.pIsShowing)
                    {
                        traverse.Method("ClearExtraHighlights").GetValue();
                        traverse.Method("SetupHighlights", new[] { typeof(bool) }, new object[] { true }).GetValue();
                    }
                    var active_players = GetActivePlayers(active_capsule_.Value);
                    var cure_fatigue_parent_gos_ = cure_fatigue_parent_go_.GetChildren().ToArray();
                    for (var player_index = 0; player_index < MorePlayersMod.MAX_PLAYERS; player_index++)
                    {
                        var player_number = player_index.ToPlayerNumber();
                        var player_active = ((int)player_number & active_players) != 0;
                        var panel = character_panels_[player_index];
                        var panel_active = panel.gameObject.activeSelf;
                        cure_fatigue_parent_gos_[player_index].SetActive(player_active);
                        if (player_active != panel_active)
                        {
                            panel.Reset();
                            panel.Show(player_active);
                            panel.ShowJoinText(player_index < 2 && !player_active);
                            if (player_active && !__instance.HasPlayerSelected(player_number)) // player just joined
                            {
                                foreach (var characterButton in buttons_)
                                {
                                    if (!characterButton.IsSelected())
                                    {
                                        // force focus on first not selected character
                                        setPlayerFocus.GetValue(player_number, characterButton.GetUIElement());
                                    }
                                }
                            }
                        }
                    }
                    if (CharacterSelect.Mode.MasterOnlineCoop == current_mode_.Value)
                        traverse.Method("UpdatePlayerStatus", new[] { typeof(bool) }, new object[] { __instance.pIsShowing }).GetValue();
                    traverse.Method("RefreshPlayButton").GetValue();
                    __instance.LockMenu(is_locked: false);
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.MenuActiveUpdateOncePerFrame))]
        private static class CharacterSelect_MenuActiveUpdateOncePerFrame
        {
            private static bool Prefix(CharacterSelect __instance, ref bool __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_").Value;
                    var animation_interact_lock_ = traverse.Field<bool>("animation_interact_lock_").Value;
                    var cure_fatigue_target_ = traverse.Field<CharacterButton[]>("cure_fatigue_target_").Value;
                    var cure_fatigue_text_ = traverse.Field<LocalizedText>("cure_fatigue_text_").Value;
                    var current_mode_ = traverse.Field<CharacterSelect.Mode>("current_mode_").Value;
                    var endless_ability_panel_ = traverse.Field<EndlessAbilityPanel>("endless_ability_panel_").Value;
                    var endless_description_panel_ = traverse.Field<EndlessDescriptionPanel>("endless_description_panel_").Value;
                    var is_endless_menu_ = traverse.Field<bool>("is_endless_menu_").Value;
                    var is_vfx_lock_ = traverse.Field<bool>("is_vfx_lock_").Value;
                    var player_in_transaction_ = traverse.Field<PlayerNumber>("player_in_transaction_");
                    var tab_index_ = traverse.Field<int>("tab_index_").Value;
                    var ui_tab_managers_ = traverse.Field<UITabManager[]>("ui_tab_managers_").Value;
                    var setPlayerFocus = traverse.Method("SetPlayerFocus", new[] { typeof(PlayerNumber), typeof(UIElement) });
                    var cureFatigue = traverse.Method("CureFatigue", new[] { typeof(ConfirmationPopUp.Result) });
                    var hasEgg = traverse.Method("GetHasEgg").GetValue<bool>();

                    if (animation_interact_lock_ || is_vfx_lock_)
                    {
                        __result = true;
                        return false;
                    }

                    foreach (var player in active_capsule_.pPlayers)
                    {
                        var playerLocalNumber = player.pLocalNumberOnOwner;
                        var playerIndex = (int)playerLocalNumber;
                        var playerNumber = playerIndex.ToPlayerNumber();
                        var uIKeymapDiff = LocalUserManager.sSingleton.GetUIKeymapDiff(playerLocalNumber);
                        if (uIKeymapDiff.CheckButton(UserUIActionEnum.CancelButton, InputButtonDiff.JustReleased) &&
                            !Cooldown.PlayerCoolingDown(playerLocalNumber, Cooldown.Action.UICancel) &&
                            (!is_endless_menu_ || (!endless_description_panel_.pIsOpen && !endless_ability_panel_.pIsOpen)))
                        {
                            Cooldown.StartPlayerCooldown(playerLocalNumber, Cooldown.Action.UICancel);
                            var net_player_number = current_mode_ != CharacterSelect.Mode.Slave ? playerNumber : PlayerNumber.P2; // issue here with network players
                            if (__instance.HasPlayerSelected(net_player_number))
                            {
                                var characterButton = __instance.GetCharacterButton(__instance.GetPlayerSelection(net_player_number));
                                setPlayerFocus.GetValue(net_player_number, characterButton.GetUIElement());
                                characterButton.Select(net_player_number);
                            }
                            else if (net_player_number == PlayerNumber.P1 || current_mode_ == CharacterSelect.Mode.Slave)
                            {
                                __instance.ExitButtonPressed();
                                __result = false;
                                return false;
                            }
                            // remove side user only if it is not the first player and the latest side user
                            else if (playerLocalNumber > PlayerLocalNumber.Local1 && playerIndex == LocalUserManager.sSingleton.pSideUsers.Count)
                            {
                                LocalUserManager.sSingleton.RemoveSideUser(LocalUserManager.sSingleton.pSideUsers[playerIndex - 1]);
                            }
                        }
                        else if ((player.pLocalNumberOnOwner == PlayerLocalNumber.Local1 && LobbyManager.sSingleton.pIsMaster) ||
                                 (player.pLocalNumberOnOwner == PlayerLocalNumber.Local2 && current_mode_ == CharacterSelect.Mode.MasterLocalCoop))
                        {
                            if (uIKeymapDiff.CheckButton(UserUIActionEnum.ResetAbilities, InputButtonDiff.JustReleased))
                            {
                                var characterButton = cure_fatigue_target_[playerIndex];
                                if (player_in_transaction_.Value == PlayerNumber.None && characterButton != null && hasEgg && __instance.HasCureFatigueOption() &&
                                    ProfileManager.sSingleton.HasFatigue(characterButton.pCharacter))
                                {
                                    string text = string.Format(cure_fatigue_text_.pText,
                                        Castle.sSingleton.pLocalizedTextBank.GetCharacterLocalizedText(cure_fatigue_target_[playerIndex].pCharacter).pText);
                                    player_in_transaction_.Value = playerNumber;
                                    ConfirmationPopUp.sSingleton.QueueMessage(PlayerLocalNumber.Local1, text, ConfirmationPopUp.Result.Accept,
                                        ConfirmationPopUp.Result.Accept | ConfirmationPopUp.Result.Cancel,
                                        result => cureFatigue.GetValue(result));
                                }
                            }
                        }
                        ui_tab_managers_[tab_index_].HandleTabInputs(uIKeymapDiff, playerLocalNumber);
                    }
                    __result = true;
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.ClearSecondPlayerSelectedButtons))]
        private static class CharacterSelect_ClearSecondPlayerSelectedButtons
        {
            private static bool Prefix(CharacterSelect __instance)
            {
                try
                {
                    MorePlayersMod.PublicLogger.LogInfo("ClearSecondPlayerSelectedButtons");
                    var traverse = Traverse.Create(__instance);
                    var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_").Value;
                    var buttons_ = traverse.Field<CharacterButton[]>("buttons_").Value;

                    var active_players = GetActivePlayers(active_capsule_);
                    foreach (var characterButton in buttons_)
                    {
                        var button = Traverse.Create(characterButton);
                        var selectedBy = button.Field<PlayerNumber>("selected_").Value;
                        if (selectedBy > PlayerNumber.P1 && ((int)selectedBy & active_players) == 0)
                            characterButton.UnSelect();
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

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.ClearExtraHighlights))]
        private static class CharacterSelect_ClearExtraHighlights
        {
            private static bool Prefix(CharacterSelect __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var active_capsule_ = traverse.Field<PlayersCapsule>("active_capsule_").Value;
                    var buttons_ = traverse.Field<CharacterButton[]>("buttons_").Value;

                    var active_players = GetActivePlayers(active_capsule_);
                    foreach (var characterButton in buttons_)
                    {
                        var button = Traverse.Create(characterButton);
                        var selectedBy = button.Field<PlayerNumber>("selected_").Value;
                        if (selectedBy > PlayerNumber.P1 && ((int)selectedBy & active_players) == 0)
                            characterButton.ForceSelect(selectedBy, select: false, animate: false);
                        var highlightedBy = button.Field<PlayerNumber>("highlighted_").Value;
                        for (var player_index = 1; player_index < MorePlayersMod.MAX_PLAYERS; player_index++)
                        {
                            var player_number = player_index.ToPlayerNumber();
                            if (((int)player_number & active_players) == 0 && ((int)player_number & (int)highlightedBy) != 0)
                                characterButton.ForceHighlight(player_number, highlight: false);
                        }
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

        [HarmonyPatch(typeof(CharacterSelect), nameof(CharacterSelect.MenuIsParticipating))]
        private static class CharacterSelect_MenuIsParticipating
        {
            private static bool Prefix(PlayerLocalNumber player, CharacterSelect __instance, ref bool __result)
            {
                try
                {
                    var animation_interact_lock_ = Traverse.Create(__instance).Field<bool>("animation_interact_lock_").Value;
                    __result = !animation_interact_lock_ && (player == PlayerLocalNumber.Local1 || __instance.IsCoop());
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        private static int GetActivePlayers(PlayersCapsule active_capsule)
        {
            var active_players = 0;
            if (active_capsule != null)
                foreach (var player in active_capsule.pPlayers)
                    active_players |= (int)((int)player.pLocalNumberOnOwner).ToPlayerNumber();
            return active_players;
        }

        private static void SetPlayerText(Transform transform, string text, int playerIndex)
        {
            if (transform != null)
            {
                var fText = transform.GetComponent<FText>();
                if (fText != null)
                {
                    var initial_string_ = Traverse.Create(fText).Field<string>("initial_string_");
                    fText.pIgnoreReadyToBake = true;
                    fText.SetPlayer((PlayerLocalNumber)playerIndex);
                    initial_string_.Value = text;
                    fText.legend_text = text;
                    fText.SetText(text);
                    fText.color = UIStaticDataContainer.sSingleton.GetPlayerAccentColor(playerIndex.ToPlayerNumber());
                    transform.GetComponent<ConstantLocalizedFTextComponent>()?.SetKey(text);
                }
            }
        }
    }
}
