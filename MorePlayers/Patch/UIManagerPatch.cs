#region

using System;
using System.Collections.Generic;
using System.Reflection;
using Altar;
using Altar.Pool;
using HarmonyLib;
using UnityEngine;
using Zyklus.InputHandling;
using Zyklus.Managers;
using Zyklus.Player;
using Zyklus.UI;

#endregion

namespace MorePlayers.Patch
{
    public static class UIManagerPatch
    {
        private static readonly MethodInfo GetActiveMenuSetMethod = typeof(UIManager).GetMethod("GetActiveMenuSet", BindingFlags.Instance | BindingFlags.NonPublic);

        private static Set<IMenu, UIElement> GetActiveMenuSet(UIManager __instance, List<Set<IMenu, UIElement>> player_elements, out int index)
        {
            var parameters = new object[] { player_elements, null };
            var result = (Set<IMenu, UIElement>)GetActiveMenuSetMethod.Invoke(__instance, parameters);
            index = (int)parameters[1];
            return result;
        }

        [HarmonyPatch(typeof(UIManager), nameof(UIManager.Awake))]
        private static class UIManager_Awake
        {
            private static void Postfix(UIManager __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    traverse.Field<Vector2[]>("navigation_vectors_").Value = new Vector2[MorePlayersMod.MAX_PLAYERS];
                    var ui_elements_ = traverse.Field<List<List<Set<IMenu, UIElement>>>>("ui_elements_").Value;
                    while (ui_elements_.Count < MorePlayersMod.MAX_PLAYERS) ui_elements_.Add(new List<Set<IMenu, UIElement>>());
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(UIManager), nameof(UIManager.Update))]
        private static class UIManager_Update
        {
            private static bool Prefix(UIManager __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var navigation_vectors_ = traverse.Field<Vector2[]>("navigation_vectors_").Value;
                    for (var i = 0; i < MorePlayersMod.MAX_PLAYERS; i++)
                        navigation_vectors_[i] = LocalUserManager.sSingleton.GetCurrentUIKeymapState((PlayerLocalNumber)i).pDirection;
                    traverse.Method("UpdateCooldowns").GetValue();
                    if (__instance.pEnabled)
                        traverse.Method("UpdateElements").GetValue();
                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(UIManager), nameof(UIManager.UpdateCooldowns))]
        private static class UIManager_UpdateCooldowns
        {
            private static bool Prefix(UIManager __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var navigation_vectors_ = traverse.Field<Vector2[]>("navigation_vectors_").Value;
                    for (var i = 0; i < MorePlayersMod.MAX_PLAYERS; i++)
                        if (navigation_vectors_[i].sqrMagnitude == 0f)
                            CooldownUtility.PurgeCooldown(CooldownUtility.kUINavIds[i]);

                    return false;
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(UIManager), nameof(UIManager.UpdateElements))]
        private static class UIManager_UpdateElements
        {
            private static bool Prefix(UIManager __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var element_update_count_ = traverse.Field<uint>("element_update_count_");
                    var navigation_vectors_ = traverse.Field<Vector2[]>("navigation_vectors_").Value;

                    element_update_count_.Value++;
                    var listPoolInstance = ListPool.AcquireList<IMenu>(5679834);
                    for (var i = 0; i < MorePlayersMod.MAX_PLAYERS; i++)
                    {
                        var playerLocalNumber = (PlayerLocalNumber)i;
                        var playerUIElements = traverse.Method("GetPlayerUIElements", new[] { typeof(PlayerLocalNumber) }, new object[] { playerLocalNumber })
                            .GetValue<List<Set<IMenu, UIElement>>>();
                        if (playerUIElements.Count <= 0) continue;

                        var pItem = GetActiveMenuSet(__instance, playerUIElements, out _).pItem1;
                        var menuPerPlayer = pItem as IMenuPerPlayer;
                        var flag = true;
                        if (!listPoolInstance.pList.Contains(pItem))
                        {
                            listPoolInstance.pList.Add(pItem);
                            flag = pItem.MenuActiveUpdateOncePerFrame();
                        }

                        if (!flag || !pItem.MenuIsParticipating(playerLocalNumber))
                            continue;

                        menuPerPlayer?.MenuActiveUpdate(playerLocalNumber);
                        UIElement uIElement = null;
                        if (playerUIElements.Count <= 0)
                            continue;

                        int index2;
                        var pItem2 = GetActiveMenuSet(__instance, playerUIElements, out index2).pItem2;
                        if (pItem2 != null)
                        {
                            if (pItem.MenuCanNavigate(playerLocalNumber))
                                uIElement = !CooldownUtility.CoolingDown(CooldownUtility.kUINavIds[(int)playerLocalNumber]) && navigation_vectors_[i].sqrMagnitude > 0f
                                    ? pItem2.GetNavigationTarget(navigation_vectors_[i])
                                    : null;

                            if (uIElement == null)
                                pItem2.pController.UIFocusUpdate(playerLocalNumber);
                            else
                                traverse.Method(
                                    "ForceNavigation",
                                    new[] { typeof(PlayerLocalNumber), typeof(UIElement), typeof(int) },
                                    new object[] { playerLocalNumber, uIElement, index2 }
                                ).GetValue();
                        }
                    }

                    listPoolInstance.RemoveOwner(5679834);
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
