//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using Microsoft.Xna.Framework;
//using System.Collections.Generic;
//using Terraria.Localization;
//using ThoriumMod.Items.RangedItems;
//using ThoriumMod.Items.Tracker;
//using ThoriumMod.Items.BossThePrimordials.Omni;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class AssassinEnchant : ModItem
//    {
//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return FargowiltasSoulsDLC.ThoriumMod != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Assassin Enchantment");
//            /* Tooltip.SetDefault(
//@"'Blacken the skies and cull the weak'
//Attacks have a 10% chance to duplicate and become increased by 15%
//Attacks have a 5% chance to instantly kill the enemy
//Effects of Dart Pouch"); */

//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 10;
//            Item.value = 400000;
//        }

//        public override void ModifyTooltips(List<TooltipLine> list)
//        {
//            foreach (TooltipLine tooltipLine in list)
//            {
//                if (tooltipLine.Mod == "Terraria" && tooltipLine.Name == "ItemName")
//                {
//                    tooltipLine.OverrideColor = new Color?(new Color(255, 128, 0));
//                }
//            }
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (FargowiltasSoulsDLC.ThoriumMod == null) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            //modPlayer.AssassinEnchant = true;

//            ModContent.TryFind("DartPouch", out ModItem acc);
//            acc.UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (FargowiltasSoulsDLC.ThoriumMod == null) return;

//            CreateRecipe().
//                AddIngredient(ModContent.ItemType<MasterMarksmansScouter>()). //any..
//            //AddIngredient(ModContent.ItemType<MasterArbalestHood>())
//            AddIngredient(ModContent.ItemType<AssassinsGuard>()).
//            AddIngredient(ModContent.ItemType<AssassinsWalkers>()).
//            AddIngredient(ModContent.ItemType<DartPouch>()).
//            AddIngredient(ModContent.ItemType<TheBlackBow>()).
//            AddIngredient(ModContent.ItemType<WyrmDecimator>()).
//            AddTile(TileID.LunarCraftingStation).
//            Register();
//        }
//    }
//}
