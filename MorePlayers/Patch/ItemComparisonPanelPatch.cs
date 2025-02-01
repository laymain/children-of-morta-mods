using System;
using HarmonyLib;
using Zyklus.Managers;
using Zyklus.Rune;
using Zyklus.UI;

namespace MorePlayers.Patch
{
    public static class ItemComparisonPanelPatch
    {
        [HarmonyPatch(typeof(ItemComparisonPanel), nameof(ItemComparisonPanel.Awake))]
        private static class ItemComparisonPanel_Awake
        {
            private static void Postfix(ItemComparisonPanel __instance)
            {
                try
                {
                    var instance = Traverse.Create(__instance);
                    instance.Field("rune_slots_").SetValue(new RuneSlotEnum[MorePlayersMod.MAX_PLAYERS]);
                    instance.Field("current_items_desc_").SetValue(new ItemDescriptionUI[MorePlayersMod.MAX_PLAYERS]);
                    instance.Field("new_items_desc_").SetValue(new ItemDescriptionUI[MorePlayersMod.MAX_PLAYERS]);
                }
                catch (Exception exception)
                {
                    MorePlayersMod.PublicLogger.LogError(exception.ToString());
                }
            }
        }


        [HarmonyPatch(typeof(ItemComparisonPanel), nameof(ItemComparisonPanel.Setup))]
        private static class ItemComparisonPanel_Setup
        {
            private static bool Prefix(ItemComparisonPanel __instance)
            {
                try
                {
                    var traverse = Traverse.Create(__instance);
                    var is_solo_ = traverse.Field<bool>("is_solo_").Value;
                    var current_items_desc_ = traverse.Field<ItemDescriptionUI[]>("current_items_desc_").Value;
                    var new_items_desc_ = traverse.Field<ItemDescriptionUI[]>("new_items_desc_").Value;
                    var ui_items_ = traverse.Field<ItemDescriptionUI[]>("ui_items_").Value;
                    var HideOthers = traverse.Method("HideOthers", new[] { typeof(int), typeof(int) });

                    is_solo_ = PlayerManager.sSingleton.pLocalPlayerCountSelfIncluded == 1;
                    if (is_solo_)
                    {
                        current_items_desc_[0] = ui_items_[0];
                        new_items_desc_[0] = ui_items_[1];
                        HideOthers.GetValue(2, 5);
                    }
                    else
                    {
                        current_items_desc_[0] = ui_items_[2];
                        new_items_desc_[0] = ui_items_[3];
                        for (int i = 1; i < PlayerManager.sSingleton.pLocalPlayerCountSelfIncluded; i++)
                        {
                            current_items_desc_[i] = ui_items_[4];
                            new_items_desc_[i] = ui_items_[5];
                        }
                        HideOthers.GetValue(0, 1);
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
    }
}
