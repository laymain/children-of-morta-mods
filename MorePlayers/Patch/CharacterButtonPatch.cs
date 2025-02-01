#region

using System;
using System.Collections.Concurrent;
using System.Linq;
using HarmonyLib;
using MorePlayers.Resource;
using UnityEngine;
using UnityEngine.UI;
using Zyklus.Player;
using Zyklus.UI;
using Zyklus.UI.CharacterSelectMenu;

#endregion

namespace MorePlayers.Patch
{
    public static class CharacterButtonPatch
    {
        private static ConcurrentDictionary<CharacterButton, bool> _initialized = new ConcurrentDictionary<CharacterButton, bool>();

        private static void Initialize(CharacterButton __instance)
        {
            if (!_initialized.TryAdd(__instance, true))
                return;
            var traverse = Traverse.Create(__instance);
            CreateHighlights(traverse, __instance);
            CreateCursors(traverse);
        }

        private static void CreateHighlights(Traverse traverse, CharacterButton __instance)
        {
            var highlighted_strokes_ = traverse.Field<GameObject[]>("highlighted_strokes_");
            var initial_positions_ = new Vector3[MorePlayersMod.MAX_PLAYERS * 2 + 1];
            traverse.Field<Vector3[]>("initial_positions_").Value = initial_positions_;

            var extended_highlighted_strokes = new GameObject[MorePlayersMod.MAX_PLAYERS * 2];
            var last_2_highlights = highlighted_strokes_.Value.Reverse().Take(2).Reverse().ToArray();
            highlighted_strokes_.Value.CopyTo(extended_highlighted_strokes, 0);
            for (var i = highlighted_strokes_.Value.Length; i < extended_highlighted_strokes.Length;)
            {
                var playerId = $"{i / 2 + 1}";
                foreach (var item in last_2_highlights)
                {
                    var go = GameObject.Instantiate(item, item.transform.position, item.transform.rotation, item.transform.parent);
                    go.name = item.name.Replace("2", playerId);
                    var image = go.GetComponent<Image>();
                    image.sprite = MorePlayersResources.Sprites.Highlights[$"P{playerId}"];
                    image.material = null;
                    ((RectTransform)go.transform).anchoredPosition = ((RectTransform)item.transform).anchoredPosition;
                    extended_highlighted_strokes[i++] = go;
                }
            }
            highlighted_strokes_.Value = extended_highlighted_strokes;
            initial_positions_[0] = ((RectTransform)__instance.transform).anchoredPosition;
            for (var i = 0; i < extended_highlighted_strokes.Length; i++)
                initial_positions_[i + 1] = ((RectTransform)extended_highlighted_strokes[i].transform).anchoredPosition;
        }

        private static void CreateCursors(Traverse traverse)
        {
            var player_number_texts_ = traverse.Field<GameObject[]>("player_number_texts_");
            var extended_player_number_texts = new GameObject[MorePlayersMod.MAX_PLAYERS];
            var last_cursor = player_number_texts_.Value.Last();
            player_number_texts_.Value.CopyTo(extended_player_number_texts, 0);
            for (var i = player_number_texts_.Value.Length; i < extended_player_number_texts.Length; i++)
            {
                var playerId = $"{i + 1}";
                var go = GameObject.Instantiate(last_cursor, last_cursor.transform.position, last_cursor.transform.rotation, last_cursor.transform.parent);
                go.name = last_cursor.name.Replace("2", playerId);
                var image = go.GetComponent<Image>();
                var rect = image.sprite.rect;
                image.sprite = MorePlayersResources.Sprites.Cursors[$"P{playerId}"];
                image.sprite.rect.Set(rect.x, rect.y, rect.width, rect.height);
                ((RectTransform)go.transform).anchoredPosition = ((RectTransform)last_cursor.transform).anchoredPosition;
                extended_player_number_texts[i] = go;
            }
            player_number_texts_.Value = extended_player_number_texts;
        }

        [HarmonyPatch(typeof(CharacterButton), nameof(CharacterButton.Awake))]
        private static class CharacterButton_Awake
        {
            private static bool Prefix(CharacterButton __instance)
            {
                try
                {
                    Initialize(__instance);
                    var traverse = Traverse.Create(__instance);
                    traverse.Field<int>("index_").Value = (int)__instance.pCharacter;
                    traverse.Field<PlayerNumber>("selected_").Value = PlayerNumber.None;
                    traverse.Field<PlayerNumber>("highlighted_").Value = PlayerNumber.None;
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(CharacterButton), nameof(CharacterButton.Clear))]
        private static class CharacterButton_Clear
        {
            private static bool Prefix(CharacterButton __instance)
            {
                try
                {
                    Initialize(__instance);
                    for (int i = 0, player = 1; i < MorePlayersMod.MAX_PLAYERS; i++, player <<= 1)
                    {
                        __instance.ForceSelect((PlayerNumber)player, select: false, animate: false, force: true, ignore_legends: true);
                        __instance.ForceHighlight((PlayerNumber)player, highlight: false, change_highlight_stroke: true, force: true);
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

        [HarmonyPatch(typeof(CharacterButton), nameof(CharacterButton.UI_Highlight))]
        private static class CharacterButton_UI_Highlight
        {
            private static bool Prefix(PlayerNumber player_number, bool active, bool change_highlight_stroke, bool force, CharacterButton __instance)
            {
                try
                {
                    Initialize(__instance);
                    var traverse = Traverse.Create(__instance);
                    var character_ = traverse.Field<PlayerCharacterEnum>("character_").Value;
                    var highlighted_strokes_ = traverse.Field<GameObject[]>("highlighted_strokes_").Value;
                    var menu_ = traverse.Field<CharacterSelect>("menu_").Value;
                    var player_number_texts_ = traverse.Field<GameObject[]>("player_number_texts_").Value;

                    var playerIndex = player_number.ToPlayerIndex();
                    if (change_highlight_stroke)
                    {
                        var index = playerIndex * 2;
                        highlighted_strokes_[index].SetActive(active);
                        highlighted_strokes_[index + 1].SetActive(active);
                    }
                    var playerSelection = menu_.GetPlayerSelection(player_number);
                    if (active)
                    {
                        menu_.pCharacterPanels[playerIndex].UpdateData(player_number, character_);
                        if (playerSelection == PlayerCharacterEnum.NO_ONE)
                            player_number_texts_[playerIndex].SetActive(value: true);
                        if (menu_.pIsShowing)
                            __instance.pVfxIdle.PlayEffect();
                    }
                    else
                    {
                        if (playerSelection != character_)
                            player_number_texts_[playerIndex].SetActive(value: false);
                        __instance.pVfxIdle.StopEffect();
                    }
                    if (force)
                        player_number_texts_[playerIndex].SetActive(value: false);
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
