using System;
using System.Collections.Generic;
using Altar.Data;
using Altar.Networking;
using Altar.Pool;
using Altar.Utilities;
using HarmonyLib;
using UnityEngine;
using Zyklus.GameManager;
using Zyklus.Loot;
using Zyklus.Managers;
using Zyklus.Player;

namespace MorePlayers.Patch
{
    public static class LootStaticDataContainerPatch
    {
        [HarmonyPatch(typeof(LootStaticDataContainer), nameof(LootStaticDataContainer.DropConsumable_TraversePlayersLambda))]
        private static class LootStaticDataContainer_DropConsumable_TraversePlayersLambda
        {
            private static bool Prefix(NetIdentityBase owner_identity, PlayerNumberFlag player_flags, List<int> player_indices, LootStaticDataContainer __instance, ref bool __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var dropping_consumables_ = traverse.Field<ListPoolInstance<GameObject>>("dropping_consumables_").Value;
                    var dropping_consumable_position_ = traverse.Field<Vector2>("dropping_consumable_position_").Value;
                    var dropping_consumable_normalized_direction_ = traverse.Field<Vector2>("dropping_consumable_normalized_direction_").Value;
                    if (!owner_identity.CheckIsLocal())
                    {
                        __result = true;
                        return false;
                    }
                    ConsumableInvetoryItemAsset randomItem = __instance.pAvailableConsumableList.GetRandomItem();
                    if (null == randomItem)
                    {
                        Debug.LogError("players has all the consumables!");
                    }
                    else
                    {
                        dropping_consumables_.pList.Add(__instance.DropConsumable(dropping_consumable_position_, dropping_consumable_normalized_direction_, randomItem, player_flags, is_pickupable: true));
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

        [HarmonyPatch(typeof(LootStaticDataContainer), nameof(LootStaticDataContainer.DropDivineRelic_TraversePlayersLambda))]
        private static class LootStaticDataContainer_DropDivineRelic_TraversePlayersLambda
        {
            private static bool Prefix(NetIdentityBase owner_identity, PlayerNumberFlag players_flags, List<int> player_indices, LootStaticDataContainer __instance, ref bool __result)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var dropping_divine_relic_tier_ = traverse.Field<int>("dropping_divine_relic_tier_").Value;
                    var divine_relic_tier_2_chance_stat_ = traverse.Field<StatNodeReference>("divine_relic_tier_2_chance_stat_").Value;
                    var divine_relic_tier_3_chance_stat_ = traverse.Field<StatNodeReference>("divine_relic_tier_3_chance_stat_").Value;
                    var dropping_divine_relic_position_ = traverse.Field<Vector2>("dropping_divine_relic_position_").Value;
                    var dropping_divine_relic_normalized_direction_ = traverse.Field<Vector2>("dropping_divine_relic_normalized_direction_").Value;
                    var divine_relic_drop_predicate_ = traverse.Field<Predicate<DivineRelicHandle>>("divine_relic_drop_predicate_").Value;
                    var dropping_divine_relics_ = traverse.Field<ListPoolInstance<GameObject>>("dropping_divine_relics_").Value;
                    if (!owner_identity.CheckIsLocal())
                    {
                        return false;
                    }
                    int tier = dropping_divine_relic_tier_;
                    if (tier == -1)
                    {
                        float value = UnityEngine.Random.value;
                        tier = 0;
                        if (ProfileManager.sSingleton.pGameMode == GameMode.Endless)
                        {
                            if (value < divine_relic_tier_3_chance_stat_.GetValue())
                            {
                                tier = 2;
                            }
                            else if (value < divine_relic_tier_2_chance_stat_.GetValue())
                            {
                                tier = 1;
                            }
                        }
                    }
                    DivineRelicHandle randomItem = __instance.pAvailableDivineRelics.FindAll((DivineRelicHandle dr) => dr.GetItemTier() == tier).GetRandomItem(divine_relic_drop_predicate_, -1);
                    GameObject item = __instance.DropDivineRelic(randomItem, dropping_divine_relic_position_, dropping_divine_relic_normalized_direction_, players_flags, is_pickupable: true, play_sound: true);
                    dropping_divine_relics_.pList.Add(item);
                    if (!GameManager_RunParentState.sSingleton.pRunMode.CheckIsEndless())
                    {
                        __instance.pAvailableDivineRelics.Remove(randomItem);
                    }
                    else
                    {
                        __instance.RemoveDivineRelicVariationsFromList(randomItem);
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
    }
}
