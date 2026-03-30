//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using System.Collections.Generic;
//using Microsoft.Xna.Framework;
//using Terraria.Localization;
//using ThoriumMod.Items.EndofDays.Slag;
//using ThoriumMod.Items.Cultist;
//using ThoriumMod.Items.Donate;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class PyromancerEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Pyromancer Enchantment");
//            /* Tooltip.SetDefault(
//@"'Your magma fortified army's molten gaze shall be feared'
//Attacks will heavily burn and damage all adjacent enemies
//Pressing the 'Special Ability' key will unleash an echo of Slag Fury's power
//Effects of Plasma Generator"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "炎法魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'你那熔岩加护的军队炽热的注视令人畏惧'
//攻击将焚烧目标, 并伤害所有相邻的敌人
//按下'特殊能力'键释放熔火之灵的余烬");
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
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            modPlayer.PyroEnchant = true;

//            string oldSetBonus = player.setBonus;
//            //thorium.GetItem("PyromancerCowl").UpdateArmorSet(player);
//            thorium.GetItem("PyroSummonHat").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.PlasmaGenerator))
//            {
//                thorium.GetItem("PlasmaGenerator").UpdateAccessory(player, hideVisual);
//            }
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<PyroSummonHat>()); //any..
//            //recipe.AddIngredient(ModContent.ItemType<PyromancerCowl>());
//            recipe.AddIngredient(ModContent.ItemType<PyromancerTabard>());
//            recipe.AddIngredient(ModContent.ItemType<PyromancerLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<PlasmaGenerator>());
//            recipe.AddIngredient(ModContent.ItemType<AncientFlame>());
//            recipe.AddIngredient(ModContent.ItemType<AlmanacofDespair>());

//            recipe.AddTile(TileID.LunarCraftingStation);
//            recipe.Register();
//        }
//    }
//}
