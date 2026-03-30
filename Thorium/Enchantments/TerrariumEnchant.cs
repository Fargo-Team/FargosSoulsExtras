//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Microsoft.Xna.Framework;
//using System.Collections.Generic;
//using Terraria.Localization;
//using ThoriumMod.Items.Terrarium;
//using ThoriumMod.Items.BardItems;
//using ThoriumMod.Items.NPCItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class TerrariumEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Terrarium Enchantment");
//            /* Tooltip.SetDefault(
//@"'All will fall before your might...'
//The energy of Terraria seeks to protect you
//Shortlived Divermen will occasionally spawn when hitting enemies
//Critical strikes ring a bell over your head, slowing all nearby enemies briefly
//Effects of Crietz and Band of Replenishmen
//Effects of Terrarium Surround Sound and Fan Letter"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "元素之灵魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'万物都臣服于你的力量...'
//泰拉瑞亚的能量试图保护你
//攻击敌人时偶尔会召唤暂时存在的潜水员
//暴击短暂缓慢所有附近敌人
//拥有精准项链和大恢复戒指的效果
//拥有粉丝的信函和界元音箱的效果");
//        }

//        public override void ModifyTooltips(List<TooltipLine> list)
//        {
//            foreach (TooltipLine tooltipLine in list)
//            {
//                if (tooltipLine.Mod == "Terraria" && tooltipLine.Name == "ItemName")
//                {
//                    tooltipLine.OverrideColor = new Color?(new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB));
//                }
//            }
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 10; //rainbow
//            Item.value = 250000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.TerrariumSpirits))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("TerrariumHelmet").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }

//            Mod.GetItem("ThoriumEnchant").UpdateAccessory(player, hideVisual);
//            thorium.GetItem("TerrariumSubwoofer").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<TerrariumHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<TerrariumBreastPlate>());
//            recipe.AddIngredient(ModContent.ItemType<TerrariumGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<ThoriumEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<TerrariumSubwoofer>());
//            recipe.AddIngredient(ModContent.ItemType<ThoriumCube>());

//            recipe.AddTile(TileID.LunarCraftingStation);
//            recipe.Register();
//        }
//    }
//}
